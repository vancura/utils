using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;


namespace Ambilab.Utils
{
    /// <summary>
    ///     Simple main thread dispatcher for Unity.
    ///     This class is used to dispatch actions to the main thread.
    /// </summary>
    [SuppressMessage("ReSharper", "UnusedMember.Global")]
    [SuppressMessage("ReSharper", "UnusedMember.Local")]
    public class MainThreadDispatcher : MonoBehaviour
    {
        [JetBrains.Annotations.NotNull] private static readonly Lazy<MainThreadDispatcher> lazy = new(static () =>
        {
            var go = new GameObject("UnityMainThreadDispatcher");
            var instance = go.AddComponent<MainThreadDispatcher>();

            DontDestroyOnLoad(go);

            return instance;
        });


        private readonly Queue<Action> _executionQueue = new();

        [JetBrains.Annotations.NotNull] public static MainThreadDispatcher Instance => lazy.Value;


        /// <summary>
        ///     Update is called once per frame.
        ///     This is used to dispatch actions to the main thread.
        /// </summary>
        private void Update()
        {
            lock (_executionQueue)
            {
                while (_executionQueue.Count > 0) _executionQueue.Dequeue().Invoke();
            }
        }


        /// <summary>
        ///     Enqueue an action to be executed on the main thread.
        /// </summary>
        /// <param name="action">The action to be executed.</param>
        public void Enqueue(Action action)
        {
            lock (_executionQueue) _executionQueue.Enqueue(action);
        }
    }
}
