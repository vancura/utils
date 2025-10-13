using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;


// Note: This file uses conditional compilation with DEBUG_IMPORTERS_SPRITES.
// When defined, it enables additional debug logging for sprite import operations.


namespace Ambilab.Utils.Editor {


    /// <summary>
    ///     Provides functionality for sprite operations, including processing Aseprite files and refreshing Unity sprites
    ///     across multiple packages.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         This class automatically discovers and processes Aseprite files from:
    ///         - Main project's Sprites directory
    ///         - All installed Unity packages containing Sprites directories
    ///     </para>
    ///     <para>
    ///         Uses Unity's PackageManager API to support packages imported via file:, git:, or registry.
    ///         Sprites are generated in subdirectories next to their source .aseprite files, and .sp sprite
    ///         packs in Resources directories reference them.
    ///     </para>
    ///     <para>
    ///         Readonly packages (e.g., packages imported via git:) are automatically skipped during sprite
    ///         regeneration, relying on already-committed sprite assets instead.
    ///     </para>
    /// </remarks>
    public static class SpriteTools {


        static string _asepritePath;
        static string _workingPath;

        static readonly List<string> asepritePaths = new() {
            "/Applications/Aseprite.app/Contents/MacOS/aseprite",
            @"C:\Program Files\Aseprite\Aseprite.exe"
        };


        /// <summary>
        ///     Discovers all Sprites directories in the project and packages using Unity's PackageManager API.
        /// </summary>
        /// <remarks>
        ///     Automatically finds Sprites directories in:
        ///     - Main project root (e.g., ProjectRoot/Sprites)
        ///     - All installed packages with Sprites directories (e.g., Packages/com.ambilab.devui/Sprites)
        ///     Supports packages imported via file:, git:, or registry protocols.
        /// </remarks>
        /// <returns>A list of sprite path pairs for processing.</returns>
        [JetBrains.Annotations.NotNull]
        static List<SpritePathPair> DiscoverSpritePaths() {
            var pathPairs = new List<SpritePathPair>();

            // Get the project root directory (parent of Assets).
            string projectRoot = $"{Application.dataPath}/..";
            string normalizedRoot = Path.GetFullPath(projectRoot);

            // Check main project's Sprites directory.
            string mainSpritesPath = Path.Combine(normalizedRoot, "Sprites");
            string mainTargetPath = Path.Combine(normalizedRoot, "Assets", "Resources", "Sprites");

            if (Directory.Exists(mainSpritesPath)) {
                pathPairs.Add(new SpritePathPair(mainSpritesPath, mainTargetPath, "Main Project"));
            }

            // Discover all installed packages using PackageManager API.
            // ReSharper disable once LoopCanBeConvertedToQuery
            foreach (var package in PackageInfo.GetAllRegisteredPackages()) {
                // Check if package has a Sprites directory.
                string packageSpritesPath = Path.Combine(package.resolvedPath, "Sprites");

                if (!Directory.Exists(packageSpritesPath)) {
                    continue; // Skip packages without Sprites directory
                }

                // For packages, target is within the package's Resources directory (absolute path).
                string packageTargetPath = Path.Combine(package.resolvedPath, "Resources", "Sprites");

                pathPairs.Add(new SpritePathPair(packageSpritesPath, packageTargetPath, package.displayName, package.name));
            }

            return pathPairs;
        }


        /// <summary>
        ///     Converts an absolute file system path to a Unity-relative asset path.
        /// </summary>
        /// <param name="absolutePath">The absolute file system path.</param>
        /// <param name="packageId">Optional package identifier (e.g., "com.ambilab.devui") for package paths.</param>
        /// <returns>The Unity-relative asset path (e.g., "Assets/..." or "Packages/...").</returns>
        [JetBrains.Annotations.NotNull]
        static string ConvertToUnityPath([JetBrains.Annotations.NotNull] string absolutePath, [CanBeNull] string packageId = null) {
            // If this is a package path, construct the "Packages/" path.
            if (!string.IsNullOrEmpty(packageId)) {
                // Find the package to get its resolved path.
                var package = PackageInfo.GetAllRegisteredPackages().FirstOrDefault(p => p.name == packageId);

                if (package != null) {
                    string packageRoot = package.resolvedPath;
                    string relativePath = Path.GetRelativePath(packageRoot, absolutePath);

                    return $"Packages/{packageId}/{relativePath}".Replace("\\", "/");
                }
            }

            // For non-package paths, make relative to project root.
            string projectRoot = $"{Application.dataPath}/..";
            string normalizedRoot = Path.GetFullPath(projectRoot);
            string relPath = Path.GetRelativePath(normalizedRoot, absolutePath);

            // Convert Windows backslashes to forward slashes for Unity.
            return relPath.Replace("\\", "/");
        }


