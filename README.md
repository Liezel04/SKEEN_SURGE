# SKEEN SURGE

A fast-paced 3D survival action game built in **Unity 6** and **C#** featuring dual ranged attacks, three distinct enemy archetypes with proximity slow mechanics, escalating randomized wave spawners, and a persistent player leaderboard.

## Gameplay Preview

▶️ **[Watch SKEEN SURGE Gameplay Video](https://drive.google.com/file/d/1nuLajREhi4WGPrp_4Gec0AJzZ4xBkh3Z/view?usp=sharing)**

## Core Gameplay & Mechanics

- **Dual Ranged Combat System:**
  - **Zap Attack (`Left Click`):** Rapid single-target ranged energy attack for precision combat.
  - **Heavy Laser (`Right Click`):** High-power area/multi-target laser capable of clearing dense groups of enemies.
- **Three Distinct Enemy Archetypes & AI:** Features three enemy types with unique health, movement speeds, and combat behaviors—including a heavy enemy class that applies a proximity slow effect when the player gets too close.
- **Escalating Randomized Wave Spawner:** Dynamically spawns randomized mixes of all three enemy types on an accelerating timer curve (stepping down from 30s → 20s → 15s, and locking into relentless horde waves to push survival intensity).
- **Survival Timer, Player Name Input & Leaderboard:** Tracks live survival time, pairs it with the player's custom entered name from the pre-game screen, and records scores onto the main menu leaderboard upon defeat.
- **Complete Menu & UI Flow:** Includes interactive **Play**, **Instructions**, and **Leaderboard** views with smooth post-game state transitions.

## Tech Stack

- **Engine:** Unity 6 (3D)
- **Language:** C#
- **Systems:** Modular gameplay scripts, custom enemy AI & proximity debuffs, dynamic wave-spawning coroutine/timer scaling, survival time tracking & leaderboard persistence
