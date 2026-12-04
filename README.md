# 🥞 Flappy Pancake

A cute 2D Flappy Bird–style game made in **Unity**, where a fluffy, smiling pancake flies through a cozy kitchen, dodging frying pans and collecting butter.

🎮 **[Play it in your browser on itch.io](https://noura-almedlej.itch.io/flappy-pancake)**

![Gameplay](Screenshots/gameplay.jpg)

## About the Project

This game was developed for **CS1447: Game Application Development** at the College of Computer and Information Sciences, Imam Mohammad Ibn Saud Islamic University, in three phases:

| Phase | What was built |
|---|---|
| Phase 1 | The base game: kitchen theme, pan obstacles, start menu, Easy and Hard levels, and sounds |
| Phase 2 | Character shop, collectible butter coins, score and timer system, power bar, and shield and magnet rewards |
| Phase 3 | Game Design Document describing the full game |

## How to Play

Press **Space** or **Left Click** to make the pancake flap upward. Fly through the gaps between the frying pans and collect the butter.

- Each round lasts **60 seconds**. When the time runs out, the **Time's Up** screen shows your final scores.
- The pancake starts with **100% power** and loses **5%** every time it hits a pan or the kitchen counter. At **0%**, the game is over.

## Features

**Start menu** with Select Level, Shop and Play buttons.

![Start menu](Screenshots/menu.jpg)

**Character shop** with four pancakes to choose from: Classic Pancake, Choco Cherry, Strawberry Dream and Matcha Sakura. The choice is saved between sessions.

![Shop](Screenshots/shop.jpg)

**Two difficulty levels:**

| Level | Pan speed | Gap between pans | New pans appear |
|---|---|---|---|
| Easy | Slow | Big | Every 3 seconds |
| Hard | Fast | Small | Every 1.6 seconds |

**Butter coins** appear between the pans at random heights and in random patterns (row, column or diagonal).

**Score system:** pans passed and butter collected are counted separately at the top of the screen, next to a 60-second timer.

**Power bar:** shows the pancake's power, changes from green to red as it drops, and the pancake blinks with a hurt face after each hit.

![Hit](Screenshots/hit.jpg)

**Rewards:**

| Reward | When | Effect |
|---|---|---|
| 🫧 Shield | Every 10 butters collected | No power is lost from hits for 5 seconds |
| 🧲 Magnet | Every 10 pans passed | Nearby butter flies to the pancake for 10 seconds |

**End screens** (Time's Up and Game Over) show the final scores, with Restart and Menu buttons.

![Time's Up](Screenshots/times_up.jpg)

**Sounds:** kitchen background ambience, pan collision, game over, winning, butter collect, shield and magnet sound effects.

## Scripts

| Script | Purpose |
|---|---|
| `GameSettings.cs` | Stores the chosen level and character between scenes |
| `CharacterDatabase.cs` | ScriptableObject holding the shop characters and their sprites |
| `MainMenuScript.cs` | Level selection and the Play button |
| `ShopScript.cs` | Browsing and selecting characters in the shop |
| `PancakeScript.cs` | Flapping, character sprites, hits, blinking and power-up visuals |
| `PipeSpawnScript.cs` | Spawns the pans and the random groups of butter |
| `PipeMoveScript.cs` | Moves the pans and sets the gap size for the level |
| `PipeMiddleScript.cs` | Counts each pan the pancake passes |
| `CoinScript.cs` | Butter movement, collection and the magnet pull |
| `LogicScript.cs` | Scores, timer, power, rewards, sounds and end screens |

## How to Run

1. Clone or download this repository.
2. Open the project in **Unity Hub** using **Unity 6.3 LTS (6000.3.18f1)** or newer.
3. Open the `MainMenu` scene from `Assets/Scenes` and press **Play**.

## Credits

The sprites and sound effects were created with the help of AI (Claude by Anthropic). The game design, Unity setup and scene work were done by the author.

## Author

**Noura Almedlej**, Computer Science student at Imam Mohammad Ibn Saud Islamic University
