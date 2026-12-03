# Roll Ball

A 3D Unity game where you roll a ball, collect coins and avoid an enemy that chases you.

## Features

- **Walls** around the playground in both levels, so the player can't leave.
- **Pause menu** (press `Esc`) with three buttons:
  - **CANCEL** resumes the game with the same position, score and coins.
  - **QUIT** exits the game.
  - **RESTART** reloads the current level with that level's starting score.
- **Game over:** the lose message shows, then after 5 seconds Level 1 loads with score 0.
- **Win:** the win message shows, then after 5 seconds Level 2 loads and the score is kept.
- **Level 2:** top-down camera, 8 obstacles, and an enemy that walks around the obstacles to chase the player.

## Controls

| Key | Action |
|---|---|
| Arrow keys or WASD | Move the ball |
| Esc | Open the pause menu |

## Scripts

- `PlayerController.cs` - movement, coins, win and lose
- `GameManager.cs` - score, high score, delayed scene loading
- `PauseMenu.cs` - pause menu buttons
- `EnemyController.cs` - enemy chases the player using a NavMesh
- `CameraController.cs` - camera follows the player in Level 1
- `CoinController.cs` - coin rotation

## How to run

1. Open the project folder with Unity (version 2022.3).
2. Open `Assets/Scenes/Level_1`.
3. Press Play.
