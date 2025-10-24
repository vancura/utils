# VLog - Dynamic Logging System

## Overview

VLog is a flexible, project-specific logging system that allows each game to define its own semantic log categories at startup. Instead of hardcoding log methods and colors in the VLog class, you register categories dynamically with your chosen colors.

## Key Benefits

- **Project-Specific**: Each game defines only the log categories it needs  
- **No Unused Code**: Only referenced colors and categories exist  
- **Type-Safe**: Extension methods provide IntelliSense and compile-time checking  
- **Centralized Config**: All log categories defined in one place (Core.Initialize)  
- **Color Palette**: Reusable color constants in `VLog.Colors`

## How It Works

### 1. Register Categories at Startup

In your game's initialization (e.g., `Core.Initialize()`), register the log categories you want to use:

```csharp
public bool Initialize() {
    VLog.Clear();
    
    // Register log categories for this project
    VLog.RegisterCategory("GameFlow", VLog.Colors.PistachioLight, VLog.Colors.PistachioDark);
    VLog.RegisterCategory("System", VLog.Colors.TerracottaLight, VLog.Colors.TerracottaDark);
    VLog.RegisterCategory("Detail", VLog.Colors.BlueLight, VLog.Colors.BlueDark);
    
    // Now you can use these categories
    VLog.Log("GameFlow", "Game initialized!");
    
    // ... rest of initialization
}
```

### 2. Create Project-Specific Extensions

For better ergonomics, create a static wrapper class (e.g., `VL.cs` or `VLogExtensions.cs`) in your project:

```csharp
namespace MyGame {

public static class VL {  // Or VLogExtensions, or any name you prefer
    
    // Project-specific registered categories
    public static void GameFlow<T>([NotNull] T line) {
        VLog.Log("GameFlow", line);
    }
    
    public static void System<T>([NotNull] T line) {
        VLog.Log("System", line);
    }
    
    public static void Detail<T>([NotNull] T line) {
        VLog.Log("Detail", line);
    }
    
    // Wrappers for built-in methods (optional, for consistency)
    public static void Editor<T>([NotNull] T line) {
        VLog.Editor(line);
    }
    
    public static void Warning<T>([NotNull] T line) {
        VLog.Warning(line);
    }
    
    public static void Error<T>([NotNull] T line) {
        VLog.Error(line);
    }
    
    public static void Fatal<T>([NotNull] T line) {
        VLog.Fatal(line);
    }
}

}
```

### 3. Use Your Log Methods

Now you can use your custom log methods throughout your project:

```csharp
VL.GameFlow("——— Entering main menu ———");
VL.System("Player saved successfully");
VL.Detail($"Player position: {position}");
VL.Editor("Hot reload detected");
VL.Fatal("Critical error occurred!");
```

**Note:** You can name your wrapper class anything you like (`VL`, `VLogExtensions`, `Log`, etc.). The built-in methods (`VLog.Editor()`, `VLog.Warning()`, etc.) can also be called directly without wrappers.

## Available Colors

The `VLog.Colors` class provides a curated palette of light/dark theme colors:

| Color Name | Light Theme | Dark Theme | Typical Use |
|------------|-------------|------------|-------------|
| **Purple** | `PurpleLight` | `PurpleDark` | Special events |
| **Thistle** | `ThistleLight` | `ThistleDark` | UI events |
| **Raspberry** | `RaspberryLight` | `RaspberryDark` | Alerts |
| **Green** | `GreenLight` | `GreenDark` | Success |
| **Pistachio** | `PistachioLight` | `PistachioDark` | Game flow |
| **Emerald** | `EmeraldLight` | `EmeraldDark` | Editor operations |
| **Blue** | `BlueLight` | `BlueDark` | Details/Debug |
| **Periwinkle** | `PeriwinkleLight` | `PeriwinkleDark` | Info |
| **Sapphire** | `SapphireLight` | `SapphireDark` | Data/State |
| **Red** | `RedLight` | `RedDark` | Errors |
| **Terracotta** | `TerracottaLight` | `TerracottaDark` | System messages |
| **Fawn** | `FawnLight` | `FawnDark` | Warnings |
| **Dim** | `DimLight` | `DimDark` | Low-priority |

## Built-in vs. Registered Methods

VLog has two types of logging methods:

### Built-in Methods (No Registration Required)

These are available immediately and used by shared systems across projects:

- **`VLog.Clear()`** - Clears the console
- **`VLog.Editor()`** - Editor operations (hot reload, asset loading)
- **`VLog.EditorDetail()`** - Low-priority editor logs (for shared utilities)
- **`VLog.Warning()`** - Warning messages (Unity warning level)
- **`VLog.Error()`** - Error messages (Unity error level)
- **`VLog.Fatal()`** - Fatal errors that quit the app

### Registered Methods (Project-Specific)

These require registration at startup and are defined per-project:

- Any custom categories you define (e.g., "GameFlow", "System", "Detail", etc.)
- Called via `VLog.Log("CategoryName", message)` or through your `VLogExtensions` wrapper

## Core API Reference

### `VLog.RegisterCategory()`

Registers a new log category.

