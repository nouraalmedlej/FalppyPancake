# 🥞 Flappy Pancake

A cute 2D Flappy Bird–style game made in **Unity**, where a fluffy, smiling pancake flies through a cozy kitchen, dodging frying pans and collecting butter.

![Gameplay preview](Assets/Sprites/gameplay_preview.png)

## About the Project

This game was developed as **Phase 1 of the CS1447: Game Application Development** course project at the College of Computer and Information Sciences, Imam Mohammad Ibn Saud Islamic University.

The goal was to build a Flappy Bird game in Unity and customize it with a unique theme, a start menu, two difficulty levels, and sound effects.

## How to Play

Press **Space** or **Left Click** to make the pancake flap upward. Fly through the gaps between the frying pans and collect the butter in each gap.

- **Win:** collect **20 butters** (pass 20 pans).
- **Lose:** hit a pan, fall onto the kitchen counter, or fly off the top of the screen.

## Features

- **Start menu** with the game title, a pancake picture, and **Select Level** / **Play** buttons
- **Two difficulty levels:**

| Level | Pan speed | Gap between pans | Spawn rate |
|---|---|---|---|
| Easy | Slow | Big | Every 3 seconds |
| Hard | Fast | Small | Every 1.6 seconds |

- **Sounds:** kitchen background ambience, a pan "bonk" on collision, a game over sound that plays right after the collision, and a winning sound
- **Pancake expressions:** normal, flapping, and dizzy when hurt
- **Game Over and Win screens** with Restart and Main Menu buttons

## Scripts

| Script | Purpose |
|---|---|
| `GameSettings.cs` | Stores the chosen level's values (speed, gap size, spawn rate) between scenes |
| `MainMenuScript.cs` | Handles the level selection and the Play button |
| `PancakeScript.cs` | Pancake movement, flapping, sprite changes, and collision detection |
| `PipeSpawnScript.cs` | Spawns the pan obstacles at random heights |
| `PipeMoveScript.cs` | Moves the pans to the left and adjusts the gap based on the level |
| `PipeMiddleScript.cs` | Detects when the pancake passes a gap and collects the butter |
| `LogicScript.cs` | Score, win/lose logic, sounds, and the Game Over / Win screens |

## How to Run

1. Clone or download this repository.
2. Open the project in **Unity Hub** using **Unity 6.3 LTS (6000.3.18f1)** or newer.
3. Open the `MainMenu` scene from `Assets/Scenes` and press **Play**.

## Author

**Noura Almedlej**, Computer Science student at Imam Mohammad Ibn Saud Islamic University
