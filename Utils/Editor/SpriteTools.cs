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


namespace Ambilab.Utils.Editor {


    /// <summary>
    ///     Provides functionality for sprite operations, including processing Aseprite files and refreshing Unity sprites
    ///     across multiple packages and the main project.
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
    ///     <para>
    ///         Note: This file uses conditional compilation with DEBUG_IMPORTERS_SPRITES.
    ///         When defined, it enables additional debug logging for sprite import operations.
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
        ///     Automatically finds and pairs source and target directories for:
        ///     - Main project (ProjectRoot/Sprites -> Assets/Resources/Sprites)
        ///     - All installed packages (PackageRoot/Sprites -> PackageRoot/Resources/Sprites)
        ///     Supports packages imported via file:, git:, or registry protocols.
        ///     Returns paired paths with package metadata for processing and reimport operations.
        /// </remarks>
        /// <returns>A list of SpritePathPair objects containing source/target paths and package info.</returns>
        [JetBrains.Annotations.NotNull]
        static List<SpritePathPair> DiscoverSpritePaths() {
            var pathPairs = new List<SpritePathPair>();

            // Get the project root directory (parent of Assets)
            string projectRoot = $"{Application.dataPath}/..";
            string normalizedRoot = Path.GetFullPath(projectRoot);

            // Check main project's Sprites directory
            string mainSpritesPath = Path.Combine(normalizedRoot, "Sprites");
            string mainTargetPath = Path.Combine(normalizedRoot, "Assets", "Resources", "Sprites");

            if (Directory.Exists(mainSpritesPath))
                pathPairs.Add(new SpritePathPair(mainSpritesPath, mainTargetPath, "Main Project"));

            // Discover all installed packages using PackageManager API
            // ReSharper disable once LoopCanBeConvertedToQuery
            foreach (var package in PackageInfo.GetAllRegisteredPackages()) {
                // Check if package has a Sprites directory
                string packageSpritesPath = Path.Combine(package.resolvedPath, "Sprites");

                if (!Directory.Exists(packageSpritesPath))
                    continue; // skip packages without Sprites directory

                // For packages, target is within the package's Resources directory (absolute path)
                string packageTargetPath = Path.Combine(package.resolvedPath, "Resources", "Sprites");

                pathPairs.Add(new SpritePathPair(packageSpritesPath, packageTargetPath, package.displayName, package.name));
            }

            return pathPairs;
        }


