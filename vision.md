# 🌌 Horizon Engine

**Horizon Engine** is a modular, C#-based game engine built around a **data-driven ECS architecture**, designed for **clarity, scalability, and performance**.
It serves both as a **sandbox for engine experimentation** and a **foundation for future games**, starting with a voxel-based benchmark project that pushes rendering, physics, and ECS integration to their limits.

---

## 🚀 Core Vision

Horizon Engine is built to be a **developer-focused engine** — clean, modular, and transparent.
Every subsystem is designed to be independent yet interoperable, emphasizing code readability, performance, and extensibility over editor-driven workflows.

---

## 🧩 Key Design Goals

### **ECS-Driven Architecture**

A clean separation of **entities, components, and systems**, ensuring data-oriented, scalable, and testable gameplay logic.

### **Modular Core Layout**

Organized into well-defined subsystems for independent development:

```
/Core
  /Engine       # Game loop, ECS world management
  /Rendering    # Graphics pipeline (MonoGame integration)
  /Input        # Keyboard, mouse, and controller input
  /Physics      # Jolt Physics bindings and systems
  /Scripting    # Managed runtime and C# script bindings
  /Examples     # Sandbox projects and test implementations
```

### **MonoGame Rendering Layer**

MonoGame provides the **initial graphics backend**, enabling rapid prototyping and stable rendering during early development.
A renderer abstraction layer ensures future portability to backends like **Sokol GFX** or **Veldrid** once the core matures.
> Not sure if I'm going to switch from MonoGame, but having the abstraction is nice.
> It also lets me focus on ECS and gameplay systems first.

### **Physics via Jolt Integration**

High-performance physics simulation powered by **Jolt Physics**, integrated directly into the ECS system for seamless behavior and real-time dynamics.

### **C# Scripting Integration**

Managed scripting through **CoreCLR hosting**, enabling dynamic and reloadable gameplay logic without rebuilding the native engine.

### **Data-Driven Assets**

Maps, entities, and behaviors are defined through configuration files and scripts, paving the way for **modding**, **runtime editing**, and **tooling expansion**.

### **UI Systems**

It will eventually include a lightweight UI framework for in-game HUDs and editor tools, designed to integrate smoothly with the ECS architecture.

UI systems that would be nice to have are:
- Editor UI (like godot's/unity's editors)
- Easy to use tool to work with tilemaps
- Easy to use tool to work with animation frames

(Focusing on 2D first, 3D later)

---

## 💡 Development Philosophy

Horizon Engine is **not another Unity or Unreal** — it’s a **lightweight, extensible foundation** for your own ecosystem of games and experiments.
The goal is to keep development **code-first and data-oriented**, ensuring full control and transparency over how every system behaves.

MonoGame provides the **starting point** for fast iteration and cross-platform rendering, allowing focus on the architecture, ECS performance, and gameplay systems before introducing custom backends.

---

## ⚙️ Current Goals

* [ ] Establish ECS Core (Entities, Components, Systems)
* [ ] Integrate MonoGame as initial rendering backend
* [ ] Add Jolt Physics integration
* [ ] Implement Scripting (C# via CoreCLR)
* [ ] Introduce Chunked World Generation System
* [ ] Build Example Projects under `/Examples/`

---

## 🔧 Tech Stack

| Layer        | Technology                        |
| ------------ | --------------------------------- |
| Rendering    | **MonoGame**                      |
| Physics      | **Jolt Physics**                  |
| Scripting    | **C# (CoreCLR)**                  |
| Language     | **C# 12 / .NET 8**                |
| Architecture | **Entity-Component-System (ECS)** |
| Build System | **CMake + MSBuild**               |

---

> 🧠 *“Built for clarity. Engineered for control.”*
> Horizon Engine is your foundation for the next generation of C# game projects.
