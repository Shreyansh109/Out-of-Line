# Out-of-Line

![Unity](https://img.shields.io/badge/Unity-6000.3.13f1-000000?logo=unity&logoColor=white)
![Language](https://img.shields.io/badge/Language-C%23-239120)
![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20macOS%20%7C%20Linux-4D4D4D)

**Out-of-Line** is a 2D action-platformer prototype built in Unity. Traverse a side-scrolling level with running, jumping, sword combat, jetpack thrust, moving platforms, disappearing tiles, enemies, and networked player support.

## Table of Contents

- [Features](#features)
- [Controls](#controls)
- [Scenes](#scenes)
- [Requirements](#requirements)
- [Getting Started](#getting-started)
- [Running the Existing Build](#running-the-existing-build)
- [Multiplayer](#multiplayer)
- [Project Structure](#project-structure)
- [Development Notes](#development-notes)
- [Tech Stack](#tech-stack)
- [Roadmap](#roadmap)
- [Contributing](#contributing)
- [License](#license)

## Features

- Side-scrolling 2D movement with running and direction animations
- Jumping and jetpack-assisted aerial movement with rechargeable fuel
- Sword attacks with range detection and combat sound effects
- Enemy pursuit, climbing, and collision behavior
- Bird spawning and environmental hazards
- Moving platforms with configurable horizontal or vertical travel
- Timed disappearing platforms with synchronized sprite and collider states
- Network-owner-controlled player input and Cinemachine camera tracking
- Server-writable health state and a network-synchronized UI bar
- Main menu, pause menu, restart, and scene navigation
- Keyboard, mouse, and gamepad bindings through Unity Input System
- 2D Universal Render Pipeline rendering and Unity Netcode for GameObjects

## Controls

The complete bindings are stored in [Assets/InputSystem_Actions.inputactions](Assets/InputSystem_Actions.inputactions).

| Action | Keyboard and mouse |
| --- | --- |
| Move | `A` / `D` or `Left` / `Right Arrow` |
| Jump | `Space` |
| Jetpack | Hold `J` |
| Attack | `K` |
| Pause menu | `Escape` |

The input asset also includes gamepad bindings and bindings for additional supported devices.

## Scenes

| Scene | Purpose |
| --- | --- |
| [Assets/Scenes/MainMenu.unity](Assets/Scenes/MainMenu.unity) | Main menu and multiplayer options |
| [Assets/Scenes/Level1.unity](Assets/Scenes/Level1.unity) | Primary playable platforming level |

The build settings load the main menu at scene index `0` and Level 1 at scene index `1`.

## Requirements

- [Unity Hub](https://unity.com/download)
- Unity **6000.3.13f1** (revision `8c4f11e4fb20`)
- Git
- A Windows, macOS, or Linux system capable of running the Unity Editor

## Getting Started

1. Install Unity Hub and Unity **6000.3.13f1**.
2. Clone the repository:

   ```bash
   git clone https://github.com/Shreyansh109/Out-of-Line.git
   cd Out-of-Line
   ```

3. Open the repository folder in Unity Hub.
4. Open [Assets/Scenes/MainMenu.unity](Assets/Scenes/MainMenu.unity).
5. Press **Play** in the Unity Editor.

To test the level without the menu, open [Assets/Scenes/Level1.unity](Assets/Scenes/Level1.unity) and press **Play**.

## Running the Existing Build

A prebuilt Windows standalone is included in [BuildStore/](BuildStore/).

```text
BuildStore/Out-of-Line.exe
```

The build store contains generated output. Rebuild it with Unity after source or scene changes.

## Multiplayer

The project uses Unity Netcode for GameObjects.

- Use the main menu to start a host or client.
- Input and Cinemachine camera control belong only to the local player owner.
- Health is maintained by a server-writable `NetworkVariable`.
- Movement, jetpack, and sword effects use network variables or RPCs where appropriate.

For local testing, run one host and one or more client instances. Test multiplayer behavior with the Unity Editor or with separate standalone builds.

## Project Structure

- [Assets/Scripts/](Assets/Scripts/) - player, enemy, platform, menu, and UI scripts
- [Assets/Scenes/](Assets/Scenes/) - main menu and gameplay scenes
- [Assets/Prefabs/](Assets/Prefabs/) - player, enemy, bird, platform, and UI prefabs
- [Assets/Animations/](Assets/Animations/) - animations and controller assets
- [Assets/Audios/](Assets/Audios/) - music and sound effects
- [Assets/Enemy/](Assets/Enemy/) - enemy sprites and scripts
- [Assets/MetroidvaniaController/](Assets/MetroidvaniaController/) - imported controller assets
- [Assets/InputSystem_Actions.inputactions](Assets/InputSystem_Actions.inputactions) - keyboard and device bindings
- [Packages/manifest.json](Packages/manifest.json) - Unity package dependencies
- [ProjectSettings/](ProjectSettings/) - editor, input, graphics, and build configuration
- [BuildStore/](BuildStore/) - existing generated Windows build output

## Development Notes

- Jetpack fuel is consumed while the jetpack is active and refills when released.
- Moving platforms use a configurable axis and return to their starting direction at a five-unit travel limit.
- Disappearing platforms toggle their renderer and `BoxCollider2D` using a timed alpha cycle.
- Player input and scene-owned UI are guarded or connected through `NetworkBehaviour` ownership checks.
- Generated folders such as `Library/`, `Temp/`, `Build/`, and `UserSettings/` are excluded through `.gitignore`.
- Keep [Assets/Scenes/Level1.unity](Assets/Scenes/Level1.unity) in build settings if the existing scene indexes are retained.

## Tech Stack

- Unity 6000.3.13f1
- C#
- Unity 2D physics
- Unity Input System
- Unity Netcode for GameObjects
- Universal Render Pipeline
- Cinemachine
- TextMesh Pro
- Unity Multiplayer Tools and Services

## Roadmap

- Expand enemy types and combat behavior
- Improve level layout and traversal routes
- Add complete health, damage, respawning, and checkpoint flows
- Improve multiplayer synchronization and player spawning
- Add progression, collectibles, and more complete UI
- Add saved settings and more complete audio mixing

## Contributing

1. Create a focused branch for the change.
2. Open the project with Unity 6000.3.13f1.
3. Test relevant gameplay and multiplayer behavior in the Editor.
4. Keep generated Unity folders, build products, and local settings out of commits.
5. Open a pull request describing the behavior changed and tests performed.

## License

No license file is currently included. Third-party assets and source code in this repository may not be assumed to be available for reuse outside this project.
