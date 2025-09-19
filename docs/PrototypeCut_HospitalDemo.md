# Silent Vein — Prototype Cut (Hospital Demo)

Goal: 10–20 min playable slice demonstrating core loop, stealth/combat, sanity basics, and a short Memory Fracture.

## Scope
- Scenes: Boot → MainMenu → Prologue (tutorial) → HospitalL1 (core) → FractureOverlay (additive) → BossGate (placeholder arena, no complex boss AI yet)
- Systems: Player controller (3rd person), first-person fracture mode, handgun + knife, inventory (slots), crafting (1–2 recipes), sanity v1, AI v1 (Runner/Lurker/Shrieker), noise system, basic UI.
- Content: 3 enemy encounters, 1 fracture sequence, 1 puzzle gate, boss door unlock.

## KPIs
- Performance: 30 FPS on mid-tier Android; ≤15 draw calls per room; ≤120k tris visible; stable memory (<1.2 GB).
- Gameplay: 2–3 stealth opportunities; 1 shrieker alarm scenario; sanity failure path spawns an Echo.

## Acceptance Tests
1. Input & Camera
   - Third-person controls responsive, aim over-shoulder; fracture switches to first-person with post FX.
2. Stealth & Noise
   - Crouch reduces footstep noise; shots emit high-intensity noise; shrieker scream alerts others in radius.
3. Combat
   - Pistol consumes ammo; knife deals melee damage with short range; headshots increase damage (optional in prototype).
4. Inventory & Crafting
   - Pick up scrap; craft 1 medkit; use medkit to heal; inventory displays stack counts.
5. Sanity
   - Enter parasite zone → sanity drains; fracture failure reduces sanity; low sanity swaps VFX profile.
6. Fracture Event
   - Timer visible; failure spawns 1 shrieker; success restores sanity and exits to hospital.
7. Progression
   - Solve single puzzle to unlock boss door; reach boss arena placeholder → prototype complete.

## Content Breakdown
- Items: Scrap, Medkit, Pistol Ammo, Knife, Handgun
- Enemies: Runner (fast/fragile), Lurker (ambush/climb), Shrieker (alerts)
- Fracture: TutorialFracture (30s timer)
- Puzzle: Keypad or fuse box (single-step)

## Scene Flow
- Boot: preload settings → MainMenu
- MainMenu: New Game → Prologue → HospitalL1
- HospitalL1: 3 encounters (stealth favored), puzzle gate, fracture trigger, boss door
- FractureOverlay (additive): event timer, rules, outcome → return to HospitalL1

## Risks & Mitigations
- Mobile perf: URP tuned, LODs, occlusion culling, texture limits
- AI complexity: keep to FSM; delay Behavior Trees to Alpha
- Controls: mobile gestures kept minimal; fallback on on-screen buttons for prototype

## Dev Notes
- Use ScriptableObjects created in Assets/Content/ScriptableObjects
- Place Cinemachine cameras and set blend for fracture transitions
- Add one `NoiseService` singleton to broadcast noise events