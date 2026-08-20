# Fish and Chips

Fish and Chips is a small 2D collection game built with Unity and C#. Guide the character through an animated level, collect the required food items, and use refreshments to keep the health bar from running out.

## Gameplay Preview

![Fish and Chips gameplay showing the player, collectibles, and underwater level](Documentation/gameplay.png)

## Gameplay

- Move through the level with **W**, **A**, **S**, and **D**.
- Collect food items to complete the objective.
- Pick up refreshments to restore health.
- Finish the collection goal before the health bar reaches zero.
- Press **Escape** to pause or resume the game.

## Features

- Responsive 2D character movement and directional animation
- Collectible and health-restoration systems
- Health, score, pause, victory, and defeat interfaces
- Animated layered backgrounds
- Start screen and scene-transition flow

## Built With

- [Unity 6](https://unity.com/) — `6000.0.68f1`
- C#
- Universal Render Pipeline with the 2D renderer
- TextMesh Pro

## Getting Started

1. Clone the repository:

   ```bash
   git clone https://github.com/yagmursudeates/fish-and-chips.git
   ```

2. Open Unity Hub and add the cloned folder as a project.
3. Open the project with Unity `6000.0.68f1` or a compatible Unity 6 version.
4. Open `Assets/Scenes/StartScene.unity`.
5. Press Play in the Unity Editor.

Unity will regenerate the local `Library`, `Temp`, `Logs`, and other cache folders when the project is opened for the first time.

## Project Structure

```text
Assets/
├── Animations/       Character and parallax animations
├── Character/        Player sprite assets
├── Scenes/           Start screen and main level
├── Scripts/          Gameplay, UI, collectible, and scene logic
├── Settings/         Universal Render Pipeline settings
└── Textures/         Environment and interface artwork
Packages/             Unity package manifest and lock file
ProjectSettings/      Unity project configuration
```

## Build

In Unity, open **File → Build Profiles**, select the target platform, add `StartScene` and `Level_1` to the build, and choose **Build**.

## Author

**Yağmur Sude Ateş**

- [GitHub](https://github.com/yagmursudeates)
- [LinkedIn](https://www.linkedin.com/in/ya%C4%9Fmur-sude-ate%C5%9F/)

## License

No license has been assigned. All rights are reserved by the author.
