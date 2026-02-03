# Flappy Bird Clone - Unity Project

A polished 2D infinite runner game built in Unity. This project demonstrates core game development concepts including object pooling, procedural generation, and state management.

## 🎮 Features

### Procedural Environment
- **Advanced Cloud Spawner:** Features a "Pre-warming" system that populates the screen with clouds immediately upon game start so the sky is never empty.
- **Dynamic Randomization:** Clouds spawn with randomized scales (0.8x to 1.5x) and vertical positions to create a natural, non-repetitive background.
- **Even Distribution:** Startup logic calculates screen width to ensure clouds are spaced evenly without clumping.

### Gameplay Mechanics
- **Physics-Based Movement:** The bird uses Rigidbody2D for gravity and impulse-based jumping.
- **Responsive Rotation:** The bird rotates dynamically based on its vertical velocity (tilting up when jumping, nosing down when falling).
- **Infinite Level Generation:** Pipes spawn endlessly at timed intervals with randomized height offsets.
- **Score System:** Precise collider triggers detect when the bird successfully passes through a pipe gap.

## 📂 Project Structure

The project follows a professional directory structure:
- `_Scripts/`: Contains all C# logic.
- `Prefabs/`: Pre-configured GameObjects (Pipes, Clouds).
- `Sprites/`: 2D assets and textures.
- `Scenes/`: Game levels.

## 🛠️ Script Overview

| Script | Description |
| :--- | :--- |
| **LogicScript** | The central Game Manager. It tracks the player's score, updates the UI text, and handles high-level game states (Restarting the scene and triggering the Game Over screen). |
| **BirdScript** | Controls the player character. It handles input detection (Spacebar), applies physics forces for jumping, manages sprite rotation based on velocity, and detects collisions with pipes or the ground. |
| **PipeSpawnScript** | Handles the endless generation of obstacles. It instantiates pipe prefabs at fixed time intervals and randomizes their vertical position to create gameplay variety. |
| **PipeMoveScript** | Attached to pipe objects. It moves them to the left at a constant speed and automatically destroys them when they exit the screen (Dead Zone) to manage memory. |
| **PipeMiddleScript** | A trigger script located in the empty space between pipes. It detects when the bird passes through and communicates with `LogicScript` to increment the score. |
| **CloudSpawnScript** | Manages background ambiance. It includes "Pre-warming" logic to scatter clouds across the screen at the start of the game and continues to spawn them procedurally during gameplay. |
| **CloudMoveScript** | Attached to cloud objects. It moves clouds to the left with randomized speeds to create a parallax effect and destroys them when they drift off-screen. |

## 🚀 How to Run

1. Clone this repository.
2. Open the project in Unity (Version 2022.3 or later recommended).
3. Open the main scene from the `Scenes` folder.
4. Press **Play**.

## 🕹️ Controls
- **Spacebar:** Flap / Jump