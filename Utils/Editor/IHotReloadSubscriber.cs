#if UNITY_EDITOR


namespace Ambilab.Utils.Editor {


    /// <summary>
    ///     Interface for components that need to respond to hot reload events in the Unity Editor.
    ///     Subscribers will be notified when sprite assets are modified, moved, or batch processed.
    /// </summary>
    public interface IHotReloadSubscriber {


        /// <summary>
        ///     Called when a hot reload event occurs, typically after sprite asset changes are detected.
        ///     Implement this method to handle any necessary updates or refreshes in response to asset changes.
        /// </summary>
        void OnHotReload();


    }


}


#endif