        /// <summary>
        ///     Checks if a directory is writable by attempting to create a temporary file.
        /// </summary>
        /// <param name="directoryPath">The directory path to check.</param>
        /// <returns>True if the directory is writable, false otherwise.</returns>
        static bool IsDirectoryWritable([JetBrains.Annotations.NotNull] string directoryPath) {
            try {
                string testFile = Path.Combine(directoryPath, $".write_test_{Guid.NewGuid()}.tmp");

                File.WriteAllText(testFile, "test");
                File.Delete(testFile);

                return true;
            }
            catch {
                return false;
            }
        }


        /// <summary>
        ///     Lists all the *.aseprite files in the given path.
        /// </summary>
        /// <returns>The list of aseprite files in the given path.</returns>
        [JetBrains.Annotations.NotNull]
        static List<string> GetAsepriteFiles() {
            return Directory.EnumerateFiles(_workingPath) // list all files in the provided directory.
                .Where( // filter out the files that meet the following conditions:
                    static file => file != null && // the file should not be null
                        (file.ToLower().EndsWith("aseprite", StringComparison.Ordinal) || file.ToLower().EndsWith("ase", StringComparison.Ordinal)) // the file name should end with either “.aseprite” or “.ase” (case-insensitive)
                ).ToList(); // convert the filtered file paths to a list
        }


        /// <summary>
        ///     Processes animated aseprite files using the {tag} placeholder for frame output.
        /// </summary>
        /// <param name="ase">The aseprite file to process.</param>
        /// <param name="sourcePath">The source directory where PNG files will be generated (next to the .aseprite file).</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <remarks>
        ///     Aseprite's {tag} placeholder automatically creates subdirectories based on animation tag names.
        ///     For example, tag "Walk" creates Walk/Walk1.png, Walk/Walk2.png, etc.
        /// </remarks>
        /// <example>
        ///     <code lang="csharp">
        ///     // Generates sprites next to source file
        ///     await ProcessAsepriteAnimationsAsync("Sprites/Player-anim.aseprite", "Sprites");
        ///     </code>
        /// </example>
        static async Task ProcessAsepriteAnimationsAsync([CanBeNull] string ase, [JetBrains.Annotations.NotNull] string sourcePath) {
            string fn = Path.GetFileName(ase);

            // Execute Aseprite command line tool
            // Output directly to source path - {tag} placeholder already includes directory structure
            string outputPath = Path.Combine(sourcePath, "{tag}1.png").Replace("\\", "/");

            var process = new Process {
                StartInfo = new ProcessStartInfo {
                    WorkingDirectory = _workingPath,
                    FileName = _asepritePath,
                    Arguments = $"-b \"{ase}\" --save-as \"{outputPath}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardInput = true,
                    RedirectStandardError = true
                }
            };

            var stopwatch = Stopwatch.StartNew();
            process.Start();

            // Capture output for debugging.
            string stdout = await process.StandardOutput.ReadToEndAsync();
            string stderr = await process.StandardError.ReadToEndAsync();

            await Task.Run(() => process.WaitForExit());
            stopwatch.Stop();

            // Log any errors from Aseprite.
            if (!string.IsNullOrEmpty(stderr)) {
                VLog.Editor($"Aseprite error for {fn}: {stderr}");
            }

            if (!string.IsNullOrEmpty(stdout)) {
                VLog.Editor($"Aseprite output for {fn}: {stdout}");
            }

#if DEBUG_IMPORTERS_SPRITES
            VLog.Editor($"  \u2713 {fn} (animation) in {stopwatch.ElapsedMilliseconds}ms");
#endif
        }


