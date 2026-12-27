# POP Lets

▶️ **[Play the WebGL demo](https://ahsan-rana007.github.io/POP-Lets/)**

A hyper-casual 3D puzzle game built in Unity. Swipe to move the player across the board and pop every pop-it bubble on the level to clear it.

## Gameplay / Features

- Swipe controls (forward, back, left and right) with raycast-based movement checks
- 20 hand-built levels, each its own scene, loaded through a level loader
- Colour-coded pop holders and ground planes that define each level's layout
- Particle effects when bubbles are popped, plus a dedicated audio manager for music and sounds
- Mobile hyper-casual GUI with UI manager screens
- AdMob ads integration

## Tech Stack

- Unity 2020.3.18f1
- C#
- TextMesh Pro, Unity UI (uGUI), Timeline
- Google Mobile Ads (AdMob) SDK

## Project Structure

- `Assets/Scripts/` — player controller, level loader, UI, colour holder and ads
- `Assets/Scene/` — Loader scene plus Level 1–20 scenes
- `Assets/prefabs/`, `Assets/Mesh/`, `Assets/Material/`, `Assets/Texture2D/` — level content
- `Assets/Sounds/` and `Assets/particleeffect/` — audio and effects
- `Assets/GoogleMobileAds/` — AdMob SDK
- `Packages/` and `ProjectSettings/` — Unity package and project configuration

## Getting Started

1. Open the project in Unity 2020.3.18f1 (or a compatible 2020.3 LTS version).
2. Open `Assets/Scene/Loader.unity`, the first scene in the build settings.
3. Press Play in the editor, or build for Android/iOS from Build Settings.

## Notes

- AdMob app and ad-unit IDs in this repository are placeholders — replace them with your own IDs before publishing.
- Level 1 and Level 2 scenes are large (around 60 MB each), so first import may take a while.
