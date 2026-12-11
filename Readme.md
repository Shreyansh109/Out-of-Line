# Out-of-Line

Out-of-Line is a 2D action-platformer prototype built in Unity. It explores responsive platforming, jetpack-powered traversal, melee combat, moving and disappearing platforms, environmental hazards, enemy encounters, and networked multiplayer.

## Features

- Horizontal player movement with directional animations
- Ground jumping and in-air jetpack thrust
- Rechargeable jetpack fuel with an on-screen progress bar
- Sword attack animations and enemy-range detection
- Moving and disappearing platform gameplay
- Bird spawner and projectile/environment effects
- Main menu, pause menu, restart, and main-menu navigation
- Unity Netcode for GameObjects host and client actions
- Unity Input System support for keyboard and gamepad controls
- Cinemachine camera support and a 2D Universal Render Pipeline setup
- Movement, landing, jet, and sword audio feedback

## Scenes

| Scene | Purpose |
| --- | --- |
| `Assets/Scenes/MainMenu.unity` | Start menu and host/client options |
| `Assets/Scenes/Level1.unity` | Main playable platforming level |

The build uses the main menu as scene index `0` and Level 1 as scene index `1`.

## Controls

The active bindings are defined in `Assets/InputSystem_Actions.inputactions`.

| Action | Keyboard |
| --- | --- |
| Move | `A/D` or `Left/Right Arrow` |
| Jump | `Space` |
| Jetpack | Hold `J` |
| Attack | `K` |
| Pause menu | `Escape` |

The Input Actions asset also contains gamepad, joystick, and XR bindings for supported actions.

## Requirements

- [Unity Hub](https://unity.com/download)
- Unity **6000.3.13f1** (revision `8c4f11e4fb20`)
- Windows, macOS, or Linux support for Unity editing

## Getting Started

1. Install Unity Hub and Unity 6000.3.13f1.
2. Clone the repository:

   ```bash
   git clone https://github.com/Shreyansh109/Out-of-Line.git
   cd Out-of-Line
   ```

3. Open the repository folder in Unity Hub.
4. Use the Unity Editor to open the project.
5. Open `Assets/Scenes/MainMenu.unity`.
6. Press **Play**.

To test Level 1 directly, open `Assets/Scenes/Level1.unity` and press **Play**.

## Multiplayer

The project includes Unity Netcode for GameObjects and exposes host and client buttons from `MainMenuScript`. Multiplayer behavior is implemented in the network player scripts, where input and player actions are restricted to the owning client.

## Project Structure

- `Assets/Scripts/` - movement, combat, menu, platform, spawning, and UI scripts
- `Assets/Scenes/` - main menu and gameplay scenes
- `Assets/Prefabs/` - player, bird, platform, and UI prefabs
- `Assets/MetroidvaniaController/` - controller assets and supporting resources
- `Assets/Animations/` - animation clips and controller assets
- `Assets/Audios/` - music and sound effects
- `Assets/InputSystem_Actions.inputactions` - keyboard and gamepad bindings
- `Packages/manifest.json` - Unity package dependencies
- `ProjectSettings/` - editor and build configuration
- `BuildStore/` - existing standalone build output

## Development Notes

- Jetpack fuel is consumed while active and refills while it is released.
- Moving platforms use a configurable horizontal or vertical movement range.
- Disappearing tiles alternate visibility and collider state on a timed cycle.
- Player movement and combat checks use the local owner in networked play.
- The repository includes generated Unity folders such as `Library/`, `Temp/`, and `BuildStore/`; these are not authored source folders.

## Tech Stack

- Unity 6000.3.13f1
- C# and Unity 2D physics
- Unity Input System
- Unity Netcode for GameObjects
- Universal Render Pipeline
- Cinemachine
- TextMesh Pro

## Current Status

Out-of-Line is a playable gameplay prototype. Core movement, jetpack, combat, platform, menu, audio, and multiplayer foundations are implemented, with further polishing and content expansion still possible.

## Roadmap

- Expand enemy types and combat behavior
- Improve level layout and traversal routes
- Add health, respawning, and checkpoints
- Expand UI and combat feedback
- Add progression and collectible systems
- Improve multiplayer synchronization and player spawning
- Add saved settings and more complete audio mixing

## License

No license file is currently included. Do not assume that third-party assets or source code in this repository may be reused outside this project.
