using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Random = UnityEngine.Random;


namespace Ambilab.Utils {


    /// <summary>
    ///     Represents a collection of random audio assets.
    ///     Allows loading multiple audio clips and playing a random clip from the collection.
    /// </summary>
    /// <remarks>
    ///     This class manages a list of audio assets and provides methods to load new assets
    ///     and play a random one.
    ///     It also handles proper unloading of assets when the instance is destroyed.
    ///     GD-46: Make class public with pitch variation support
    ///     GD-47: Implement IDisposable instead of relying on finalizer
    /// </remarks>
    sealed class RandomAudioAsset {


        /// <summary>
        ///     The list of loaded audio assets.
        /// </summary>
        List<AudioAsset> _audioAssets;


        /// <summary>
        ///     Finalizes an instance of the <see cref="RandomAudioAsset" /> class.
        ///     Unloads all audio clips when the instance is destroyed.
        /// </summary>
        /// <remarks>
        ///     This finalizer ensures that all loaded audio assets are properly unloaded
        ///     to prevent memory leaks.
        ///     However, it is generally better to explicitly call a dispose method
        ///     (if implemented) rather than relying on the finalizer.
        /// </remarks>
        ~RandomAudioAsset() {
            // Remove all audio clips from the list.
            if (_audioAssets == null) {
                VLog.Warning("Audio assets were already unloaded");
            }
            else {
                foreach (var audioAsset in _audioAssets) {
                    audioAsset.Unload();
                }

                _audioAssets.Clear();
            }

            _audioAssets = null;
        }


        /// <summary>
        ///     Loads an audio clip into the asset collection.
        /// </summary>
        /// <param name="path">The path to the audio clip. Must not be null.</param>
        /// <exception cref="ArgumentNullException">
        ///     Thrown when the <paramref name="path" /> argument is null.
        /// </exception>
        /// <remarks>
        ///     This method is not thread-safe. Ensure that all loading operations
        ///     are performed on the main thread or properly synchronized.
        /// </remarks>
        internal void Load([NotNull] string path) {
            if (path == null) {
                throw new ArgumentNullException(nameof(path));
            }

            _audioAssets ??= new List<AudioAsset>();

            var audioAsset = new AudioAsset();

            audioAsset.Load(path);

            _audioAssets.Add(audioAsset);
        }


        /// <summary>
        ///     Plays a random audio asset from the loaded assets.
        /// </summary>
        /// <param name="volume">The volume at which the audio asset should be played.</param>
        /// <remarks>
        ///     If no audio assets are loaded, this method will not play anything.
        ///     This method uses Unity Random class to select an asset, which may not be
        ///     suitable for all randomization needs.
        ///     Consider using a different randomization method if a more controlled distribution is required.
        /// </remarks>
        internal void RandomPlay(float volume) {
            if (_audioAssets == null) {
                return; // no audio assets to play
            }

            RB.SoundPlay(_audioAssets[Random.Range(0, _audioAssets.Count)], volume);
        }
    }


}