        /// <summary>
        ///     Converts an absolute file system path to a Unity-relative asset path for use with AssetDatabase.
        /// </summary>
        /// <param name="absolutePath">The absolute file system path to convert.</param>
        /// <param name="packageId">Optional package identifier (e.g., "com.ambilab.devui") for package-relative paths.</param>
        /// <returns>A Unity-relative asset path ("Assets/..." for project files or "Packages/[packageId]/..." for package files).</returns>
        [JetBrains.Annotations.NotNull]
        static string ConvertToUnityPath([JetBrains.Annotations.NotNull] string absolutePath, [CanBeNull] string packageId = null) {
            // If this is a package path, construct the "Packages/" path
            if (!string.IsNullOrEmpty(packageId)) {
                // Find the package to get its resolved path
                var package = PackageInfo.GetAllRegisteredPackages().FirstOrDefault(p => p.name == packageId);

                if (package != null) {
                    string packageRoot = package.resolvedPath;
                    string relativePath = Path.GetRelativePath(packageRoot, absolutePath);

                    return $"Packages/{packageId}/{relativePath}".Replace("\\", "/");
                }
            }

            // For non-package paths, make relative to project root
            string projectRoot = $"{Application.dataPath}/..";
            string normalizedRoot = Path.GetFullPath(projectRoot);
            string relPath = Path.GetRelativePath(normalizedRoot, absolutePath);

            // Convert Windows backslashes to forward slashes for Unity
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
        ///     Creates a configured ProcessStartInfo for running Aseprite.
        /// </summary>
        /// <param name="arguments">The command-line arguments for Aseprite.</param>
        /// <returns>A configured ProcessStartInfo object.</returns>
        [JetBrains.Annotations.NotNull]
        static ProcessStartInfo CreateAsepriteProcessStartInfo([JetBrains.Annotations.NotNull] string arguments) {
            return new ProcessStartInfo {
                WorkingDirectory = _workingPath,
                FileName = _asepritePath,
                Arguments = arguments,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardInput = true,
                RedirectStandardError = true
            };
        }


        /// <summary>
        ///     Checks if the process output contains errors.
        /// </summary>
        /// <param name="exitCode">The process exit code.</param>
        /// <param name="stdout">Standard output from the process.</param>
        /// <param name="stderr">Standard error from the process.</param>
        /// <returns>True if errors were detected, false otherwise.</returns>
        static bool HasProcessErrors(int exitCode, [CanBeNull] string stdout, [CanBeNull] string stderr) {
            return exitCode != 0 || !string.IsNullOrEmpty(stdout) && (stdout.Contains("Error") || stdout.Contains("error")) || !string.IsNullOrEmpty(stderr) && stderr.Length > 0;
        }


        /// <summary>
        ///     Builds an error message from process output and reports it to the user.
        /// </summary>
        /// <param name="fileName">The name of the file being processed.</param>
        /// <param name="exitCode">The process exit code.</param>
        /// <param name="stdout">Standard output from the process.</param>
        /// <param name="stderr">Standard error from the process.</param>
        static void ReportProcessError([JetBrains.Annotations.NotNull] string fileName, int exitCode, [CanBeNull] string stdout, [CanBeNull] string stderr) {
            string errorMsg = $"SpriteTools: Aseprite failed to process file: {fileName}";

            if (exitCode != 0)
                errorMsg += $"\nExit code: {exitCode}";

            if (!string.IsNullOrEmpty(stderr))
                errorMsg += $"\nStderr: {stderr}";

            if (!string.IsNullOrEmpty(stdout) && (stdout.Contains("Error") || stdout.Contains("error")))
                errorMsg += $"\nStdout: {stdout}";

            VLog.Error(errorMsg);
            EditorUtility.DisplayDialog("Aseprite Process Error", errorMsg, "OK");
        }


        /// <summary>
        ///     Executes an Aseprite process and captures its output.
        /// </summary>
        /// <param name="process">The process to execute.</param>
        /// <param name="fileName">The name of the file being processed (for error reporting).</param>
        /// <returns>A tuple containing exit code, stdout, stderr, and elapsed milliseconds.</returns>
        static async Task<(int exitCode, string stdout, string stderr, long elapsedMs)> ExecuteAsepriteProcessAsync([JetBrains.Annotations.NotNull] Process process, [JetBrains.Annotations.NotNull] string fileName) {
            var stopwatch = Stopwatch.StartNew();

            // Attempt to start the process
            if (!process.Start()) {
                string errorMsg = $"SpriteTools: Failed to start Aseprite process for file: {fileName}";

                VLog.Error(errorMsg);
                EditorUtility.DisplayDialog("Aseprite Process Error", errorMsg, "OK");

                return (-1, string.Empty, string.Empty, 0);
            }

            // Capture output for debugging
            string stdout = await process.StandardOutput.ReadToEndAsync();
            string stderr = await process.StandardError.ReadToEndAsync();

            await Task.Run(process.WaitForExit);
            int exitCode = process.ExitCode;
            stopwatch.Stop();

            return (exitCode, stdout, stderr, stopwatch.ElapsedMilliseconds);
        }


        /// <summary>
        ///     Executes Aseprite with given arguments and provides comprehensive error handling and logging.
        /// </summary>
        /// <param name="ase">The Aseprite file path to process.</param>
        /// <param name="arguments">Command-line arguments to pass to Aseprite executable.</param>
        /// <param name="processType">Process type identifier ("animation", "slices") for debug logging.</param>
        /// <returns>True if Aseprite processed the file successfully, false if any errors occurred.</returns>
        static async Task<bool> RunAsepriteWithLoggingAsync([CanBeNull] string ase, [JetBrains.Annotations.NotNull] string arguments, [JetBrains.Annotations.NotNull] string processType) {
            string fn = Path.GetFileName(ase);

            if (fn == null)
                return false;

            var process = new Process {
                StartInfo = CreateAsepriteProcessStartInfo(arguments)
            };

            (int exitCode, string stdout, string stderr, long elapsedMs) = await ExecuteAsepriteProcessAsync(process, fn);

            // Check if process failed to start
            if (exitCode == -1)
                return false;

            // Check for errors in stdout/stderr (Aseprite sometimes reports errors with exit code 0)
            if (HasProcessErrors(exitCode, stdout, stderr)) {
                ReportProcessError(fn, exitCode, stdout, stderr);

                return false;
            }

            // Log any warnings from Aseprite (non-error output)
            if (!string.IsNullOrEmpty(stderr))
                VLog.Error($"SpriteTools: Aseprite stderr for {fn}: {stderr}");

            if (!string.IsNullOrEmpty(stdout))
                VLog.Error($"SpriteTools: Aseprite output for {fn}: {stdout}");

#if DEBUG_IMPORTERS_SPRITES
            VLog.EditorDetail($"        \u2713 {fn} ({processType}) in {elapsedMs}ms");
#endif

            return true;
        }


        /// <summary>
        ///     Processes animated Aseprite files into frame sequences using animation tags.
        /// </summary>
        /// <param name="ase">The *-anim.aseprite file to process.</param>
        /// <param name="sourcePath">The source directory for generated PNG frame sequences.</param>
        /// <returns>A task representing the asynchronous processing operation.</returns>
        /// <remarks>
        ///     Uses Aseprite's {tag} placeholder to automatically organize frames:
        ///     - Creates subdirectories for each animation tag
        ///     - Generates numbered frames (e.g., Walk/Walk1.png, Walk/Walk2.png)
        ///     - Preserves animation timing and frame order
        ///     Only processes files ending in "-anim.aseprite"
        /// </remarks>
        static async Task ProcessAsepriteAnimationsAsync([CanBeNull] string ase, [JetBrains.Annotations.NotNull] string sourcePath) {
            try {
                // Output directly to source path - {tag} placeholder already includes directory structure
                string outputPath = Path.Combine(sourcePath, "{tag}1.png").Replace("\\", "/");
                string arguments = $"-b \"{ase}\" --save-as \"{outputPath}\"";

                await RunAsepriteWithLoggingAsync(ase, arguments, "animation");
            }
            catch (Exception ex) {
                string fn = Path.GetFileName(ase);
                string errorMsg = $"SpriteTools: Exception while processing Aseprite file: {fn}\n{ex.Message}";

                VLog.Error($"{errorMsg}\n{ex.StackTrace}");
                EditorUtility.DisplayDialog("Aseprite Process Error", errorMsg, "OK");
            }
        }


        /// <summary>
        ///     Handles flat image output when an Aseprite file has no slices.
        /// </summary>
        /// <param name="ase">The aseprite file that was processed.</param>
        /// <param name="sourcePath">The source directory where the flat image should be organized.</param>
        /// <remarks>
        ///     When Aseprite processes a file with no slices, it outputs a single PNG to the working directory.
        ///     This method moves that PNG into a subdirectory matching the source filename.
        /// </remarks>
        static void HandleFlatImageOutput([CanBeNull] string ase, [JetBrains.Annotations.NotNull] string sourcePath) {
            // Check if any PNG files were generated in the working directory (indicates flat image)
            string[] pngFiles = Directory.GetFiles(_workingPath, "*.png");

            if (pngFiles.Length == 0)
                return;

            string fn = Path.GetFileName(ase);
            string name = Path.GetFileNameWithoutExtension(ase);

#if DEBUG_IMPORTERS_SPRITES
            VLog.EditorDetail($"        \u2713 {fn} (flat image)");
#endif

            // Create subdirectory and move flat image there
            if (name == null) return;

            string outputSubdirectory = Path.Combine(sourcePath, name);
            Directory.CreateDirectory(outputSubdirectory);

            string destFileName = Path.Combine(outputSubdirectory, $"{name}.png");

            if (File.Exists(destFileName))
                File.Delete(destFileName);

            File.Move(pngFiles[0], destFileName);
        }


        /// <summary>
        ///     Processes Aseprite files with slices into individual sprite assets.
        /// </summary>
        /// <param name="ase">The Aseprite file to process (non-animation file).</param>
        /// <param name="sourcePath">The source directory for generated PNG sprites.</param>
        /// <returns>A task representing the asynchronous processing operation.</returns>
        /// <remarks>
        ///     Handles two output scenarios:
        ///     1. Files with slices:
        ///     - Uses {slice} placeholder to maintain slice hierarchy
        ///     - Creates PNGs matching slice names and paths
        ///     - Example: "DevUI/Button" slice creates "DevUI/Button.png"
        ///     2. Files without slices:
        ///     - Treats as flat image
        ///     - Creates subdirectory matching source filename
        ///     - Outputs single PNG with same name
        /// </remarks>
        static async Task ProcessAsepriteSlicesAsync([CanBeNull] string ase, [JetBrains.Annotations.NotNull] string sourcePath) {
            try {
                // Output directly to source path - {slice} placeholder already includes directory structure
                // For example: {slice} expands to "DevUI/TimingChartButtonOff" from slice name "DevUI/TimingChartButtonOff"
                string outputPath = Path.Combine(sourcePath, "{slice}.png").Replace("\\", "/");
                string arguments = $"-b -split-slices \"{ase}\" --save-as \"{outputPath}\"";
                bool success = await RunAsepriteWithLoggingAsync(ase, arguments, "slices");

                // Handle flat image output if no slices were found (only if processing succeeded)
                if (success)
                    HandleFlatImageOutput(ase, sourcePath);
            }
            catch (Exception ex) {
                string fn = Path.GetFileName(ase);
                string errorMsg = $"SpriteTools: Exception while processing Aseprite file: {fn}\n{ex.Message}";

                VLog.Error($"{errorMsg}\n{ex.StackTrace}");
                EditorUtility.DisplayDialog("Aseprite Process Error", errorMsg, "OK");
            }
        }


        /// <summary>
        ///     Processes all Aseprite files in a source directory, handling both animations and sliced sprites.
        /// </summary>
        /// <param name="pathPair">Configuration object containing source/target paths and package metadata.</param>
        /// <returns>A task representing the complete processing operation for this path pair.</returns>
        /// <remarks>
        ///     - Skips readonly directories (e.g., git-based packages)
        ///     - Processes "*-anim.aseprite" files as animations
        ///     - Processes other .aseprite files as sliced sprites
        ///     - Uses package metadata for logging and path resolution
        /// </remarks>
        static async Task ProcessInputPathAsync(SpritePathPair pathPair) {
            _workingPath = pathPair.SourcePath;

            // Skip readonly directories (e.g., packages imported via git)
            if (!IsDirectoryWritable(_workingPath)) {
#if DEBUG_IMPORTERS_SPRITES
                VLog.EditorDetail($"    Skipping '{pathPair.PackageName}' - directory is readonly (sprites already committed)");
#endif
                return;
            }

            var files = GetAsepriteFiles();

            if (files.Count == 0) {
#if DEBUG_IMPORTERS_SPRITES
                VLog.EditorDetail($"    No '*.aseprite' files found in '{pathPair.PackageName}' Sprites directory");
#endif

                return;
            }

            _asepritePath = asepritePaths.FirstOrDefault(File.Exists);

            if (_asepritePath == null) {
                VLog.Error($"Aseprite executable cannot be found at these locations:\n{string.Join("\n", asepritePaths)}");

                return;
            }

#if DEBUG_IMPORTERS_SPRITES
            VLog.EditorDetail($"    Processing Aseprite files in '{pathPair.PackageName}' ({_workingPath})...");
#endif

            // Process each Aseprite file
            foreach (string ase in files.Where(static ase => ase != null))
                if (ase.EndsWith("-anim.aseprite", StringComparison.Ordinal))
                    await ProcessAsepriteAnimationsAsync(ase, pathPair.SourcePath);
                else
                    await ProcessAsepriteSlicesAsync(ase, pathPair.SourcePath);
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
        ///         After processing, re-imports all affected .sp sprite pack files to update Unity's asset database.
        ///     </para>
        /// </remarks>
        [MenuItem("Tools/Refresh Sprites %&l", false)]
        static async void RefreshSprites() {
            try {
                VLog.Editor("Refreshing sprites...");

                // Begin batch processing to prevent multiple hot reload triggers
                AssetChangeDetector.BeginBatchProcessing();

                // Discover all sprite paths in the project and packages
                var pathPairs = DiscoverSpritePaths();

                if (pathPairs.Count == 0) {
                    VLog.Warning("No Sprites directories found in project or packages");

                    return;
                }

                VLog.EditorDetail($"    Found {pathPairs.Count} sprite source(s): {string.Join(", ", pathPairs.Select(static p => p.PackageName))}");

                // Process each sprite path pair
                foreach (var pathPair in pathPairs)
                    await ProcessInputPathAsync(pathPair);

                // Re-import assets for each target path
                foreach (var pathPair in pathPairs)
                    ReimportAssets(pathPair);

                // End batch processing and trigger single hot reload
                AssetChangeDetector.EndBatchProcessing();

                VLog.Editor("Sprite refresh done");
            }
            catch (Exception e) {
                VLog.Error($"Sprite refresh failed: {e.Message}");

                // Ensure batch processing is ended even if an error occurs
                AssetChangeDetector.EndBatchProcessing();
            }
        }


        /// <summary>
        ///     Re-imports all the assets in the target sprite path.
        /// </summary>
        /// <param name="pathPair">The sprite path pair containing target path and package information.</param>
        [SuppressMessage("ReSharper", "LoopCanBeConvertedToQuery")]
        static void ReimportAssets(SpritePathPair pathPair) {
            string targetPath = pathPair.TargetPath;

            if (!Directory.Exists(targetPath)) {
#if DEBUG_IMPORTERS_SPRITES
                VLog.Warning($"Target directory '{targetPath}' does not exist, skipping re-import");
#endif

                return;
            }

            // List all the *.sp files in the target directory
            var files = new List<string>();

            foreach (string file in Directory.EnumerateFiles(targetPath))
                if (file != null && file.ToLower().EndsWith("sp", StringComparison.Ordinal))
                    files.Add(file);

            if (files.Count == 0) {
#if DEBUG_IMPORTERS_SPRITES
                VLog.Warning($"No '*.sp' files found in '{targetPath}'; skipping re-import");
#endif

                return;
            }

#if DEBUG_IMPORTERS_SPRITES
            VLog.EditorDetail($"    Re-importing assets in '{targetPath}'...");
#endif

            foreach (string sp in files) {
                // Convert absolute path to Unity-relative path for AssetDatabase
                string unityPath = ConvertToUnityPath(sp, pathPair.PackageId);

#if DEBUG_IMPORTERS_SPRITES
                VLog.EditorDetail($"    \u2713 {Path.GetFileName(sp)} -> {unityPath}");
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
