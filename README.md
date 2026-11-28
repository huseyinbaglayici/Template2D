# Template2D

Unity 6.0 LTS template for 2D portrait mobile games (Built-in Render Pipeline).

Requires Unity 6000.0.85f2 (Unity 6.0 LTS).

## Getting started
1. Open the project and wait for packages to install.
2. Press Play in any scene. The game always starts from the Starter scene.

## Structure
- `Scripts/Core`: engine-level systems
- `Scripts/Common`: shared UI and tween presets
- `Scripts/Game`: the game itself. The template ships only the scene flow; build the case here.
  - `Controllers`: scene controllers (Starter, Menu, Gameplay) and scene loading
  - `Models`: data, configs and events
  - `UI`: popups and screens
  - `Helpers`: enums and constants (scene names)

Scenes (Build Profiles order): Starter (persistent, index 0), Menu, Gameplay.

Dependencies go one way: Game → Common → Core.

## Systems
| System | Location |
|---|---|
| Startup and service setup | `Game/Controllers/StarterSceneController`, `Core/Services` |
| Scene loading (additive, loading screen) | `Core/SceneLoading`, `Game/Controllers/SceneLoadingController` |
| Event bus | `Core/Events` |
| Pooling (Unity ObjectPool per prefab) | `Core/Pooling` |
| Save (JSON in PlayerPrefs) and settings | `Core/Save/JsonPrefs`, `Core/Settings` |
| Audio | `Core/Audio` |
| State machine | `Core/StateMachine` |
| Camera fit and safe area | `Core/CameraFit`, `Common/UI/SafeArea` |
| Popups and UI helpers | `Common/UI` |
| Tween presets | `Common/Tween` |
| Debug panel (F1 or three-finger tap) | `Core/Debugging` |

## Editor tools (`Tools > Project`)
- Always Start From Starter

## Packages
- DOTween (`Assets/DOTween`, imported from the Asset Store)
- Unity MCP
