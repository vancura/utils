using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;


namespace Ambilab.Utils {


    /// <inheritdoc />
    /// <summary>
    ///     Simple main thread dispatcher for Unity.
    ///     This class is used to dispatch actions to the main thread.
    /// </summary>
    /// <remarks>
    ///     ⚠️ SPECIAL NON-RETROBLIT CLASS ⚠️
    ///     This class intentionally deviates from RetroBlit architectural patterns.
    ///     It MUST inherit from MonoBehaviour to provide Unity threading capabilities.
    ///     DO NOT refactor this class to match RetroBlit patterns:
    ///     - DO NOT convert to plain C# class
    ///     - DO NOT remove MonoBehaviour inheritance
    ///     - DO NOT convert to lazy singleton pattern
    ///     This class provides thread-safe operation queuing from background threads
    ///     to Unity's main thread, which requires MonoBehaviour lifecycle integration.
    ///     For all other game systems, follow RetroBlit patterns documented in
    ///     RETROBLIT_BEST_PRACTICES.md and CLAUDE.md.
    /// </remarks>
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    public sealed class MainThreadDispatcher : MonoBehaviour {
        [JetBrains.Annotations.NotNull]
        static readonly Lazy<MainThreadDispatcher> lazy = new(static () => {
            var go = new GameObject("UnityMainThreadDispatcher");
            var instance = go.AddComponent<MainThreadDispatcher>();

            // Make sure the dispatcher is not destroyed when reloading scenes.
            DontDestroyOnLoad(go);

            return instance;
        });


        readonly Queue<Action> executionQueue = new();


        [JetBrains.Annotations.NotNull]
        public static MainThreadDispatcher Instance => lazy.Value;


        /// <summary>
        ///     Processes the queue of actions during each frame update.
        ///     All queued actions are executed on the main Unity thread.
        /// </summary>
        void Update() {
            lock (executionQueue)
                while (executionQueue.Count > 0)
                    executionQueue.Dequeue().Invoke();
        }


        /// <summary>
        ///     Enqueue an action to be executed on the main thread.
        /// </summary>
        /// <param name="action">The action to be executed.</param>
        /// <exception cref="ArgumentNullException">Thrown when action is null.</exception>
        public void Enqueue([JetBrains.Annotations.NotNull] Action action) {
            if (action == null)
                throw new ArgumentNullException(nameof(action));

            lock (executionQueue)
                executionQueue.Enqueue(action);
        }


    }


}
