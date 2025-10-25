// ReSharper disable UnusedMember.Global
// ReSharper disable UnusedType.Global


using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Random = UnityEngine.Random;


namespace Ambilab.Utils {


    /// <summary>
    ///     Manages a collection of audio assets that can be played randomly.
    /// </summary>
    /// <remarks>
    ///     This class provides functionality to load and manage multiple audio assets,
    ///     with the ability to play a random one from the collection.
    ///     Implements IDisposable pattern for proper resource management.
    /// </remarks>
    sealed class RandomAudioAsset : IDisposable {


        /// <summary>
        ///     The list of loaded audio assets.
        /// </summary>
        List<AudioAsset> audioAssets;

        /// <summary>
        ///     Flag to track whether this object has been disposed.
        /// </summary>
        bool disposed;


        /// <summary>
        ///     Releases all resources used by this <see cref="RandomAudioAsset" /> instance.
        /// </summary>
        /// <remarks>
        ///     This method cleans up all loaded audio assets and marks the instance as disposed.
        ///     Any subsequent calls to Load or RandomPlay will throw ObjectDisposedException.
        /// </remarks>
        public void Dispose() {
            Dispose(true);
        }


        /// <summary>
        ///     Loads an audio clip from the specified path and adds it to the collection.
        /// </summary>
        /// <param name="path">The path to the audio clip. Must not be null.</param>
        /// <exception cref="ArgumentNullException">
        ///     Thrown when the <paramref name="path" /> argument is null.
        /// </exception>
        /// <exception cref="ObjectDisposedException">
        ///     Thrown when this object has been disposed.
        /// </exception>
        /// <remarks>
        ///     Creates a new AudioAsset instance for the specified path and adds it to the collection.
        ///     Initializes the audio assets list if it hasn't been created yet.
        /// </remarks>
        internal void Load([NotNull] string path) {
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
        ///     Plays a random audio asset from the collection at the specified volume.
        /// </summary>
        /// <param name="volume">The volume level for playback.</param>
        /// <exception cref="ObjectDisposedException">
        ///     Thrown when this object has been disposed.
        /// </exception>
        /// <remarks>
        ///     Uses Unity's Random.Range to select an asset from the collection.
        ///     If the collection is empty or null, the method returns without playing anything.
        ///     Playback is handled through the RB.SoundPlay system.
        /// </remarks>
        internal void RandomPlay(float volume) {
            if (disposed)
                throw new ObjectDisposedException(nameof(RandomAudioAsset));

            if (audioAssets == null || audioAssets.Count == 0)
                return;

            RB.SoundPlay(audioAssets[Random.Range(0, audioAssets.Count)], volume);
        }


        /// <summary>
        ///     Releases the resources used by the <see cref="RandomAudioAsset" />.
        /// </summary>
        /// <param name="disposing">
        ///     True to release managed resources.
        /// </param>
        void Dispose(bool disposing) {
            if (disposed)
                return;

            if (disposing)
                if (audioAssets != null) {
                    foreach (var audioAsset in audioAssets)
                        audioAsset.Unload();

                    audioAssets.Clear();
                    audioAssets = null;
                }

            disposed = true;
        }


    }


}
