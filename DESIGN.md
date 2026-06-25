# Prototype 2: Architecture & Lessons Learned

## Overview
Prototype 2 is a top-down arcade survival game. The architectural focus of this project is on decoupling UI from core game logic using Event Channels, implementing object pooling to optimize performance, and utilizing the New Input System for character control.

## Architecture & Implementation Details

### 1. Event-Driven Architecture 
- **Decoupled UI**: The UI elements (like `HUD.cs` and `HealthBar.cs`) are entirely decoupled from the core game logic. 
- **ScriptableObject Event Channels**: Game state changes (such as scoring or taking damage) are broadcasted via ScriptableObject-based event channels (e.g., `IntEventChannelSO`, `HealthEventChannelSO`).
- **Data Flow**: `ScoreManager` listens for score additions via `_scoreAddChannel`, updates the internal score, and broadcasts the new total via `_scoreUpdateChannel`. The `HUD` simply listens to this update channel to reflect the UI, meaning the game logic doesn't need any hard references to the UI.

### 2. Object Pooling for Projectiles (`ObjectPooler.cs`)
- **Pre-allocation**: To prevent performance stutters from garbage collection and memory allocation during gameplay, food projectiles are pre-allocated at `Start()` inside an `ObjectPooler` and set to inactive.
- **Reuse Mechanics**: When the player attacks in `PlayerController.cs`, it requests an inactive projectile via `_objectPooler.GetPooledObject()`. When a projectile hits an animal (`DetectCollisions.cs`), it is simply deactivated (`SetActive(false)`) instead of destroyed, returning it to the pool.
- **Fallback**: If the pool is exhausted, `PlayerController` falls back to `Instantiate` to ensure gameplay isn't interrupted.

### 3. Player Controller & Input (`PlayerController.cs`)
- **New Input System**: The `PlayerInput` component is used to map inputs. The script explicitly subscribes to the `.performed` and `.canceled` actions in `OnEnable()`.
- **Animation & Physics**: Movement inputs control a `Rigidbody`'s velocity in `FixedUpdate()`, while also syncing with an `Animator` to handle the player's visual state (e.g., setting speed and static booleans).

### 4. Spawn Management (`SpawnManger.cs`)
- **Spawning Logic**: Handles releasing waves of animals. It manages both standard intervals and "burst" spawn waves using `Instantiate` at randomized bounds (top, left, and right spawn points). 
  *Note: Unlike projectiles, animals are currently instantiated rather than pooled, leaving room for future optimization.*

## Lessons Learned
- **Event Lifecycle Safety**: A critical bug was identified where `ScoreManager.cs` was incorrectly using `+=` instead of `-=` in `OnDisable()`. Fixing this reinforced the rule that every event subscription must be strictly paired with an unsubscription to prevent severe memory leaks and duplicate event firing when objects are destroyed or toggled.
- **Singleton Bloat Prevention**: The ScriptableObject Event Channel approach successfully avoided the need for a monolithic "GameManager" Singleton. Entities only know about the events they care about, making the codebase highly modular.
- **Performance vs Complexity**: Implementing the `ObjectPooler` for projectiles showed immediate benefits by eliminating GC spikes during rapid fire. However, the fallback logic in `PlayerController` (instantiating when the pool is empty) highlights the need to properly size the pool to completely avoid allocations during intense gameplay.