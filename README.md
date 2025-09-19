# Silent Vein

Psychological survival horror where your mind is the map. Explore a decaying hospital and subway while hunted by entities and your past. Enter Memory Fractures—timed, sanity‑draining shifts that reveal paths and puzzles. Scavenge, craft, and choose to fight, hide, or run as cinematic encounters push you to escape—or break.

## Features
- **Memory Fracture Mode**: First‑person, time‑limited reality shifts affecting sanity.
- **Survival Gameplay**: Stealth, limited combat, crafting, and resource scarcity.
- **Cinematic Presentation**: Hybrid third/first‑person camera with URP and Cinemachine.
- **Data‑Driven Design**: ScriptableObjects for items, enemies, recipes, and tuning.

## Requirements
- Unity 2022.3.62f1 (LTS)
- URP, Cinemachine, Input System, Addressables, Timeline, NavMesh Components

## Project Setup
1. Open in Unity 2022.3 LTS (or newer LTS if aligned).
2. Ensure Version Control settings: Visible Meta Files, Force Text.
3. Install recommended packages (Unity will prompt if missing).

## Development
- Main folders: `Assets/`, `Packages/`, `ProjectSettings/` (others are generated).
- Keep large binaries (audio, video, fbx, psd) tracked with Git LFS.

## Contributing
See [CONTRIBUTING.md](CONTRIBUTING.md) for branch strategy, code style, and PR guidelines.

## CI/CD
GitHub Actions workflow included (Unity Builder). Configure secrets before enabling builds:
- `UNITY_LICENSE`: Your Unity activation (alf) or ULF content.

## License
TBD