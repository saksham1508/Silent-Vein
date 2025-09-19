# Silent Vein — Technical Design (Unity/C#)

Target: Unity 2022.3 LTS (URP), Android-first. Packages: Input System, Cinemachine, Addressables, NavMesh, Timeline, URP Post FX.

## 1) Architecture Overview
- **Pattern**: State-driven game flow + service layer + data-driven content (ScriptableObjects).
- **Namespaces**: 
  - SilentVein.Core, .Core.States, .Core.Services
  - SilentVein.Gameplay.Player, .Gameplay.AI, .Gameplay.Combat
  - SilentVein.Systems.Inventory, .Systems.Crafting, .Systems.Sanity, .Systems.Fractures
  - SilentVein.UI, SilentVein.Saving
- **Scenes**: Boot → MainMenu → Prologue → HospitalL1 (+ additively loaded Fracture overlay) → BossArena.

## 2) Game State Machine
```csharp
namespace SilentVein.Core.States
{
    public interface IGameState { void Enter(); void Exit(); void Tick(float dt); }

    public sealed class GameStateMachine
    {
        private IGameState _current;
        public void Change(IGameState next)
        {
            _current?.Exit();
            _current = next;
            _current?.Enter();
        }
        public void Tick(float dt) => _current?.Tick(dt);
    }

    public sealed class BootState : IGameState { /* load addressables, settings */ }
    public sealed class MenuState : IGameState { /* UI */ }
    public sealed class GameplayState : IGameState { /* runtime systems */ }
    public sealed class FractureState : IGameState { /* first-person overlay */ }
    public sealed class PauseState : IGameState { }
    public sealed class BossState : IGameState { }
    public sealed class EndingState : IGameState { }
}
```

## 3) Services (DI-lite)
```csharp
namespace SilentVein.Core.Services
{
    public interface IInputService { Vector2 Move { get; } Vector2 Look { get; } bool Interact { get; } bool Crouch { get; } bool Sprint { get; } bool Aim { get; } bool Fire { get; } bool Reload { get; } bool Inventory { get; } }
    public interface IAudioService { void PlaySfx(AudioClip clip, Vector3 pos); void PlayMusic(AudioClip clip, float fade=0.5f); }
    public interface ISaveService { void Save(SaveData data); SaveData Load(); int Version { get; } }
    public interface ISceneService { UniTask Load(string scene, bool additive=false); UniTask Unload(string scene); }
    public interface ITimeService { float DeltaTime { get; } float FixedDeltaTime { get; } }
    public interface IDifficultyService { float ThreatBudget { get; } float AggroMultiplier { get; } }
}
```

## 4) Player & Camera
- **Hybrid Camera**: Cinemachine rigs
  - Third-person FreeLook/Composer for exploration/combat
  - First-person virtual camera for Fractures; blend via priorities
- **Controller**: CharacterController + grounded movement + crouch + sprint
```csharp
namespace SilentVein.Gameplay.Player
{
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] CharacterController controller;
        [SerializeField] float moveSpeed = 3.8f, sprintSpeed = 5.2f, crouchSpeed = 2.2f;
        [SerializeField] Transform cameraRoot; // for look
        IInputService input;
        void Update()
        {
            Vector2 mv = input.Move; Vector3 dir = new Vector3(mv.x, 0, mv.y);
            // project to camera plane, move controller; handle crouch/sprint
        }
    }
}
```

## 5) AI (Perception + Behavior)
- **Perception**: Vision cone (angle+range), hearing radius with falloff; light sensitivity flag from EnemyDefinition.
- **Navigation**: NavMeshAgent; search states; simple state machine for Prototype.
- **Noise System**: Global event bus for `NoiseEvent` (position, intensity, tag).
```csharp
namespace SilentVein.Gameplay.AI
{
    public enum NoiseTag { Footstep, Gunshot, Impact, Scream }
    public readonly struct NoiseEvent { public readonly Vector3 Pos; public readonly float Intensity; public readonly NoiseTag Tag; /* ctor */ }

    public interface INoiseService { void Emit(NoiseEvent e); event System.Action<NoiseEvent> OnNoise; }

    public sealed class EnemyAgent : MonoBehaviour
    {
        public Enemies.EnemyDefinition def;
        // states: Idle → Investigate → Chase → Attack → Search
    }
}
```

