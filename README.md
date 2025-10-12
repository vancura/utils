# Utils

A collection of utility classes and tools for Unity/RetroBlit game development, providing essential functionality for animation, logging, timing, and editor workflows.

## Features

- **AnimatedSprite**: Frame-based sprite animation system with multiple play modes (Once, Loop, PingPong)
- **VLog**: Semantic logging system with color-coded messages for different log types
- **Timing**: Game timing constants based on 60 FPS for consistent frame-based calculations
- **RandomAudioAsset**: Random audio clip selection and management
- **Editor Tools**: Unity Editor utilities for sprite processing and workflow automation

## Installation

Add this package to your Unity/RetroBlit project via the Package Manager using the Git URL, or place it in your `Packages` directory.

## Usage

### AnimatedSprite

Create and manage sprite animations:

```csharp
// Create animated sprite with frames
var frames = new List<AnimatedSpriteFrame>
{
    new AnimatedSpriteFrame(spriteId1, Timing.Ticks2),
    new AnimatedSpriteFrame(spriteId2, Timing.Ticks4),
    new AnimatedSpriteFrame(spriteId3, Timing.Ticks6)
};

var animatedSprite = new AnimatedSprite(frames, AnimatedSpritePlayMode.Loop);

// Update and render
animatedSprite.Update();
animatedSprite.Render(position);
```

### VLog

Use semantic logging with color-coded messages:

```csharp
VLog.Detail("Detailed debug information");
VLog.GameFlow("Player entered level");
VLog.System("System initialization complete");
VLog.Warning("Potential issue detected");
VLog.Error("Error occurred");
VLog.Fatal("Critical failure - shutting down");
```

### Timing

Use predefined timing constants for consistent frame-based timing:

```csharp
// Frame-based timing constants
const ulong frameDuration = Timing.Ticks2;  // ~2 frames
const ulong animationDelay = Timing.Tick1Second;  // 1 second
```

### RandomAudioAsset

Manage collections of audio clips:

```csharp
var audioAsset = new RandomAudioAsset();
audioAsset.Load("path/to/audio1.wav");
audioAsset.Load("path/to/audio2.wav");
audioAsset.RandomPlay(0.8f);  // Play random clip at 80% volume
```

### Editor Tools

**Play In Background Toggle**: Menu item under `Edit/Play In Background` to toggle Unity's "Play In Background" setting.

**Sprite Tools**: Process Aseprite files and refresh sprites:

- Place `.aseprite` files in the `Sprites` directory
- Use `Tools/Refresh Sprites` (Ctrl+Alt+L / Cmd+Alt+L) to process files
- Supports both animated sprites (`-anim.aseprite`) and sliced sprites
- Automatically converts to Unity-compatible formats

## Requirements

- Unity 6000.2 or later
- RetroBlit framework (for runtime components)
- Aseprite (optional, for sprite processing tools)

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Author

Václav Vančura  
https://codeberg.org/vancura
