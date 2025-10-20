// ReSharper disable UnusedMember.Global


using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Random = UnityEngine.Random;


namespace Ambilab.Utils
{
    /// <summary>
    ///     Represents a collection of random audio assets.
    ///     Allows loading multiple audio clips and playing a random clip from the collection.
    /// </summary>
    /// <remarks>
    ///     This class manages a list of audio assets and provides methods to load new assets
    ///     and play a random one.
    ///     Implements IDisposable to ensure proper cleanup of audio resources.
    ///     Always call Dispose() when you're done using this object to prevent memory leaks.
    /// </remarks>
    internal sealed class RandomAudioAsset : IDisposable
    {
        /// <summary>
        ///     The list of loaded audio assets.
        /// </summary>
        private List<AudioAsset> audioAssets;

        /// <summary>
        ///     Flag to track whether this object has been disposed.
        /// </summary>
        private bool disposed;


        /// <summary>
        ///     Releases all resources used by this <see cref="RandomAudioAsset" /> instance.
        /// </summary>
        /// <remarks>
        ///     Call this method when you are finished using the RandomAudioAsset.
        ///     After calling Dispose(), the object should not be used again.
        /// </remarks>
        public void Dispose()
        {
            Dispose(true);
        }


        /// <summary>
        ///     Releases the resources used by the <see cref="RandomAudioAsset" />.
        /// </summary>
        /// <param name="disposing">
        ///     True to release managed resources.
        /// </param>
        private void Dispose(bool disposing)
        {
            if (disposed)
                return;

            if (disposing)
            {
                // Dispose managed resources
                if (audioAssets != null)
                {
                    foreach (var audioAsset in audioAssets)
                        audioAsset.Unload();

                    audioAssets.Clear();
                    audioAssets = null;
                }
            }

            disposed = true;
        }


        /// <summary>
        ///     Loads an audio clip into the asset collection.
        /// </summary>
        /// <param name="path">The path to the audio clip. Must not be null.</param>
        /// <exception cref="ArgumentNullException">
        ///     Thrown when the <paramref name="path" /> argument is null.
        /// </exception>
        /// <exception cref="ObjectDisposedException">
        ///     Thrown when this object has been disposed.
        /// </exception>
        /// <remarks>
        ///     This method is not thread-safe. Ensure that all loading operations
        ///     are performed on the main thread or properly synchronized.
        /// </remarks>
        internal void Load([NotNull] string path)
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(RandomAudioAsset));

            if (path == null)
                throw new ArgumentNullException(nameof(path));

            audioAssets ??= new List<AudioAsset>();

            var audioAsset = new AudioAsset();

            audioAsset.Load(path);

            audioAssets.Add(audioAsset);
        }


        /// <summary>
        ///     Plays a random audio asset from the loaded assets.
        /// </summary>
        /// <param name="volume">The volume at which the audio asset should be played.</param>
        /// <exception cref="ObjectDisposedException">
        ///     Thrown when this object has been disposed.
        /// </exception>
        /// <remarks>
        ///     If no audio assets are loaded, this method will not play anything.
        ///     This method uses Unity Random class to select an asset, which may not be
        ///     suitable for all randomization needs.
        ///     Consider using a different randomization method if a more controlled distribution is required.
        /// </remarks>
        internal void RandomPlay(float volume)
        {
            if (disposed)
                throw new ObjectDisposedException(nameof(RandomAudioAsset));

            if (audioAssets == null || audioAssets.Count == 0)
                return; // no audio assets to play

            RB.SoundPlay(audioAssets[Random.Range(0, audioAssets.Count)], volume);
        }
    }
}
