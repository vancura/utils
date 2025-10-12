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


// Note: This file uses conditional compilation with DEBUG_IMPORTERS_SPRITES.
// When defined, it enables additional debug logging for sprite import operations.


namespace Ambilab.Utils.Editor {


    /// <summary>
    ///     Provides functionality for sprite operations, including processing Aseprite files
    ///     and refreshing Unity sprites.
    /// </summary>
    /// <remarks>
    ///     This class contains methods for handling Aseprite files, converting them to Unity-compatible
    ///     sprites, and managing the sprite import process.
    ///     GD-51: Add error handling to Aseprite process execution
    ///     GD-52: Make Aseprite path configurable via EditorPrefs
    ///     GD-53: Add progress bar for refresh operations
    ///     GD-54: Fix file deletion without existence check
    /// </remarks>
    public static class SpriteTools {


        /// <summary>
        ///     The original path where Aseprite files are located (will be prefixed with Application.dataPath).
        /// </summary>
        const string OrigSpritePath = "/Sprites"; // will be prefixed with Application.dataPath

        const string TargetSpritePath = "Assets/Resources/Sprites";

        static string _asepritePath;
        static bool _prevFocused;
        static string _workingPath;

        static readonly List<string> asepritePaths = new() {
            "/Applications/Aseprite.app/Contents/MacOS/aseprite",
            @"C:\Program Files\Aseprite\Aseprite.exe"
        };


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
        ///     Processes the animated aseprite file.
        /// </summary>
        /// <param name="ase">The aseprite file to process.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <example>
        ///     <code lang="csharp">
        ///     await ProcessAsepriteAnimationsAsync("path/to/file.aseprite");
        ///     </code>
        /// </example>
        static async Task ProcessAsepriteAnimationsAsync([CanBeNull] string ase) {
#if DEBUG_IMPORTERS_SPRITES
            string fn = Path.GetFileName(ase);
#endif

            // Execute Aseprite command line tool
            var process = new Process {
                StartInfo = new ProcessStartInfo {
                    WorkingDirectory = _workingPath,
                    FileName = _asepritePath,
                    Arguments = $"-b \"{ase}\" --save-as {{tag}}1.png",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardInput = true,
                    RedirectStandardError = true
                }
            };

            var stopwatch = Stopwatch.StartNew();
            process.Start();
            await Task.Run(() => process.WaitForExit());
            stopwatch.Stop();

#if DEBUG_IMPORTERS_SPRITES
            VLog.Editor($"  \u2713 {fn} (animation) in {stopwatch.ElapsedMilliseconds}ms");
#endif
        }


        /// <summary>
        ///     Processes the sliced aseprite file.
        ///     If no slices in the file, treat it as a flat document, resulting in a single PNG file.
        /// </summary>
        /// <param name="ase">The aseprite file to process.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <example>
        ///     <code lang="csharp">
        ///     await ProcessAsepriteSlicesAsync("path/to/file.aseprite");
        ///     </code>
        /// </example>
        static async Task ProcessAsepriteSlicesAsync([CanBeNull] string ase) {
#if DEBUG_IMPORTERS_SPRITES
            string fn = Path.GetFileName(ase);
#endif

            // Execute Aseprite command line tool
            var process = new Process {
                StartInfo = new ProcessStartInfo {
                    WorkingDirectory = _workingPath,
                    FileName = _asepritePath,
                    Arguments = $"-b -split-slices \"{ase}\" --save-as {{slice}}.png",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardInput = true,
                    RedirectStandardError = true
                }
            };

            var stopwatch = Stopwatch.StartNew();
            process.Start();
            await Task.Run(() => process.WaitForExit());

            // If no slices in Aseprite file, treat as a flat document.
            string[] f = Directory.GetFiles(_workingPath, ".png");

            if (f.Length > 0) {
#if DEBUG_IMPORTERS_SPRITES
                VLog.Editor($"  \u2713 {fn} (flat image)");
#endif

                string name = Path.GetFileNameWithoutExtension(ase);
                string destFileName = $"{TargetSpritePath}/{name}.png";

                File.Delete(destFileName);
                File.Move(f[0], destFileName);
            }

#if DEBUG_IMPORTERS_SPRITES
            VLog.Editor($"  \u2713 {fn} (slices) in {stopwatch.ElapsedMilliseconds}ms");
#endif
        }


        /// <summary>
        ///     Processes all the Aseprite files in the original sprite path.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        /// <example>
        ///     <code lang="csharp">
        ///     await ProcessInputPathAsync();
        ///     </code>
        /// </example>
        static async Task ProcessInputPathAsync() {
            _workingPath = $"{Application.dataPath}/..{OrigSpritePath}";

            var files = GetAsepriteFiles();

            if (files.Count == 0) {
                VLog.Editor("No '*.aseprite' files found in the Sprites directory");

                return;
            }

            _asepritePath = asepritePaths.FirstOrDefault(File.Exists);

            if (_asepritePath == null) {
                VLog.Editor($"Aseprite executable cannot be found at these locations:\n{string.Join("\n", asepritePaths)}");

                return;
            }

#if DEBUG_IMPORTERS_SPRITES
            VLog.Editor($"Processing Aseprite files in '{_workingPath}'...");
#endif

            // Process each Aseprite file
            foreach (string ase in files.Where(static ase => ase != null)) {
                if (ase.EndsWith("-anim.aseprite", StringComparison.Ordinal)) {
                    await ProcessAsepriteAnimationsAsync(ase);
                }
                else {
                    await ProcessAsepriteSlicesAsync(ase);
                }
            }
        }


        /// <summary>
        ///     Refreshes the sprites by processing Aseprite files and reimporting assets.
        /// </summary>
        /// <remarks>
        ///     This method is registered as a menu item in the Unity Editor under “Tools/Refresh Sprites”.
        ///     It can be triggered with the keyboard shortcut Ctrl+Alt+L (Cmd+Alt+L on macOS).
        /// </remarks>
        [MenuItem("Tools/Refresh Sprites %&l", false)]
        static async void RefreshSprites() {
#if DEBUG_IMPORTERS_SPRITES
            VLog.Editor("Refreshing sprites...");
#endif

            await ProcessInputPathAsync();

            ReimportAssets();

            VLog.Editor("Sprite refresh done");
        }


        /// <summary>
        ///     Reimports all the assets in the target sprite path.
        /// </summary>
        [SuppressMessage("ReSharper", "LoopCanBeConvertedToQuery")]
        static void ReimportAssets() {
            // List all the *.sp files in the target directory.
            var files = new List<string>();

            foreach (string file in Directory.EnumerateFiles(TargetSpritePath)) {
                if (file != null && file.ToLower().EndsWith("sp", StringComparison.Ordinal)) {
                    files.Add(file);
                }
            }

            if (files.Count == 0) {
                VLog.Editor("No '*.sp' files found in the target directory");

                return;
            }

#if DEBUG_IMPORTERS_SPRITES
            VLog.Editor($"Reimporting assets in '{TargetSpritePath}'...");
#endif

            foreach (string sp in files) {
                // Extract filename with the extension from the full path.
#if DEBUG_IMPORTERS_SPRITES
                VLog.Editor($"  \u2713 {Path.GetFileName(sp)}");
#endif

                AssetDatabase.ImportAsset(sp, ImportAssetOptions.ForceUpdate);
            }
        }
    }


}
