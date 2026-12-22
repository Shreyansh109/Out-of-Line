# Out-of-Line

![Unity](https://img.shields.io/badge/Unity-6000.3.13f1-000000?logo=unity&logoColor=white)
![Language](https://img.shields.io/badge/Language-C%23-239120)
![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20macOS%20%7C%20Linux-4D4D4D)

**Out-of-Line** is a 2D action-platformer prototype built with Unity. It combines side-scrolling movement, jetpack traversal, sword combat, animated enemies, moving and disappearing platforms, and networked multiplayer.

## Table of Contents

- [Features](#features)
- [Gameplay](#gameplay)
- [Controls](#controls)
- [Requirements](#requirements)
- [Getting Started](#getting-started)
- [Running the Existing Build](#running-the-existing-build)
- [Multiplayer](#multiplayer)
- [Scenes](#scenes)
- [Project Structure](#project-structure)
- [Development Notes](#development-notes)
- [Tech Stack](#tech-stack)
- [Roadmap](#roadmap)
- [Contributing](#contributing)
- [License](#license)

## Features

- Responsive 2D movement with running and direction animations
- Ground jumping and jetpack-assisted aerial traversal
- Rechargeable jetpack fuel with an in-game progress bar
- Sword attacks with range detection and combat sound effects
- Enemies that chase and navigate toward nearby players
- Moving platforms with configurable horizontal or vertical movement
- Timed disappearing platforms that switch visibility and collision
- A bird-spawner system and environmental hazards
- Health UI backed by a network-synchronized health value
- Main menu, in-game pause menu, restart, and scene navigation
- Unity Netcode for GameObjects host/client support
- Keyboard, gamepad, joystick, and XR input bindings
- Cinemachine camera tracking and a 2D Universal Render Pipeline setup
- Jump, landing, running, jetpack, and sword audio feedback

## Gameplay

- Explore the platforming level and cross gaps using jumps and jetpack thrust.
- Manage jetpack fuel: it is consumed while active and replenishes when released.
- Use moving platforms to reach higher or distant areas.
- Watch timed disappearing platforms before committing to a route.
- Move through the level while enemies pursue the nearest player.
- Use melee attacks when enemies or other players enter sword range.

## Scenes

| Scene | Purpose |
| --- | --- |
| `Assets/Scenes/MainMenu.unity` | Start menu and host/client options |
| `Assets/Scenes/Level1.unity` | Main playable platforming level |

The Unity build settings use the main menu as scene index `0` and Level 1 as scene index `1`.

## Controls

The active bindings are defined in [Assets/InputSystem_Actions.inputactions](Assets/InputSystem_Actions.inputactions).

| Action | Keyboard and mouse |
| --- | --- |
| Move | `A` / `D` or `Left` / `Right Arrow` |
| Jump | `Space` |
| Jetpack | Hold `J` |
| Attack | `K` |
| Pause menu | `Escape` |

The input asset also includes bindings for gamepads and other supported devices.

## Requirements

- [Unity Hub](https://unity.com/download)
- Unity **6000.3.13f1** (revision `8c4f11e4fb20`)
- Git, for cloning the repository
- At least one of the platforms supported by the Unity Editor

## Getting Started

1. Install Unity Hub and Unity **6000.3.13f1**.
2. Clone the repository:

   ```bash
   git clone https://github.com/Shreyansh109/Out-of-Line.git
   cd Out-of-Line
   ```

3. Open the repository folder in Unity Hub.
4. Open `Assets/Scenes/MainMenu.unity`.
5. Press **Play** in the Unity Editor.

To test Level 1 directly, open `Assets/Scenes/Level1.unity` and press **Play**.

## Running the Existing Build

An existing Windows standalone build is stored in `BuildStore/`. Run:

```text
BuildStore/Out-of-Line.exe
```

The build folder is a generated output and may need to be rebuilt after source changes.

## Multiplayer

The project uses Unity Netcode for GameObjects.

- Start a host or client from the main menu.
- Player input and camera control are restricted to the owning client.
- Health is stored in a server-writeable `NetworkVariable`.
- Player movement, jetpack, and sword sounds use network RPCs.

Run one host instance and one or more additional client instances to test multiplayer locally.

## Project Structure

- `Assets/Scripts/` - player, enemy, combat, menu, platform, and UI scripts
- `Assets/Scenes/` - main menu and gameplay scenes
- `Assets/Prefabs/` - player, enemy, bird, platform, and UI prefabs
- `Assets/Animations/` - animation clips and controller assets
- `Assets/Audios/` - music and sound effects
- `Assets/MetroidvaniaController/` - imported controller assets and resources
- `Assets/InputSystem_Actions.inputactions` - keyboard and device bindings
- `Packages/manifest.json` - Unity package dependencies
- `ProjectSettings/` - editor, input, graphics, and build configuration
- `BuildStore/` - existing generated Windows build output

## Development Notes

- Jetpack fuel is consumed while active and refills while it is released.
- Player movement and networked player actions use the local owner check.
- Moving platforms support configurable horizontal or vertical movement.
- Disappearing platforms alternate renderer and collider state on a timed cycle.
- The repository includes generated folders such as `Library/`, `Temp/`, and `BuildStore/`; these should not be treated as authored source.
- Unity-generated project and package cache folders are excluded by `.gitignore`.

## Tech Stack

- Unity 6000.3.13f1
- C# with Unity 2D physics
- Unity Input System
- Unity Netcode for GameObjects
- Universal Render Pipeline
- Cinemachine
- TextMesh Pro
- Unity Services Multiplayer and Multiplayer Tools

## Roadmap

- Expand enemy types and combat behavior
- Improve level layout and traversal routes
- Add health, respawning, and checkpoints
- Expand UI and combat feedback
- Add progression and collectible systems
- Improve multiplayer synchronization and player spawning
- Add saved settings and more complete audio mixing

## Contributing

Contributions are welcome. Before submitting a change:

1. Create a branch for the focused change.
2. Open the project with the documented Unity version.
3. Test both editor and relevant multiplayer behavior.
4. Keep generated Unity folders, build products, and local settings out of commits.
5. Open a pull request with a summary of the behavior changed and testing performed.

## License

No license file is currently included. Do not assume that third-party assets or source code in this repository may be reused outside this project.
