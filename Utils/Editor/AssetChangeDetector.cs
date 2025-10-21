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
    ///     Detects changes to sprite assets and triggers hot reload for sprite packs.
    ///     This works in Unity Editor to detect when sprite files are modified.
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
        ///     Called when assets are imported, deleted, or moved.
        /// </summary>
        /// <param name="imported">Array of imported asset paths</param>
        /// <param name="deleted">Array of deleted asset paths (unused)</param>
        /// <param name="moved">Array of moved asset paths</param>
        /// <param name="movedFromAssetPaths">Array of original paths for moved assets (unused)</param>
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
        ///     Check if the given asset path is a sprite-related asset that we care about.
        /// </summary>
        /// <param name="assetPath">Path to the asset</param>
        /// <returns>True if this is a sprite asset we should monitor</returns>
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
