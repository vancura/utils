// ReSharper disable UnusedMember.Global
// ReSharper disable UnusedMember.Local


using System;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;


namespace Ambilab.Utils
{
    /// <summary>
    ///     A static class to log messages with semantic colors.
    /// </summary>
    /// <remarks>
    ///     This class provides various logging methods with different severity levels and purposes.
    ///     Color-coded logs are only available in the Unity Editor; in builds, all logs use the default color.
    /// </remarks>
    public static class VLog
    {
        /// <summary>
        ///     Logs a message with specified severity and color.
        /// </summary>
        /// <param name="line">The line to print.</param>
        /// <param name="logType">The type of log (e.g., Log, Warning, Error).</param>
        /// <param name="color">The color to use for the log in the Unity Editor.</param>
        /// <typeparam name="T">The type of the line to print.</typeparam>
        private static void LogMessage<T>([NotNull] T line, LogType logType, [CanBeNull] string color = null)
        {
#if UNITY_EDITOR
            var message = $"<color=#{color}><b>{line}</b></color>";
#else
            string message = line.ToString();
#endif

            switch (logType)
            {
                case LogType.Log:
                    Debug.Log(message);

                    break;

                case LogType.Warning:
                    Debug.LogWarning(message);

                    break;

                case LogType.Error:
                case LogType.Assert:
                case LogType.Exception:
                    Debug.LogError(message);

                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(logType), logType, null);
            }
        }


        // Public logging methods
        public static void Detail<T>([NotNull] T line)
        {
#if UNITY_EDITOR
            var c = BlueColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        public static void Error<T>([NotNull] T line)
        {
#if UNITY_EDITOR
            var c = RedColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Error, c);
        }


        public static void Warning<T>([NotNull] T line)
        {
#if UNITY_EDITOR
            var c = FawnColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Warning, c);
        }


        public static void GameFlow<T>([NotNull] T line)
        {
#if UNITY_EDITOR
            var c = PistachioColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        public static void System<T>([NotNull] T line)
        {
#if UNITY_EDITOR
            var c = TerracottaColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        public static void Editor<T>([NotNull] T line)
        {
#if UNITY_EDITOR
            var c = EmeraldColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        public static void EditorDetail<T>([NotNull] T line)
        {
#if UNITY_EDITOR
            var c = DimColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        /// <summary>
        ///     Log something as a fatal error.
        /// </summary>
        /// <param name="line">Line to print.</param>
        public static void Fatal<T>([NotNull] T line)
        {
            Debug.LogError($"Fatal error: {line}");

#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#endif

            Application.Quit();
        }


        // Obsolete color-specific logging methods
        [Obsolete("Please call only semantic methods like VLog.Detail()")]
        public static void Purple<T>([NotNull] T line)
        {
#if UNITY_EDITOR
            var c = PurpleColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        [Obsolete("Please call only semantic methods like VLog.Detail()")]
        public static void Green<T>([NotNull] T line)
        {
#if UNITY_EDITOR
            var c = GreenColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        [Obsolete("Please call only semantic methods like VLog.Detail()")]
        public static void Blue<T>([NotNull] T line)
        {
#if UNITY_EDITOR
            var c = BlueColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        [Obsolete("Please call only semantic methods like VLog.Detail()")]
        public static void Red<T>([NotNull] T line)
        {
#if UNITY_EDITOR
            var c = RedColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


#if UNITY_EDITOR

        // Color constants for different log types
        // Light colors are used in the light theme, dark colors in the dark theme
        private const string PurpleLightColor = "724972";
        private const string PurpleDarkColor = "bd94bd";

        private const string ThistleLightColor = "90319f";
        private const string ThistleDarkColor = "db7cea";

        private const string RaspberryLightColor = "c62451";
        private const string RaspberryDarkColor = "ff799e";

        private const string GreenLightColor = "3b643b";
        private const string GreenDarkColor = "94bd94";

        private const string PistachioLightColor = "40721f";
        private const string PistachioDarkColor = "8bbd6a";

        private const string EmeraldLightColor = "138247";
        private const string EmeraldDarkColor = "5ecd92";

        private const string BlueLightColor = "53607c";
        private const string BlueDarkColor = "94a1bd";

        private const string PeriwinkleLightColor = "514cba";
        private const string PeriwinkleDarkColor = "9e99ff";

        private const string SapphireLightColor = "355ea9";
        private const string SapphireDarkColor = "80a9f4";

        private const string RedLightColor = "7c5353";
        private const string RedDarkColor = "bd9494";

        private const string TerracottaLightColor = "a73c27";
        private const string TerracottaDarkColor = "f28772";

        private const string FawnLightColor = "7e5225";
        private const string FawnDarkColor = "c99d70";

        private const string DimLightColor = "535353";
        private const string DimDarkColor = "949494";


        // Color property getters
        [NotNull]
        private static string PurpleColor =>
            EditorGUIUtility.isProSkin ? PurpleDarkColor : PurpleLightColor;


        [NotNull]
        private static string ThistleColor =>
            EditorGUIUtility.isProSkin ? ThistleDarkColor : ThistleLightColor;


        [NotNull]
        private static string RaspberryColor =>
            EditorGUIUtility.isProSkin ? RaspberryDarkColor : RaspberryLightColor;


        [NotNull] private static string GreenColor => EditorGUIUtility.isProSkin ? GreenDarkColor : GreenLightColor;


        [NotNull]
        private static string PistachioColor =>
            EditorGUIUtility.isProSkin ? PistachioDarkColor : PistachioLightColor;


        [NotNull]
        private static string EmeraldColor =>
            EditorGUIUtility.isProSkin ? EmeraldDarkColor : EmeraldLightColor;


        [NotNull] private static string BlueColor => EditorGUIUtility.isProSkin ? BlueDarkColor : BlueLightColor;


        [NotNull]
        private static string PeriwinkleColor =>
            EditorGUIUtility.isProSkin ? PeriwinkleDarkColor : PeriwinkleLightColor;


        [NotNull]
        private static string SapphireColor =>
            EditorGUIUtility.isProSkin ? SapphireDarkColor : SapphireLightColor;


        [NotNull] private static string RedColor => EditorGUIUtility.isProSkin ? RedDarkColor : RedLightColor;


        [NotNull]
        private static string TerracottaColor =>
            EditorGUIUtility.isProSkin ? TerracottaDarkColor : TerracottaLightColor;


        [NotNull] private static string FawnColor => EditorGUIUtility.isProSkin ? FawnDarkColor : FawnLightColor;

        [NotNull] private static string DimColor => EditorGUIUtility.isProSkin ? DimDarkColor : DimLightColor;
#endif
    }
}