```csharp
VLog.RegisterCategory(
    string name,           // Category name (used in VLog.Log calls)
    string colorLight,     // Hex color for light theme (without #)
    string colorDark,      // Hex color for dark theme (without #)
    LogType logType = LogType.Log  // Optional: Log, Warning, or Error
);
```

**Example:**

```csharp
// Standard log
VLog.RegisterCategory("GameFlow", VLog.Colors.PistachioLight, VLog.Colors.PistachioDark);

// Warning log
VLog.RegisterCategory("Deprecated", VLog.Colors.FawnLight, VLog.Colors.FawnDark, LogType.Warning);

// Error log
VLog.RegisterCategory("Critical", VLog.Colors.RedLight, VLog.Colors.RedDark, LogType.Error);
```

### `VLog.Log()`

Logs a message with a registered category.

```csharp
VLog.Log<T>(string categoryName, T line);
```

**Example:**

```csharp
VLog.Log("GameFlow", "Scene loaded");
VLog.Log("System", $"Found {count} items");
```

### `VLog.Editor()`

Logs an editor-specific message (hot reload, asset loading, etc.).

**Note:** `Editor()` is a built-in method for shared editor systems and doesn't require category registration. It uses an emerald color and is only active in the editor.

```csharp
VLog.Editor("Hot reload detected");
VLog.Editor("Asset watcher initialized");
```

### `VLog.EditorDetail()`

Logs a low-priority editor detail message (only in Unity Editor).

**Note:** `EditorDetail()` is a built-in method for shared editor utilities and doesn't require category registration. It uses a dim color and is only active in the editor.

```csharp
VLog.EditorDetail("Processing sprite pack...");
```

### `VLog.Warning()`

Logs a warning message.

**Note:** `Warning()` is a built-in method available across all projects. Shows as a Unity warning in the console.

```csharp
VLog.Warning("Asset not found, using default");
```

### `VLog.Error()`

Logs an error message.

**Note:** `Error()` is a built-in method available across all projects. Shows as a Unity error in the console.

```csharp
VLog.Error("Failed to load configuration");
```

### `VLog.Fatal()`

Logs a fatal error and quits the application (stops playmode in editor).

**Note:** `Fatal()` is a special built-in method that doesn't require category registration. It always logs as an error and terminates the application.

```csharp
VLog.Fatal("Cannot load critical resource!");

// Or via your project wrapper for consistency:
VL.Fatal("Cannot load critical resource!");
```

### `VLog.Clear()`

Clears the Unity console.

```csharp
VLog.Clear();
```

## Migration Guide

If you're migrating from the old VLog system:

### Before (Old System)

```csharp
VLog.GameFlow("Scene loaded");  // Hardcoded in VLog
VLog.System("Initialized");     // Colors fixed
VLog.Detail("Debug info");      // Can't customize
```

### After (New System)

```csharp
// In Core.Initialize():
VLog.RegisterCategory("GameFlow", VLog.Colors.PistachioLight, VLog.Colors.PistachioDark);
VLog.RegisterCategory("System", VLog.Colors.TerracottaLight, VLog.Colors.TerracottaDark);
VLog.RegisterCategory("Detail", VLog.Colors.BlueLight, VLog.Colors.BlueDark);

// Create VL.cs (or VLogExtensions.cs) with wrapper methods
public static class VL {
    // Project-specific registered categories
    public static void GameFlow<T>(T line) => VLog.Log("GameFlow", line);
    public static void System<T>(T line) => VLog.Log("System", line);
    public static void Detail<T>(T line) => VLog.Log("Detail", line);
    
    // Optional wrappers for built-in methods (for consistency)
    public static void Editor<T>(T line) => VLog.Editor(line);
    public static void Warning<T>(T line) => VLog.Warning(line);
    public static void Error<T>(T line) => VLog.Error(line);
    public static void Fatal<T>(T line) => VLog.Fatal(line);
}

// Use throughout your project:
VL.GameFlow("Scene loaded");
VL.System("Initialized");
VL.Detail("Debug info");
```

## Best Practices

1. **Register Early**: Always register categories in `Core.Initialize()` before using them
2. **Consistent Naming**: Use semantic names that describe the purpose (not the color)
3. **Project-Specific Wrapper**: Each project should have its own wrapper class (e.g., `VL.cs`, `VLogExtensions.cs`)
4. **Short Names**: Consider short wrapper names like `VL` for frequently-used logging calls
5. **Document Categories**: Add XML comments to your wrapper methods explaining when to use each
6. **Avoid Overlap**: Keep category purposes distinct (e.g., don't have both "Info" and "Detail")

## Example Projects

### Minimal Setup

```csharp
// Core.cs
public bool Initialize() {
    VLog.RegisterCategory("Info", VLog.Colors.BlueLight, VLog.Colors.BlueDark);
    VLog.Log("Info", "Game ready!");
    return true;
}
```

### Full Setup (Dobromil Vajgl Example)

See `project-dobromil-vajgl/Assets/Scripts/Core.cs` and `VL.cs` for a complete implementation with multiple categories.

## Technical Details

- **Color Support**: Colors only appear in Unity Editor; builds use default console colors
- **Theme Detection**: Automatically switches between light/dark colors based on `EditorGUIUtility.isProSkin`
- **Performance**: Category lookup is O(1) via dictionary
- **Thread Safety**: Not thread-safe; use from main thread only (standard Unity limitation)
