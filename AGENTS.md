# Agent instructions — Reise

You are working on **reise-unity-core**, a Unity 6 URP 2D demo. Two programmers share this repo. Follow these rules so both agents produce the same kind of change.

## Read first

- Gameplay and demo scope: `docs/gameplay-outline.md` (English) or `docs/gameplay-outline.zh-Hant.md` (繁體中文)
- Shared names (events, prefabs, ids): `docs/shared-names.md` or `docs/shared-names.zh-Hant.md`
- Clone / Unity version / Git LFS: `README.md`

## Non-negotiables

- Unity version is pinned: **6000.3.21f1**. Do not upgrade the editor or bump `ProjectVersion.txt` unless the team agrees.
- Demo first: placeholder art, fake text, one playable turn loop. No Yarn Spinner, encrypted saves, DOTween, cinematics, or 8-lane campaign unless asked.
- Thin scenes, fat prefabs. `MainGame.unity` places prefabs and wires references. Do not build the HUD as loose objects in the scene.
- Prefab **screens/panels** and **spawned controls**. Do not prefab a one-off button.
- Split work by **feature** (board, trials, runes), not “one person owns all logic / the other owns all UI.”
- ScriptableObjects = authored data. Runtime state (turn, trays, affinity) stays in memory, not on the asset.
- Presentation listens to events; it does not own game rules.
- Commit `.meta` files with every asset. Never commit `Library/`, `Logs/`, `Temp/`, `UserSettings/`.
- Keep English and 繁體中文 outlines in sync if you change design or Unity conventions.

## Where new code goes

```
Assets/_Project/
  Core/  Board/  Trials/  Runes/  Characters/  Narrative/  UI/Controls/  Data/
```

Prefab names: see `docs/shared-names.md` (`BoardPanel`, `LaneTrack`, `QuestSlot`, …).

Event names: `docs/shared-names.md` → `Reise.Core.GameEvents`. Do not invent parallel event APIs.

## Shared files — do not drive-by edit

`MainGame.unity`, `InputSystem_Actions.inputactions`, URP assets, `TagManager.asset`, `ProjectSettings/*`. Coordinate; one PR at a time.

## Editor automation (optional)

Unity Skills (`com.besty.unity-skills`) is in `Packages/manifest.json`. If the user uses it, start **Window → UnitySkills** before driving the Editor. Do not invent REST calls; use that tool’s installed schemas. Skip this section if the user is not using Unity Skills.

This file is the contract for **every** coding agent. Cursor-only extras live in `.cursor/rules/`. Claude Code: also see `CLAUDE.md`. GitHub Copilot: `.github/copilot-instructions.md`.
