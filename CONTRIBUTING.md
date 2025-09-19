# Contributing to Silent Vein

Thank you for your interest in contributing! This guide explains how to work on the project.

## Branching
- `main`: Stable, release-ready.
- `develop`: Integration branch.
- `feature/<short-name>`: New features.
- `fix/<short-name>`: Bug fixes.

## Workflow
1. Create a branch from `develop`.
2. Commit small, focused changes with clear messages.
3. Open a Pull Request (PR) to `develop`.
4. Ensure CI passes and request review.

## Unity Settings
- Version Control: Visible Meta Files
- Asset Serialization: Force Text
- Use asmdefs per feature folder
- Prefer ScriptableObjects for data

## Code Style
- C#: PascalCase types/methods, camelCase fields, SCREAMING_SNAKE_CASE constants.
- Keep components small and focused; avoid monoliths.
- Add XML docs for public APIs when practical.

## Tests
- Place edit-/play-mode tests under `Assets/Scripts/Tests` or equivalent.
- Aim for coverage on core systems (inventory, crafting, sanity, fractures).

## Commits & PRs
- Start title with type: feat, fix, docs, chore, refactor, test.
- Include context, screenshots, and reproduction steps when relevant.

## Large Files
- Track large binaries (audio, video, fbx, psd) with Git LFS.

## Issues
- Use issue templates to report bugs or request features.

## License
- By contributing, you agree your contributions will be licensed under the project’s license (TBD).