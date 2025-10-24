// ReSharper disable UnusedMember.Global
// ReSharper disable UnusedMember.Local


using System;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;


namespace Ambilab.Utils {


    /// <summary>
    ///     A static class to log messages with semantic colors.
    /// </summary>
    /// <remarks>
    ///     This class provides various logging methods with different severity levels and purposes.
    ///     Color-coded logs are only available in the Unity Editor; in builds, all logs use the default color.
    /// </remarks>
    public static class VLog {


        /// <summary>
        ///     Clear the developer console.
        /// </summary>
        public static void Clear() {
            Debug.ClearDeveloperConsole();
        }


        public static void Detail<T>([NotNull] T line) {
#if UNITY_EDITOR
            string c = BlueColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        public static void Error<T>([NotNull] T line) {
#if UNITY_EDITOR
            string c = RedColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Error, c);
        }


        public static void Warning<T>([NotNull] T line) {
#if UNITY_EDITOR
            string c = FawnColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Warning, c);
        }


        public static void GameFlow<T>([NotNull] T line) {
#if UNITY_EDITOR
            string c = PistachioColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        public static void System<T>([NotNull] T line) {
#if UNITY_EDITOR
            string c = TerracottaColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        public static void Editor<T>([NotNull] T line) {
#if UNITY_EDITOR
            string c = EmeraldColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        public static void EditorDetail<T>([NotNull] T line) {
#if UNITY_EDITOR
            string c = DimColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        /// <summary>
        ///     Log something as a fatal error.
        /// </summary>
        /// <param name="line">Line to print.</param>
        public static void Fatal<T>([NotNull] T line) {
            Debug.LogError($"Fatal error: {line}");

#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#endif

            Application.Quit();
        }


        [Obsolete("Please call only semantic methods like VLog.Detail()")]
        public static void Purple<T>([NotNull] T line) {
#if UNITY_EDITOR
            string c = PurpleColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        [Obsolete("Please call only semantic methods like VLog.Detail()")]
        public static void Green<T>([NotNull] T line) {
#if UNITY_EDITOR
            string c = GreenColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        [Obsolete("Please call only semantic methods like VLog.Detail()")]
        public static void Blue<T>([NotNull] T line) {
#if UNITY_EDITOR
            string c = BlueColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        [Obsolete("Please call only semantic methods like VLog.Detail()")]
        public static void Red<T>([NotNull] T line) {
#if UNITY_EDITOR
            string c = RedColor;
#else
            string c = default;
#endif

            LogMessage(line, LogType.Log, c);
        }


        /// <summary>
        ///     Logs a message with specified severity and color.
        /// </summary>
        /// <param name="line">The line to print.</param>
        /// <param name="logType">The type of log (e.g., Log, Warning, Error).</param>
        /// <param name="color">The color to use for the log in the Unity Editor.</param>
        /// <typeparam name="T">The type of the line to print.</typeparam>
        static void LogMessage<T>([NotNull] T line, LogType logType, [CanBeNull] string color = null) {
#if UNITY_EDITOR
            string message = $"<color=#{color}><b>{line}</b></color>";
#else
            string message = line.ToString();
#endif

            switch (logType) {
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


#if UNITY_EDITOR

        const string PurpleLightColor = "724972";
        const string PurpleDarkColor = "bd94bd";

        const string ThistleLightColor = "90319f";
        const string ThistleDarkColor = "db7cea";

        const string RaspberryLightColor = "c62451";
        const string RaspberryDarkColor = "ff799e";

        const string GreenLightColor = "3b643b";
        const string GreenDarkColor = "94bd94";

        const string PistachioLightColor = "40721f";
        const string PistachioDarkColor = "8bbd6a";

        const string EmeraldLightColor = "138247";
        const string EmeraldDarkColor = "5ecd92";

        const string BlueLightColor = "53607c";
        const string BlueDarkColor = "94a1bd";

        const string PeriwinkleLightColor = "514cba";
        const string PeriwinkleDarkColor = "9e99ff";

        const string SapphireLightColor = "355ea9";
        const string SapphireDarkColor = "80a9f4";

        const string RedLightColor = "7c5353";
        const string RedDarkColor = "bd9494";

        const string TerracottaLightColor = "a73c27";
        const string TerracottaDarkColor = "f28772";

        const string FawnLightColor = "7e5225";
        const string FawnDarkColor = "c99d70";

        const string DimLightColor = "535353";
        const string DimDarkColor = "949494";


        [NotNull]
        static string PurpleColor =>
            EditorGUIUtility.isProSkin ? PurpleDarkColor : PurpleLightColor;


        [NotNull]
        static string ThistleColor =>
            EditorGUIUtility.isProSkin ? ThistleDarkColor : ThistleLightColor;


        [NotNull]
        static string RaspberryColor =>
            EditorGUIUtility.isProSkin ? RaspberryDarkColor : RaspberryLightColor;


        [NotNull]
        static string GreenColor => EditorGUIUtility.isProSkin ? GreenDarkColor : GreenLightColor;


        [NotNull]
        static string PistachioColor =>
            EditorGUIUtility.isProSkin ? PistachioDarkColor : PistachioLightColor;


        [NotNull]
        static string EmeraldColor =>
            EditorGUIUtility.isProSkin ? EmeraldDarkColor : EmeraldLightColor;


        [NotNull]
        static string BlueColor => EditorGUIUtility.isProSkin ? BlueDarkColor : BlueLightColor;


        [NotNull]
        static string PeriwinkleColor =>
            EditorGUIUtility.isProSkin ? PeriwinkleDarkColor : PeriwinkleLightColor;


        [NotNull]
        static string SapphireColor =>
            EditorGUIUtility.isProSkin ? SapphireDarkColor : SapphireLightColor;


        [NotNull]
        static string RedColor => EditorGUIUtility.isProSkin ? RedDarkColor : RedLightColor;


        [NotNull]
        static string TerracottaColor =>
            EditorGUIUtility.isProSkin ? TerracottaDarkColor : TerracottaLightColor;


        [NotNull]
        static string FawnColor => EditorGUIUtility.isProSkin ? FawnDarkColor : FawnLightColor;


        [NotNull]
        static string DimColor => EditorGUIUtility.isProSkin ? DimDarkColor : DimLightColor;


#endif


    }


}
