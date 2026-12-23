# Contributing

You do not need Cursor (or any AI tool) to work on this repo. Same Unity conventions apply either way.

## Setup

Follow the [README](README.md): Unity **6000.3.21f1**, Git, Git LFS. Open the folder that contains `Assets/` and `ProjectSettings/`.

Design (what to build): [docs/gameplay-outline.md](docs/gameplay-outline.md) / [繁體中文](docs/gameplay-outline.zh-Hant.md).

Shared names (events, prefabs, demo ids): [docs/shared-names.md](docs/shared-names.md) / [繁體中文](docs/shared-names.zh-Hant.md).

If you **do** use an AI assistant, point it at [`AGENTS.md`](AGENTS.md). That file is tool-agnostic. Cursor, Claude Code, Copilot, and others should all follow it.

## Git

- Branch from `main`: `feature/<short-name>`
- Short PRs on GitHub. Rebase often. No long-lived personal branches.
- Commit `.meta` files with every new asset.
- Never commit `Library/`, `Logs/`, `Temp/`, `UserSettings/`.

## Unity

- **Thin scenes, fat prefabs.** `MainGame` should place prefabs and wire references, not hold the whole HUD as loose objects.
- Prefab **whole panels** (`BoardPanel`, `DialoguePopup`, …) and **spawned/reused controls** (`ChoiceButton`, `TrialCoin`, `LaneTrack`). Do not prefab a one-off button.
- New work goes under `Assets/_Project/` by feature (`Board/`, `Trials/`, `Runes/`, …), not a global `Scripts/` dump.
- ScriptableObjects = designer data. Current turn, trays, and affinity live in runtime state, not on the asset.
- UI listens to events; it does not own game rules.
- Do not bump the Unity version or casually edit Input Actions, URP settings, or tags — those are shared. One PR at a time.
- Demo: placeholder art and fake text. Do not add Yarn Spinner, save/load, or cinematics unless the team agrees.

Prefab names to reuse: `BoardPanel`, `LaneTrack`, `QuestSlot`, `CoinTraysPanel`, `TrialCoin`, `HourglassPanel`, `ScrollNarrator`, `DialoguePopup`, `ChoiceButton`, `CharacterZone`, `PlayerPiece`.

## Docs

If you change design or these conventions, update **both** English and 繁體中文 outlines.
