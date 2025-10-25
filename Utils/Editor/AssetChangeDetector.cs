#if UNITY_EDITOR


// ReSharper disable UnusedMember.Global
// ReSharper disable UnusedMember.Local


using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Ambilab.ProjectDobromilVajgl.Systems;
using UnityEditor;


namespace Ambilab.Utils.Editor {


    /// <inheritdoc />
    /// <summary>
    ///     Unity Editor asset post-processor that monitors sprite asset changes and manages hot reload triggers.
    ///     Handles both individual sprite modifications and batch processing operations with debounce protection.
    /// </summary>
    public sealed class AssetChangeDetector : AssetPostprocessor {


        /// <summary>
        ///     Flag to indicate if we're currently in a batch sprite processing operation.
        ///     When true, individual sprite changes won't trigger hot reload immediately.
        /// </summary>
        static bool _isBatchProcessing;

        /// <summary>
        ///     Timestamp when batch processing ended, used to implement a debounce period.
        /// </summary>
        static double _batchEndTime;


        /// <summary>
        ///     Processes asset changes in the Unity Editor and triggers hot reload for sprite-related modifications.
        ///     Handles both individual and batch processing scenarios with debounce protection.
        /// </summary>
        /// <param name="imported">Array of paths to newly imported or modified assets</param>
        /// <param name="deleted">Array of paths to deleted assets (currently unused in processing)</param>
        /// <param name="moved">Array of paths to assets that have been moved to new locations</param>
        /// <param name="movedFromAssetPaths">Array of original paths for moved assets (currently unused in processing)</param>
        [SuppressMessage("ReSharper", "UnusedParameter.Local")]
        static void OnPostprocessAllAssets([JetBrains.Annotations.NotNull] string[] imported, string[] deleted, string[] moved, string[] movedFromAssetPaths) {
            bool spriteChanged = false;

            // Check for sprite asset changes.
            foreach (string assetPath in imported.Where(static assetPath => IsSpriteAsset(assetPath))) {
                spriteChanged = true;

                VLog.EditorDetail($"    Sprite asset changed: {assetPath}");

                break;
            }

            // Check for sprite asset deletions.
            if (!spriteChanged)
                foreach (string assetPath in moved.Where(static assetPath => IsSpriteAsset(assetPath))) {
                    spriteChanged = true;

                    VLog.EditorDetail($"    Sprite asset moved: {assetPath}");

                    break;
                }

            // ReSharper disable once InvertIf
            // Check for sprite asset modifications.
            if (spriteChanged) {
                if (_isBatchProcessing)
                    VLog.EditorDetail("        Sprite change detected during batch processing - deferring hot reload");
                else if (IsWithinDebouncePeriod())
                    VLog.EditorDetail("        Sprite change detected within debounce period - skipping");
                else {
                    VLog.EditorDetail("        Sprite change detected - triggering hot reload");

                    // Use EditorApplication.delayCall to ensure this runs after asset processing.
                    EditorApplication.delayCall += HotReloadManager.NotifyHotReload;
                }
            }
        }


        /// <summary>
        ///     Determines if an asset is a monitored sprite asset based on its path and extension.
        ///     Checks for both standard sprite files (.png) and RetroBlit sprite pack files (.sp.rb).
        /// </summary>
        /// <param name="assetPath">Full path to the asset within the project</param>
        /// <returns>True if the asset is a monitored sprite asset, false otherwise</returns>
        static bool IsSpriteAsset([JetBrains.Annotations.NotNull] string assetPath) {
            // Check for sprite pack files.
            if (assetPath.Contains("Sprites/") && (assetPath.EndsWith(".png", StringComparison.Ordinal) || assetPath.EndsWith(".sp.rb", StringComparison.Ordinal) || assetPath.Contains("spritepack")))
                return true;

            // Check for RetroBlit sprite pack files specifically.
            // ReSharper disable once ConvertIfStatementToReturnStatement
            if (assetPath.Contains("Resources/Sprites/") && assetPath.EndsWith(".png", StringComparison.Ordinal))
                return true;

            return false;
        }


        /// <summary>
        ///     Check if we're within the debounce period after batch processing ended.
        ///     This prevents multiple hot reload triggers for delayed asset imports.
        /// </summary>
        /// <returns>True if we're within the debounce period (5 seconds)</returns>
        static bool IsWithinDebouncePeriod() {
            if (_batchEndTime == 0)
                return false; // not in batch processing mode, so we're not within the debounce period

            double currentTime = EditorApplication.timeSinceStartup;
            const double debouncePeriod = 5.0; // 5 seconds debounce period

            return currentTime - _batchEndTime < debouncePeriod;
        }


        /// <summary>
        ///     Begin batch sprite processing mode.
        ///     During this mode, individual sprite changes won't trigger hot reload immediately.
        /// </summary>
        internal static void BeginBatchProcessing() {
            _isBatchProcessing = true;
            _batchEndTime = 0;

            VLog.Editor("AssetChangeDetector: Beginning batch sprite processing");
        }


        /// <summary>
        ///     End batch sprite processing mode and trigger hot reload.
        ///     This should be called after all sprite processing is complete.
        /// </summary>
        internal static void EndBatchProcessing() {
            _isBatchProcessing = false;
            _batchEndTime = EditorApplication.timeSinceStartup;

            VLog.Editor("AssetChangeDetector: Ending batch sprite processing - triggering hot reload");

            // Use EditorApplication.delayCall to ensure this runs after asset processing
            EditorApplication.delayCall += HotReloadManager.NotifyHotReload;
        }


    }


}


#endif
