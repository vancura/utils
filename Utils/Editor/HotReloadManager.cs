#if UNITY_EDITOR


// ReSharper disable UnusedMember.Global


using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEditor;


namespace Ambilab.Utils.Editor {


    /// <summary>
    ///     Manages hot reload functionality by notifying registered subscribers when code changes occur.
    ///     Supports both interface-based and event-based subscription methods.
    /// </summary>
    public static class HotReloadManager {


        static readonly List<IHotReloadSubscriber> subscribers = new();


        /// <summary>
        ///     Gets the current number of registered subscribers.
        /// </summary>
        public static int SubscriberCount => subscribers.Count;


        /// <summary>
        ///     Event triggered when a hot reload occurs. Subscribers can listen to this event to respond to code changes.
        /// </summary>
        public static event Action OnHotReloadEvent;


        /// <summary>
        ///     Registers a subscriber to receive hot reload notifications.
        /// </summary>
        /// <param name="subscriber">The subscriber implementing IHotReloadSubscriber interface.</param>
        /// <exception cref="ArgumentNullException">Thrown when subscriber is null.</exception>
        public static void RegisterSubscriber([NotNull] IHotReloadSubscriber subscriber) {
            if (subscriber == null)
                throw new ArgumentNullException(nameof(subscriber));

            if (subscribers.Contains(subscriber))
                return;

            subscribers.Add(subscriber);

#if HOTRELOAD_VERBOSE
            VLog.Editor($"HotReloadManager: Registered subscriber {subscriber.GetType().Name}");
#endif
        }


        /// <summary>
        ///     Unregisters a subscriber from receiving hot reload notifications.
        /// </summary>
        /// <param name="subscriber">The subscriber to unregister.</param>
        /// <exception cref="ArgumentNullException">Thrown when subscriber is null.</exception>
        public static void UnregisterSubscriber([NotNull] IHotReloadSubscriber subscriber) {
            if (subscriber == null)
                throw new ArgumentNullException(nameof(subscriber));

            if (subscribers.Remove(subscriber)) {
#if HOTRELOAD_VERBOSE
                VLog.Editor($"HotReloadManager: Unregistered subscriber {subscriber.GetType().Name}");
#endif
            }
        }


        /// <summary>
        ///     Removes all registered subscribers from the notification list.
        /// </summary>
        public static void ClearSubscribers() {
            subscribers.Clear();

#if HOTRELOAD_VERBOSE
            VLog.Editor("HotReloadManager: Cleared all subscribers");
#endif
        }


        /// <summary>
        ///     Triggers hot reload notifications to all registered subscribers.
        ///     Notifies both interface-based and event-based subscribers.
        /// </summary>
        public static void NotifyHotReload() {
#if HOTRELOAD_VERBOSE
            VLog.GameFlow("——— Hot reload detected ———");
#endif

            NotifySubscribers();
        }


        /// <summary>
        ///     Notifies all registered subscribers about hot reload event.
        ///     Handles both interface-based subscribers and event-based subscribers separately,
        ///     with error handling for each notification type.
        /// </summary>
        static void NotifySubscribers() {
#if HOTRELOAD_VERBOSE
            VLog.Editor($"HotReloadManager: Notifying {subscribers.Count} subscribers about hot reload");
#endif

            // Notify interface-based subscribers.
            foreach (var subscriber in subscribers.ToList()) // ToList to avoid collection modification issues
                try {
                    subscriber.OnHotReload();
                }
                catch (Exception e) {
                    VLog.Error($"HotReloadManager: Error notifying subscriber {subscriber.GetType().Name}: {e.Message}");
                }

            // Notify event-based subscribers.
            try {
                OnHotReloadEvent?.Invoke();
            }
            catch (Exception e) {
                VLog.Error($"HotReloadManager: Error in hot reload event: {e.Message}");
            }
        }


#if UNITY_EDITOR


        /// <summary>
        ///     Resets the hot reload manager state when entering play mode in the Unity Editor.
        ///     Clears all registered subscribers and event handlers to ensure a clean state for the new play session.
        /// </summary>
        /// <param name="_">Enter play mode options (unused)</param>
        [InitializeOnEnterPlayMode]
        static void OnEnterPlaymodeInEditor(EnterPlayModeOptions _) {
            subscribers.Clear();
            OnHotReloadEvent = null;

#if HOTRELOAD_VERBOSE
            VL.Editor("HotReloadManager: Cleared subscribers and events for new play session");
#endif
        }


#endif


    }


}


#endif
