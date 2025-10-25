// ReSharper disable UnusedMember.Global
// ReSharper disable UnusedType.Global


namespace Ambilab.Utils {


    /// <summary>
    ///     Extension methods for VLog system providing strongly-typed access to custom logging categories.
    /// </summary>
    /// <remarks>
    ///     This class serves as a template for game-specific logging extensions.
    ///     Each game should implement its own extension methods based on its specific logging categories
    ///     defined during initialization.
    /// </remarks>
    public static class VLogExtensions {


        // Example implementation - games should define their own extensions
        // based on categories registered in their Core.Initialize() method.
        //
        // Example:
        // public static void GameFlow<T>([NotNull] T line) => VLog.Log("GameFlow", line);
        // public static void System<T>([NotNull] T line) => VLog.Log("System", line);


    }


}

