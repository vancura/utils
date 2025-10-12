namespace Ambilab.Utils {


    /// <summary>
    ///     Provides game constants related to timing and frame-based calculations.
    /// </summary>
    /// <remarks>
    ///     This static class defines various time-related constants used throughout the game.
    ///     All values are based on a fixed frame rate of 60 FPS.
    ///     GD-48: Fix naming and calculation consistency for tick constants
    /// </remarks>
    public static class Timing {


        /// <summary>
        ///     Frames per second used in the game.
        ///     This value is used as the basis for all other timing calculations.
        /// </summary>
        public const int FPS = 60;


        // ReSharper disable UnusedMember.Global
        // ReSharper disable MemberCanBePrivate.Global


        /// <summary>
        ///     Ticks equivalent to 0.0334 seconds (approximately 2 frames).
        /// </summary>
        /// <remarks>
        ///     Note: Due to rounding, this may not be exactly two frames.
        /// </remarks>
        internal const ulong Ticks2 = (ulong)(FPS * 0.0334f);

        /// <summary>
        ///     Ticks equivalent to 0.0667 seconds (approximately 4 frames).
        /// </summary>
        /// <remarks>
        ///     Note: Due to rounding, this may not be exactly four frames.
        /// </remarks>
        internal const ulong Ticks4 = (ulong)(FPS * 0.0667f);

        /// <summary>
        ///     Ticks equivalent to 0.1 seconds.
        /// </summary>
        internal const ulong Ticks6 = (ulong)(FPS * 0.1f);

        /// <summary>
        ///     Ticks equivalent to 0.1333 seconds.
        /// </summary>
        internal const ulong Ticks8 = (ulong)(FPS * 0.1333f);

        /// <summary>
        ///     Ticks equivalent to 0.1667 seconds.
        /// </summary>
        internal const ulong Ticks10 = (ulong)(FPS * 0.1667f);

        /// <summary>
        ///     Ticks equivalent to twice of <see cref="Ticks6" />.
        /// </summary>
        internal const ulong Ticks12 = Ticks6 * 2;

        /// <summary>
        ///     Ticks equivalent to 0.2333 seconds.
        /// </summary>
        internal const ulong Ticks14 = (ulong)(FPS * 0.2333f);

        /// <summary>
        ///     Ticks equivalent to twice of <see cref="Ticks8" />.
        /// </summary>
        internal const ulong Ticks16 = Ticks8 * 2;

        /// <summary>
        ///     Ticks equivalent to three times of <see cref="Ticks6" />.
        /// </summary>
        internal const ulong Ticks18 = Ticks6 * 3;

        /// <summary>
        ///     Ticks equivalent to twice of <see cref="Ticks10" />.
        /// </summary>
        internal const ulong Ticks20 = Ticks10 * 2;

        /// <summary>
        ///     Ticks equivalent to 0.3666 seconds.
        /// </summary>
        internal const ulong Ticks22 = (ulong)(FPS * 0.3666f);

        /// <summary>
        ///     Ticks equivalent to four times of <see cref="Ticks6" />.
        /// </summary>
        internal const ulong Ticks24 = Ticks6 * 4;

        /// <summary>
        ///     Ticks equivalent to 0.4333 seconds.
        /// </summary>
        internal const ulong Ticks26 = (ulong)(FPS * 0.4333f);

        /// <summary>
        ///     Ticks equivalent to twice of <see cref="Ticks14" />.
        /// </summary>
        internal const ulong Ticks28 = Ticks14 * 2;

        /// <summary>
        ///     Ticks equivalent to three times of <see cref="Ticks10" />.
        /// </summary>
        internal const ulong Ticks30 = Ticks10 * 3;

        /// <summary>
        ///     Ticks equivalent to 1 second.
        /// </summary>
        internal const ulong Tick1Second = (ulong)(FPS * 1.0f);

        /// <summary>
        ///     Ticks equivalent to 2 seconds.
        /// </summary>
        internal const ulong Tick2Second = (ulong)(FPS * 2.0f);


        // ReSharper restore MemberCanBePrivate.Global
        // ReSharper restore UnusedMember.Global
    }


}
