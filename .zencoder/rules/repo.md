# Silent Vein — Repo Info

This file helps assistants and contributors understand project decisions and conventions at a glance.

## Project
- **Title**: Silent Vein
- **Genre**: Survival Horror, Psychological Thriller
- **Primary Platform**: Android (scalable to PC/Console)
- **Engine/Tech**: Unity (C#)
- **Camera/Controls**: Hybrid — third-person core gameplay; first-person only during Memory Fracture sequences

## Unity Baseline
- **Unity Version**: Prefer LTS (2022.3+). If upgrading, follow migration notes.
- **Render Pipeline**: URP (mobile-optimized)
- **Packages**:
  - Unity Input System
  - Cinemachine (camera rigs & blending)
  - Addressables (assets & DLC)
  - Timeline (cutscenes)
  - NavMesh Components (AI navigation)
  - Post Processing (URP integrated)
- **Optional**: FMOD/Wwise for audio middleware (TBD)

## Platforms & Targets
- **Android**: Min API 24+, target latest stable; ARM64 required
- **Performance Goals (Prototype)**: 30 FPS min on mid-tier Android; memory < 1.2 GB during Hospital demo

## Code & Folder Conventions
- **Root**
  - Assets/
    - Art/
    - Audio/
    - Fonts/
    - Materials/
    - Prefabs/
    - Scenes/
      - Boot, MainMenu, Prologue, Hospital, Subway, Fractures, Bosses
    - Settings/
    - Shaders/
    - UI/
    - AddressableGroups/
    - Scripts/
      - Runtime/
        - Core (Game, State, SaveLoad, Config)
        - Player (Movement, Camera, Interaction)
        - Combat (Weapons, Damage, Hitboxes)
        - AI (Perception, Behavior, Spawners)
        - Systems (Inventory, Crafting, Sanity, Fractures)
        - UI (HUD, Menus)
      - Editor/
      - ThirdParty/
      - Tests/
- **Assembly Definitions**: Use asmdefs per top-level feature folder
- **Naming**: `PascalCase` types, `camelCase` fields, `SCREAMING_SNAKE_CASE` constants
- **ScriptableObjects** live under `Assets/Settings` or feature folders

## Key Design Choices
- **Core Loop**: Explore → Gather → Encounter (combat/stealth) → Puzzle → Narrative → Boss → Decisions
- **Unique Mechanic**: Memory Fracture Mode (first-person, reality distortion, timed puzzles impacting Sanity)
- **Data-Driven**: Enemies, items, recipes, quests, and tuning via ScriptableObjects

## Branching & CI (TBD)
- **Branches**: `main` (stable), `develop`, `feature/*`
- **CI**: Unity Builder (GitHub Actions/Azure DevOps) planned

## This File
- Keep updated when decisions change. Assistants should read this before proposing changes.