# Prototype 2: Architecture & Lessons Learned

## Architecture
- **SO Event Channel/ Event Driven**: The UI (`HUD.cs`, `HealthBar.cs`) is completely decoupled from the game logic. Game entities communicate state changes via **ScriptableObject Event Channels** (e.g., `IntEventChannelSO`), acting as the Presenter layer.
- **Object Pooling**: Implemented `ObjectPooler` for projectiles and animals. Instead of expensive `Instantiate()` and `Destroy()` calls during gameplay, objects are pre-allocated and toggled via `gameObject.SetActive()`.

## What We Learnt
- **Event-Driven Architecture**: Using ScriptableObjects for events prevents tight coupling and Singleton bloat. The player doesn't need to know the HUD exists; it just fires an event.
- **Performance**: Zero-allocation mechanics achieved through pooling. Memory spikes and Garbage Collection stutters are eliminated during the intense waves of animal spawning.