# Stealth Detection & Suspicion System (Unity 2D)

A lightweight **2D top-down stealth prototype** built in Unity 6 (C#) that demonstrates vision-cone detection, obstacle raycasting, dynamic suspicion buildup/decay (0–100), and an independent four-state enemy awareness machine.

## Features

- **Player Movement & Actions:** Walk with `WASD`/Arrow keys, hold `Shift` to run (faster detection), and press `E` to perform a suspicious action that alerts nearby enemies within radius.
- **Enemy Vision Cone:** Three-step visual check every frame—distance, field-of-view (FOV) angle, and 2D line-of-sight raycasting (`Physics2D.Raycast`) against the `Obstacle` layer—with live in-game `LineRenderer` cone visualization.
- **Suspicion Meter (0–100):** Increases slowly when walking in sight, faster when running, spikes on suspicious actions (`E`), and drains gradually when out of sight. Values are clamped between `0` and `100`.
- **Four Awareness States:**
  - **Unaware** (`0%`) — Idle at starting position and rotation (blue).
  - **Suspicious** (`1–49%`) — Something unusual noticed (yellow).
  - **Investigating** (`50–99%`) — Moves and rotates toward the player's live position while visible, or last known position when out of sight (orange).
  - **Alert** (`100%`) — Fully detected; actively tracks the player while in sight and holds on last known position until reset (red).
- **Multiple Independent Enemies:** Each enemy maintains its own vision settings, suspicion level, awareness state, and last known position.
- **Live Suspicion UI & Reset:** Displays the highest-suspicion enemy's state, suspicion percentage, visibility, distance, and player movement mode. Press `R` to reset the entire scene.

## Controls

| Key | Action |
|---|---|
| `WASD` / Arrow Keys | Move player |
| `Shift` | Run (increases suspicion faster) |
| `E` | Perform suspicious action (noise/commotion spike) |
| `R` | Reset player and all enemies to starting state |

## Project Structure

```text
Assets/
└── Scripts/
    ├── PlayerController.cs   # Movement, running, and suspicious action event
    ├── EnemyVision.cs        # Distance, FOV angle, raycast LOS, and cone visual
    ├── SuspicionSystem.cs    # Suspicion math (0–100), clamping, and state machine
    ├── EnemyController.cs    # Continuous tracking, investigation, colors, and reset
    └── SuspicionUI.cs        # UI bar, live status text, and experiment reset
