# DevUI

A lightweight development overlay for Unity/RetroBlit games, providing real-time performance visualization and debug controls.

## Features

- **Performance monitoring**: Real-time timing charts showing update and render times
- **Debug overlay**: Togglable HUD with performance metrics
- **Event tagging**: Mark specific points in your timeline for analysis
- **Zero release impact**: Uses compile-time flags (`DEVUI_ENABLED`) to completely strip debug code from release builds

## Installation

Add this package to your Unity/RetroBlit project via the Package Manager using the Git URL, or place it in your `Packages` directory.

## Usage

Initialize DevUI in your game code:

```csharp
DevUIManager.Instance.Init("path/to/sprite/pack");
```

Measure performance in your game loop:

```csharp
// In Update
DevUIManager.Instance.MeasureUpdateStart();
// ... your update code ...
DevUIManager.Instance.MeasureUpdateEnd();

// In Render
DevUIManager.Instance.MeasureRenderStart();
// ... your render code ...
DevUIManager.Instance.MeasureRenderEnd();
```

Toggle the debug overlay by pressing `F2` or clicking the bottom-right corner icon.

Add custom tags to mark events:

```csharp
DevUIManager.Instance.AssignTag("LevelLoaded");
```

## Requirements

- Unity 6000.2 or later
- Define `DEVUI_ENABLED` in your scripting define symbols to enable DevUI

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Author

Václav Vančura
https://codeberg.org/vancura
