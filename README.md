# Tower Craft: Wizard Bricks 🧙‍♂️🧱

## English Version

A stylized 2D physics-based puzzle game built with Unity. The project focuses on scalable architecture, modular runtime systems, and high-performance mobile execution with clean data-driven design.

### 🏗️ Architecture & Core Systems

The game codebase is structured under strict **SOLID** principles, decoupling gameplay states, rendering layers, and physical computations.

* **Event-Driven Architecture (`EventBus<T>`):** Eliminates hard dependencies using a typesafe, generic global event system. Core modules (VFX, Audio, UI, Mechanics) communicate entirely through asynchronous `EventBinding<T>`, preventing tight coupling and ensuring high maintainability.
* **Zero-Allocation Object Pooling (`PoolManager`):** Optimizes memory usage by tracking dynamic objects (Falling Blocks, Item Bubbles, Particle VFX) using native integer `GetInstanceID()` lookups instead of heavy string evaluations. This eliminates runtime heap allocations ($GC.Alloc$) and garbage collection spikes.
* **Extendable Creational Patterns:** Utilizing a robust `PersistentSingleton` with lazy instantiation and clear destruction handlers to manage critical cross-scene states safely without memory leaks.
* **Modular Inventory & Spell System:** Features a split-inventory manager supporting standard and premium item categories. Built with flexible probability matrices for item collection and structural input-lock handling during active spell states.

### 🚀 Key Features

1.  **Dynamic Physics Puzzle Controls:** Intuitive real-time manipulation of active entities backed by tailored angular drag modifiers, balancing structural stability with unpredictable, physical challenges.
2.  **Immersive Game Feel (Juiciness):** Advanced visual feedback integration featuring event-triggered screen shaking, responsive *Hit Stop (Frame Freezing)* routines on impactful collisions, and synchronized element bursts.
3.  **Code-Driven Shader Utilities:** Dynamic instantiation and manipulation of custom materials via unified address pipelines (`Resources.Load`), rendering dynamic damage flashes, glowing active items, and smooth transitions.
4.  **Data-Driven Audio Mixer:** A persistent Sound/BGM management engine integrated with automated saving (`PlayerPrefs`), smooth linear interpolation for audio fades, and safe clipping limits.

### 🛠️ Mobile & Tech Stack Optimization
* **Physics Timestep Calibration:** Adjusted `Fixed Timestep` intervals configured alongside active Rigidbody Interpolation to dramatically reduce CPU processing spikes on mobile hardware.
* **Optimized Collision Matrix:** Streamlined internal physics collision masks to process only mandatory layer interactions, preventing unnecessary native C++ broad-phase overlap calculations.
* **Production Build Pipeline:** Deployed via **IL2CPP Scripting Backend** targeting concurrent `ARMv7` and `ARM64` architectures for fully hardware-accelerated Android distributions.
