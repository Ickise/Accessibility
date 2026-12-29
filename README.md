# Unity Accessibility Options

Accessibility options for a Unity game, grouped in one settings menu.

Solo project made in March and April 2026.

## What I programmed

- **Subtitles:** [font, size, text colour and background](Assets/00_Scripts/Dialogue/DialogueManager.cs), with automatic or manual reading.
- **Controls:** players can [rebind their keys](Assets/00_Scripts/Input/InputManager.cs). A key that is already in use is refused.
- **Visibility:** an [outline shader](Assets/Shaders/Shader_Outline.shadergraph) made with Shader Graph, with adjustable size and colour.
- **Audio:** separate [volumes](Assets/00_Scripts/Audio/AudioManager.cs) for master, music, effects and voices, saved between sessions.
- **Settings menu:** four [tabs](Assets/00_Scripts/UI/SettingsController.cs) that apply every change straight away.

## Open the project

Unity 6000.2.6f2, scene `Assets/Scenes/SampleScene`.

Third-party asset: Flexible Color Picker.
