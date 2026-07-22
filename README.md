# Snake 2D/3D Game Collection — Unity · C#

![Unity](https://img.shields.io/badge/Unity-2022.3%20LTS-000000?logo=unity&logoColor=white) ![C#](https://img.shields.io/badge/C%23-.NET-239120?logo=csharp&logoColor=white) ![URP](https://img.shields.io/badge/Render%20Pipeline-URP-blue)

> Source code from a bachelor's thesis project — a two-variant Snake game collection built as a case study in software architecture, not just a game.

## About

This project explores a simple question: **how do you support multiple variants of the same game, each with its own rules, without duplicating code or blocking future extensions?**

Snake was chosen deliberately _because_ its rules are simple and well understood. That meant no effort had to go into inventing gameplay, all of it could go into the architecture instead.

The result is a small collection of two playable variants, connected through a navigable 3D hub:

- **Snake Classic** — the traditional ruleset: grow on eating, die on collision, speed up over time.
- **Snake Reverse** — a modified ruleset where the snake grows _and reverses its entire body_ on every food eaten. There are also four timed pickups with temporary effects (speed boost, slowdown, extra food, inverted controls).
- **Hub (3D)** — a small navigable space connecting both variants through portals, with persistent score tracking.

## What's in this repository

This repository contains **only the C# source code**, extracted from the full Unity project. It does not include:

- Unity project files (scenes, prefabs, `.meta` files, etc.)
- Assets

The code alone won't compile as a standalone project. It's here to be **read**, not run.

## Tech stack

- Unity 2022.3 LTS, Universal Render Pipeline (URP)
- C#
- Cinemachine (FreeLook camera, hub scene)
- TextMeshPro (UI)

## Architecture highlights

- **Four scenes, five persistent systems.** A `Boot` scene instantiates five long-lived managers (`SettingsManager`, `AudioManager`, `GameContext`, `SceneLoader`, `ScoreManager`) once, marked `DontDestroyOnLoad`, and shared by every other scene.
- **Strict separation between game logic and presentation.** Core game state (`SnakeBody`, `Grid2D`, `TickClock`) is written in plain C#, with zero dependency on `MonoBehaviour` or any Unity API. Presentation classes subscribe to events fired by the logic layer.
- **Design patterns, applied only where justified.** Every pattern in the codebase was introduced to solve a concrete problem with at least two real consumers already in the project.

| Pattern        | Where                             | Consumer                                 |
| -------------- | --------------------------------- | ---------------------------------------- |
| Strategy       | IEatingRule, IPickupEffect        | 2 eating rules, 4 pickup effects         |
| Observer       | ISnakeGameplay, EffectManager     | 4 gameplay observers, 2 effect observers |
| State Machine  | GameStateManager, HubStateManager | Match lifecycle, Hub lifecycle           |
| Singleton      | The 5 persistent managers         | Used across all scenes                   |
| Modifier stack | ITickModifier                     | 4 independent speed modifiers            |

- **Extensibility, demonstrated.** Snake Reverse — a variant with different eating rules, four new pickups, and interpolated movement — was added entirely by _extending_ the shared core (new classes implementing existing interfaces), with **no structural changes** to the code shared with Classic. That's the Open/Closed principle validated by construction.

## Testing approach

Testing was manual and exploratory, organized around complete player sessions (boot → hub → match → hub → match) rather than isolated unit checks.

That process surfaced a real architecture bug: food would occasionally spawn on top of an already-active pickup, because each spawner computed free grid cells independently — and each did it slightly differently. The fix was a single shared `GridOccupancyTracker` acting as the one source of truth for grid occupancy, consulted by every spawner. The bug wasn't a coding mistake, it was a missing single source of truth.

## Repository structure

The code is organized to mirror the project's namespaces:

| Core/                             | persistent app-wide systems (managers, boot, scene loading) |
| --------------------------------- | ----------------------------------------------------------- |
| Hub/                              | hub scene logic (portals, hub state, options)               |
| Player/HubSpecific/               | the 3D hub snake (movement, trail, camera input)            |
| SnakeGame/Core/                   | shared game logic used by both variants                     |
| SnakeGame/Variant/Classic/        | Snake Classic–specific classes                              |
| SnakeGame/Variant/Reverse/        | Snake Reverse–specific classes                              |
| SnakeGame/Variant/Reverse/Pickup/ | pickup & temporary-effect system (Reverse only)             |

## Background

Developed as a bachelor's thesis project at "Dunărea de Jos" University of Galați, Faculty of Automation, Computer Science, Electrical and Electronic Engineering, under academic supervision. The full thesis (in Romanian) documents the architecture, design decisions, and rejected alternatives in detail.

Shared here for portfolio purposes.
