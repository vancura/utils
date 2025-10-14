#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;


namespace Ambilab.Utils.Editor
{
    /// <summary>
    ///     Utility class to toggle the “Play In Background” setting in Unity Editor.
    /// </summary>
    /// <remarks>
    ///     This class provides functionality to toggle the setting that defines whether the game should continue
    ///     running when the Unity Editor window is not in focus.
    /// </remarks>
    [InitializeOnLoad]
    public static class PlayInBackground
    {
        /// <summary>
        ///     The menu item path in the Unity Editor.
        /// </summary>
        private const string Item = "Edit/Play In Background";


        /// <summary>
        ///     The static constructor to initialize the menu item state after Unity Editor loads.
        /// </summary>
        static PlayInBackground()
        {
            EditorApplication.delayCall += InitMenu;
        }


        /// <summary>
        ///     Toggles the “Play In Background” setting.
        /// </summary>
        /// <remarks>
        ///     This method is called when the menu item is clicked.
        ///     It toggles the state of the “Play In Background”
        ///     setting and updates the menu item checkbox.
        ///     The change is immediately applied to the Application.
        /// </remarks>
        [MenuItem(Item, priority = 300)]
        public static void TogglePlayInBackground()
        {
            Menu.SetChecked(Item, !Menu.GetChecked(Item));
            Application.runInBackground = Menu.GetChecked(Item);
        }


        /// <summary>
        ///     Initializes the menu item to reflect the current state of “Play In Background” setting.
        /// </summary>
        /// <remarks>
        ///     This method is called once the Unity Editor has loaded to ensure that the menu item correctly reflects
        ///     the current configuration of the “Play In Background” setting.
        /// </remarks>
        /// <returns>
        ///     This method doesn't return a value.
        /// </returns>
        private static void InitMenu()
        {
            Menu.SetChecked(Item, Application.runInBackground);
        }
    }
}


#endif
