// ReSharper disable UnusedMember.Global
// ReSharper disable UnusedMember.Local
// ReSharper disable MemberCanBePrivate.Global
// ReSharper disable MemberCanBeInternal


using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;


namespace Ambilab.Utils {


    /// <summary>
    ///     A static class to log messages with semantic colors.
    /// </summary>
    /// <remarks>
    ///     This class provides a flexible logging system where log categories can be registered at startup.
    ///     Color-coded logs are only available in the Unity Editor; in builds, all logs use the default color.
    /// </remarks>
    public static class VLog {


        static readonly Dictionary<string, LogCategory> categories = new();


        /// <summary>
        ///     Represents a log category with its associated colors for light/dark themes and log type.
        /// </summary>
        public readonly struct LogCategory {


            public readonly string ColorLight;
            public readonly string ColorDark;
            public readonly LogType LogType;


            /// <summary>
            ///     Constructor for LogCategory.
            /// </summary>
            /// <param name="colorLight">The light color of the log category.</param>
            /// <param name="colorDark">The dark color of the log category.</param>
            /// <param name="logType">The log type of the log category.</param>
            public LogCategory(string colorLight, string colorDark, LogType logType = LogType.Log) {
                ColorLight = colorLight;
                ColorDark = colorDark;
                LogType = logType;
            }


            /// <summary>
            ///     Gets the appropriate color for the current Unity Editor theme (light/dark).
            /// </summary>
            /// <returns>The hex color code for the current theme in Unity Editor, or empty string in builds.</returns>
            [NotNull]
            public string Color {
                get {
#if UNITY_EDITOR
                    return EditorGUIUtility.isProSkin ? ColorDark : ColorLight;
#else
                    return string.Empty;
#endif
                }
            }


        }


        /// <summary>
        ///     Registers a custom log category with specified colors.
        /// </summary>
        /// <param name="name">The name of the log category.</param>
        /// <param name="colorLight">The hex color for light theme (without #).</param>
        /// <param name="colorDark">The hex color for dark theme (without #).</param>
        /// <param name="logType">The Unity log type to use.</param>
        /// <exception cref="ArgumentException">Thrown if a category with the same name is already registered.</exception>
        public static void RegisterCategory([NotNull] string name, [NotNull] string colorLight, [NotNull] string colorDark, LogType logType = LogType.Log) {
            if (categories.ContainsKey(name))
                throw new ArgumentException($"Log category '{name}' is already registered.");

            categories[name] = new LogCategory(colorLight, colorDark, logType);
        }


        /// <summary>
        ///     Logs a message with a registered category.
        /// </summary>
        /// <param name="categoryName">The name of the registered category.</param>
        /// <param name="line">The message to log.</param>
        /// <typeparam name="T">The type of the message.</typeparam>
        /// <exception cref="ArgumentException">Thrown if the category is not registered.</exception>
        public static void Log<T>([NotNull] string categoryName, [NotNull] T line) {
            if (!categories.TryGetValue(categoryName, out var category))
                throw new ArgumentException($"Log category '{categoryName}' is not registered. Call VLog.RegisterCategory first.");

            LogMessage(line, category.LogType, category.Color);
        }


        /// <summary>
        ///     Clear the developer console.
        /// </summary>
        public static void ClearHistory() {
            Debug.ClearDeveloperConsole();
        }


        /// <summary>
        ///     Clears all registered log categories.
        ///     Useful when reinitializing the logging system (e.g., when entering play mode in editor).
        /// </summary>
        public static void ClearCategories() {
            categories.Clear();
        }


        /// <summary>
        ///     Logs an editor-specific message (hot reload, asset loading, etc.).
        /// </summary>
        /// <remarks>
        ///     This is a built-in method used by shared editor systems across multiple projects.
        ///     For project-specific logging, use registered categories instead.
        /// </remarks>
        /// <param name="line">The message to log.</param>
        /// <typeparam name="T">The type of the message.</typeparam>
        public static void Editor<T>([NotNull] T line) {
#if UNITY_EDITOR
            LogMessage(line, LogType.Log, Colors.EmeraldLight);
#endif
        }


        /// <summary>
        ///     Logs a low-priority editor detail message.
        /// </summary>
        /// <remarks>
        ///     This is a built-in method used by shared editor utilities across multiple projects.
        ///     For project-specific logging, use registered categories instead.
        /// </remarks>
        /// <param name="line">The message to log.</param>
        /// <typeparam name="T">The type of the message.</typeparam>
        public static void EditorDetail<T>([NotNull] T line) {
#if UNITY_EDITOR
            LogMessage(line, LogType.Log, Colors.DimLight);
#endif
        }


        /// <summary>
        ///     Logs a warning message.
        /// </summary>
        /// <remarks>
        ///     This is a built-in method available across all projects for warnings.
        ///     Shows as a Unity warning in the console.
        /// </remarks>
        /// <param name="line">The message to log.</param>
        /// <typeparam name="T">The type of the message.</typeparam>
        public static void Warning<T>([NotNull] T line) {
            LogMessage(line, LogType.Warning, Colors.FawnLight);
        }


        /// <summary>
        ///     Logs an error message.
        /// </summary>
        /// <remarks>
        ///     This is a built-in method available across all projects for errors.
        ///     Shows as a Unity error in the console.
        /// </remarks>
        /// <param name="line">The message to log.</param>
        /// <typeparam name="T">The type of the message.</typeparam>
        public static void Error<T>([NotNull] T line) {
            LogMessage(line, LogType.Error, Colors.RedLight);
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


        /// <summary>
        ///     Internal method to log a message with the specified severity and color formatting.
        /// </summary>
        /// <param name="line">The message to log.</param>
        /// <param name="logType">The Unity log type (Log, Warning, Error, etc.).</param>
        /// <param name="color">The hex color code for Unity Editor formatting (ignored in builds).</param>
        /// <typeparam name="T">The type of the message object to log.</typeparam>
        static void LogMessage<T>([NotNull] T line, LogType logType, [CanBeNull] string color = null) {
#if UNITY_EDITOR
            string message = string.IsNullOrEmpty(color) ? $"<b>{line}</b>" : $"<color=#{color}><b>{line}</b></color>";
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


#region Color Palette


        /// <summary>
        ///     Color palette for log categories. Use these constants when registering categories.
        /// </summary>
        public static class Colors {


            public const string PurpleLight = "724972";
            public const string PurpleDark = "bd94bd";

            public const string ThistleLight = "90319f";
            public const string ThistleDark = "db7cea";

            public const string RaspberryLight = "c62451";
            public const string RaspberryDark = "ff799e";

            public const string GreenLight = "3b643b";
            public const string GreenDark = "94bd94";

            public const string PistachioLight = "40721f";
            public const string PistachioDark = "8bbd6a";

            public const string EmeraldLight = "138247";
            public const string EmeraldDark = "5ecd92";

            public const string BlueLight = "53607c";
            public const string BlueDark = "94a1bd";

            public const string PeriwinkleLight = "514cba";
            public const string PeriwinkleDark = "9e99ff";

            public const string SapphireLight = "355ea9";
            public const string SapphireDark = "80a9f4";

            public const string RedLight = "7c5353";
            public const string RedDark = "bd9494";

            public const string TerracottaLight = "a73c27";
            public const string TerracottaDark = "f28772";

            public const string FawnLight = "7e5225";
            public const string FawnDark = "c99d70";

            public const string DimLight = "535353";
            public const string DimDark = "949494";


        }


#endregion


    }


}
