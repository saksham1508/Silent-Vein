# Silent Vein — Backlog & Roadmap

## Milestones
- Prototype (0–3 months)
- Alpha (3–9 months)
- Beta (9–12 months)

## Epics
- Player & Camera (Hybrid)
- AI & Encounters
- Combat & Weapons
- Inventory & Crafting
- Sanity & Fractures
- UI/UX
- Levels & Progression
- Audio & VFX
- Save/Load & Systems
- Optimization & Build

## Prototype (0–3 months)
### Stories (High Priority)
- Player
  - Implement third-person movement, crouch, sprint [5]
  - Over-shoulder aim + handgun fire [5]
  - Knife melee with short range [3]
- Camera
  - Cinemachine third-person rig [3]
  - First-person fracture camera + blend [3]
- AI
  - Enemy FSM: Idle/Investigate/Chase/Attack [5]
  - Perception: vision cone + hearing radius [5]
  - Implement Runner, Lurker (climb flag no pathfinding on walls yet), Shrieker (scream alert) [8]
  - Noise system events: footsteps, shots, impacts [3]
- Inventory & Crafting
  - Slot-based inventory UI (12 slots) [5]
  - Pickups + stacking rules [3]
  - Crafting service + medkit recipe [3]
- Sanity
  - SanityController + drain in parasite zones + fracture penalties [5]
  - Post FX profile swaps per threshold [3]
- Fractures
  - FractureManager + timer + success/fail paths [5]
- UI/UX
  - Minimal HUD (health/sanity/ammo), inventory screen, crafting panel [8]
- Levels
  - HospitalL1 greybox + 3 encounters + 1 fracture trigger + 1 puzzle gate [13]
- Build/Perf
  - URP baseline + mobile settings + occlusion culling [5]
  - Android build pipeline and device test [5]

## Alpha (3–9 months)
- AI Behavior Trees or Utility AI [13]
- Companion (Jonas) simple follow/assist [8]
- Boss 1 (Broken Nurse) with 2 phases [13]
- Save/Load terminals + checkpoints [8]
- Cutscenes with Timeline (Prologue beats) [8]
- Audio middleware integration (FMOD/Wwise) [8]
- Grid inventory option + more crafting [8]
- Difficulty scaling & threat budget spawners [8]
- Subway chapter greybox + Trauma Beast placeholder [13]

## Beta (9–12 months)
- Complete content + VO recording [20]
- Polish passes (AI tuning, VFX, audio) [13]
- Performance optimization (batches, memory) [8]
- Analytics, achievements, store integration [8]
- QA, bug bash, release prep [20]

## Definitions of Done
- Feature works on Android device; meets perf budgets; has basic tests; content is data-driven; scenes load without errors.