        /// <summary>
        ///     Processes sliced aseprite files using the {slice} placeholder for sprite output.
        ///     If no slices exist, treats the file as a flat document and outputs a single PNG.
        /// </summary>
        /// <param name="ase">The aseprite file to process.</param>
        /// <param name="sourcePath">The source directory where PNG files will be generated (next to the .aseprite file).</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <remarks>
        ///     Aseprite's {slice} placeholder automatically creates subdirectories based on slice names.
        ///     For example, slice "DevUI/Button" creates DevUI/Button.png with automatic directory structure.
        ///     Flat images (no slices) are placed in a subdirectory matching the source filename.
        /// </remarks>
        /// <example>
        ///     <code lang="csharp">
        ///     // Generates sprites next to source file
        ///     await ProcessAsepriteSlicesAsync("Sprites/UI.aseprite", "Sprites");
        ///     </code>
        /// </example>
        static async Task ProcessAsepriteSlicesAsync([CanBeNull] string ase, [JetBrains.Annotations.NotNull] string sourcePath) {
            string fn = Path.GetFileName(ase);

            // Execute Aseprite command line tool
            // Output directly to source path - {slice} placeholder already includes directory structure
            // For example: {slice} expands to "DevUI/TimingChartButtonOff" from slice name "DevUI/TimingChartButtonOff"
            string outputPath = Path.Combine(sourcePath, "{slice}.png").Replace("\\", "/");

            var process = new Process {
                StartInfo = new ProcessStartInfo {
                    WorkingDirectory = _workingPath,
                    FileName = _asepritePath,
                    Arguments = $"-b -split-slices \"{ase}\" --save-as \"{outputPath}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardInput = true,
                    RedirectStandardError = true
                }
            };

            var stopwatch = Stopwatch.StartNew();
            process.Start();

            // Capture output for debugging.
            string stdout = await process.StandardOutput.ReadToEndAsync();
            string stderr = await process.StandardError.ReadToEndAsync();

            await Task.Run(() => process.WaitForExit());

            // Log any errors from Aseprite.
            if (!string.IsNullOrEmpty(stderr)) {
                VLog.Editor($"Aseprite error for {fn}: {stderr}");
            }

            if (!string.IsNullOrEmpty(stdout)) {
                VLog.Editor($"Aseprite output for {fn}: {stdout}");
            }

            // If no slices in Aseprite file, treat as a flat document.
            string[] f = Directory.GetFiles(_workingPath, "*.png");

            if (f.Length > 0) {
#if DEBUG_IMPORTERS_SPRITES
                VLog.Editor($"  \u2713 {fn} (flat image)");
#endif

                string name = Path.GetFileNameWithoutExtension(ase);

                // Create subdirectory and move flat image there.
                if (name != null) {
                    string outputSubdirectory = Path.Combine(sourcePath, name);

                    Directory.CreateDirectory(outputSubdirectory);

                    string destFileName = Path.Combine(outputSubdirectory, $"{name}.png");

                    if (File.Exists(destFileName)) {
                        File.Delete(destFileName);
                    }

                    File.Move(f[0], destFileName);
                }
                else {
                    VLog.Editor($"Cannot process flat image from '{ase}' - unable to determine output directory name");
                }
            }

#if DEBUG_IMPORTERS_SPRITES
            VLog.Editor($"  \u2713 {fn} (slices) in {stopwatch.ElapsedMilliseconds}ms");
#endif
        }


        /// <summary>
        ///     Processes all the Aseprite files in the specified sprite path.
        /// </summary>
        /// <param name="pathPair">The source and target paths for sprite processing.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <example>
        ///     <code lang="csharp">
        ///     await ProcessInputPathAsync(new SpritePathPair(sourcePath, targetPath, "PackageName"));
        ///     </code>
        /// </example>
        static async Task ProcessInputPathAsync(SpritePathPair pathPair) {
            _workingPath = pathPair.SourcePath;

            // Skip readonly directories (e.g., packages imported via git).
            if (!IsDirectoryWritable(_workingPath)) {
#if DEBUG_IMPORTERS_SPRITES
                VLog.Editor($"Skipping '{pathPair.PackageName}' - directory is readonly (sprites already committed)");
#endif
                return;
            }

            var files = GetAsepriteFiles();

            if (files.Count == 0) {
#if DEBUG_IMPORTERS_SPRITES
                VLog.Editor($"No '*.aseprite' files found in '{pathPair.PackageName}' Sprites directory");
#endif

                return;
            }

            _asepritePath = asepritePaths.FirstOrDefault(File.Exists);

            if (_asepritePath == null) {
                VLog.Editor($"Aseprite executable cannot be found at these locations:\n{string.Join("\n", asepritePaths)}");

                return;
            }

#if DEBUG_IMPORTERS_SPRITES
            VLog.Editor($"Processing Aseprite files in '{pathPair.PackageName}' ({_workingPath})...");
#endif

            // Process each Aseprite file
            foreach (string ase in files.Where(static ase => ase != null)) {
                if (ase.EndsWith("-anim.aseprite", StringComparison.Ordinal)) {
                    await ProcessAsepriteAnimationsAsync(ase, pathPair.SourcePath);
                }
                else {
                    await ProcessAsepriteSlicesAsync(ase, pathPair.SourcePath);
                }
            }
        }


