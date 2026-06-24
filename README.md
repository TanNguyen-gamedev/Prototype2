# Prototype 2: Feed the Animals

**Play the Game:** [Junior Programmer on Unity Play](https://play.unity.com/en/games/cc52519c-3a41-4a3b-a2c8-e76e0d26d5a2/junior-programmer)

## Gameplay Mechanic
A top-down arcade game where the player moves horizontally along the bottom edge of the screen, throwing food at waves of animals charging downwards.

## Core Game Loop
1. **Spawn**: `SpawnManager` releases waves of animals at randomized intervals and positions.
2. **Aim & Fire**: Player moves left/right and fires food projectiles upwards.
3. **Score & Health**: Hitting an animal scores points. If an animal bypasses the player, health/lives are reduced.

## Dataflow
- **Input**: New Input System triggers horizontal movement and the "Fire" action.
- **Systems**: `PlayerController` requests projectiles. `SpawnManager` handles enemy lifecycles.
- **UI/Events**: Game events (Health, Score) broadcast through `IntEventChannelSO` / `HealthEventChannelSO` to the `HUD`, decoupling logic from visuals.