## 6) Combat & Damage
- **Damage Model**: `IDamageable` with hitboxes; weapons read `WeaponDefinition`; ammo via `ItemDefinition`.
```csharp
namespace SilentVein.Gameplay.Combat
{
    public interface IDamageable { void ApplyDamage(float amount, Vector3 hitPoint, GameObject instigator); bool IsAlive { get; } }
    public sealed class Weapon : MonoBehaviour { public Systems.Combat.WeaponDefinition def; /* fire/impact/consume ammo */ }
}
```

## 7) Inventory & Crafting
- **Inventory**: Mobile-friendly slot system (prototype). Each slot: item ref + quantity.
- **Crafting**: Validate inputs, reduce items, add output; workbench flag optional.
```csharp
namespace SilentVein.Systems.Inventory
{
    [System.Serializable] public struct InventorySlot { public Items.ItemDefinition item; public int quantity; }
    public sealed class InventoryService : MonoBehaviour
    {
        [SerializeField] int slotCount = 12;
        [SerializeField] InventorySlot[] slots;
        public bool TryAdd(Items.ItemDefinition item, int qty) { /* stack logic */ return true; }
        public bool Has(Items.ItemDefinition item, int qty) { /* check */ return true; }
        public bool Consume(Items.ItemDefinition item, int qty) { /* remove */ return true; }
    }
}

namespace SilentVein.Systems.Crafting
{
    public sealed class CraftingService : MonoBehaviour
    {
        public bool CanCraft(CraftingRecipe recipe, Systems.Inventory.InventoryService inv) { /* validate */ return true; }
        public bool Craft(CraftingRecipe recipe, Systems.Inventory.InventoryService inv) { /* consume+produce */ return true; }
    }
}
```

## 8) Sanity System
- **Config**: `SanityConfig`
- **Runtime**: Sanity value ticks down/up; thresholds trigger VFX swaps and gameplay modifiers (aim drift, UI distortion).
```csharp
namespace SilentVein.Systems.Sanity
{
    public sealed class SanityController : MonoBehaviour
    {
        public SanityConfig config;
        public int Current { get; private set; }
        public event System.Action<int> OnChanged;
        public void Lose(float amount); public void Gain(float amount);
    }
}
```

## 9) Memory Fracture System
- Additive overlay scene or layered objects; switch to first-person camera; apply post FX profile; start timer; on fail → sanity loss + enemy spawn.
```csharp
namespace SilentVein.Systems.Fractures
{
    public sealed class FractureManager : MonoBehaviour
    {
        public MemoryFractureEvent data;
        public void Begin(); // switch state/camera, start timer
        public void Resolve(FractureOutcome outcome);
    }
}
```

## 10) Save/Load
- **Model**: Versioned `SaveData` (player pos, inventory, sanity, chapter progress).
- **Format**: JSON (compressed); checkpoints + manual terminals.
```csharp
namespace SilentVein.Saving
{
    [System.Serializable]
    public sealed class SaveData { public int version=1; public string scene; public float px,py,pz; public System.Collections.Generic.List<InventoryEntry> inv; public int sanity; }
    [System.Serializable] public struct InventoryEntry { public string itemId; public int qty; }
}
```

## 11) Performance & Mobile Budgets (Prototype)
- URP: single directional light; baked GI where possible; per-room 15 draw calls target.
- Mesh budget: ≤120k visible tris; texture pages ≤2x 2048; post FX minimal (chromatic, vignette, color adjust, grain).
- Physics: fixed timestep 50 Hz; simple colliders; NavMesh modest agent count.

## 12) Testing Hooks
- Gizmos for AI vision/hearing cones; in-editor commands for sanity set, spawn enemy, give items.
- Acceptance tests aligned with Prototype Cut document.