        /// <summary>
        ///     Refreshes sprites by automatically discovering and processing Aseprite files across all packages.
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         This method is registered as a menu item in the Unity Editor under "Tools/Refresh Sprites".
        ///         It can be triggered with the keyboard shortcut Ctrl+Alt+L (Cmd+Alt+L on macOS).
        ///     </para>
        ///     <para>
        ///         Automatically processes Aseprite files from:
        ///         - Main project's Sprites directory
        ///         - All installed Unity packages containing Sprites directories
        ///     </para>
        ///     <para>
        ///         After processing, reimports all affected .sp sprite pack files to update Unity's asset database.
        ///     </para>
        /// </remarks>
        [MenuItem("Tools/Refresh Sprites %&l", false)]
        static async void RefreshSprites() {
            try {
                VLog.Editor("Refreshing sprites...");

                // Discover all sprite paths in the project and packages.
                var pathPairs = DiscoverSpritePaths();

                if (pathPairs.Count == 0) {
                    VLog.Editor("No Sprites directories found in project or packages");

                    return;
                }

                VLog.Editor($"Found {pathPairs.Count} sprite source(s): {string.Join(", ", pathPairs.Select(static p => p.PackageName))}");

                // Process each sprite path pair.
                foreach (var pathPair in pathPairs) {
                    await ProcessInputPathAsync(pathPair);
                }

                // Reimport assets for each target path.
                foreach (var pathPair in pathPairs) {
                    ReimportAssets(pathPair);
                }

                VLog.Editor("Sprite refresh done");
            }
            catch (Exception e) {
                VLog.Editor($"Sprite refresh failed: {e.Message}");
            }
        }


        /// <summary>
        ///     Reimports all the assets in the target sprite path.
        /// </summary>
        /// <param name="pathPair">The sprite path pair containing target path and package information.</param>
        [SuppressMessage("ReSharper", "LoopCanBeConvertedToQuery")]
        static void ReimportAssets(SpritePathPair pathPair) {
            string targetPath = pathPair.TargetPath;

            // Check if target directory exists.
            if (!Directory.Exists(targetPath)) {
#if DEBUG_IMPORTERS_SPRITES
                VLog.Editor($"Target directory '{targetPath}' does not exist, skipping reimport");
#endif

                return;
            }

            // List all the *.sp files in the target directory.
            var files = new List<string>();

            foreach (string file in Directory.EnumerateFiles(targetPath)) {
                if (file != null && file.ToLower().EndsWith("sp", StringComparison.Ordinal)) {
                    files.Add(file);
                }
            }

            if (files.Count == 0) {
#if DEBUG_IMPORTERS_SPRITES
                VLog.Editor($"No '*.sp' files found in '{targetPath}'");
#endif

                return;
            }

#if DEBUG_IMPORTERS_SPRITES
            VLog.Editor($"Reimporting assets in '{targetPath}'...");
#endif

            foreach (string sp in files) {
                // Convert absolute path to Unity-relative path for AssetDatabase.
                string unityPath = ConvertToUnityPath(sp, pathPair.PackageId);

#if DEBUG_IMPORTERS_SPRITES
                VLog.Editor($"  \u2713 {Path.GetFileName(sp)} -> {unityPath}");
#endif

                AssetDatabase.ImportAsset(unityPath, ImportAssetOptions.ForceUpdate);
            }
        }


        /// <summary>
        ///     Represents a pair of source and target paths for sprite processing.
        /// </summary>
        readonly struct SpritePathPair {

            /// <summary>
            ///     The source directory containing .aseprite files (where PNG files will be generated).
            /// </summary>
            public readonly string SourcePath;

            /// <summary>
            ///     The target directory for .sp sprite pack files (typically in Resources/Sprites).
            /// </summary>
            public readonly string TargetPath;

            /// <summary>
            ///     The human-readable name of the package or project (used for logging).
            /// </summary>
            public readonly string PackageName;

            /// <summary>
            ///     The package identifier (e.g., "com.ambilab.devui") or null for main project.
            /// </summary>
            public readonly string PackageId;


            public SpritePathPair(string sourcePath, string targetPath, string packageName, [CanBeNull] string packageId = null) {
                SourcePath = sourcePath;
                TargetPath = targetPath;
                PackageName = packageName;
                PackageId = packageId;
            }
        }
    }


}
