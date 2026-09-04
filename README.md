# reise-unity-core

[繁體中文](README.zh-Hant.md)

Core Unity project for **Reise** — URP 2D, Unity 6.

## Requirements

| Tool | Version / notes |
|---|---|
| [Unity Hub](https://unity.com/download) | **6000.3.21f1** (install via Hub — version is pinned in `ProjectSettings/ProjectVersion.txt`) |
| [Git](https://git-scm.com/) | Any recent version |
| [Git LFS](https://git-lfs.com/) | Required — art/audio binaries are stored via LFS |

On Windows, Git LFS is usually included with Git for Windows. Run `git lfs version` to verify.

## Clone

```bash
git clone https://gitea.bongo-rohu.ts.net/reise/reise-unity-core.git
cd reise-unity-core
```

If you already cloned without LFS:

```bash
git lfs install
git lfs pull
```

## After cloning

1. **Install the correct Unity version** — open Unity Hub → Installs → install **6000.3.21f1** if missing.
2. **Open the project** — Hub → Add → select the cloned folder (the one containing `Assets/` and `ProjectSettings/`).
3. **Wait for first import** — Unity will regenerate `Library/` locally. This is normal and can take a few minutes.
4. **Open the play scene** — `Assets/Scenes/TitleScreen.unity` for the full loop, `CharacterSetup.unity` to skip the menu, or `MainGame.unity` to skip menu and setup.
5. **Press Play** to confirm everything loads.

You do **not** need to commit or share `Library/`, `Logs/`, `Temp/`, or `UserSettings/` — those are ignored.

## Git LFS

Binary assets (PNG, PSD, FBX, WAV, etc.) are tracked via Git LFS. Patterns are defined in `.gitattributes`.

After pulling new changes that include LFS files:

```bash
git lfs pull
```

Check which files are on LFS:

```bash
git lfs ls-files
```

If LFS files show as tiny pointer files (~130 bytes) instead of real assets, run `git lfs pull`.

## Branch workflow

- `main` — stable, playable branch
- `feature/<name>` — short-lived branches for individual tasks

```bash
git checkout main
git pull
git checkout -b feature/my-feature
# ... work, commit ...
git push -u origin feature/my-feature
```

Open a pull request on Gitea when ready to merge. Avoid long-lived personal branches.

### Tips for two devs

- Prefab **screens/panels**, not every individual button
- Keep scenes thin — put gameplay objects in prefabs
- Coordinate changes to shared assets (`InputSystem_Actions.inputactions`, URP settings, tags/layers)
- One person owns scene integration per PR when both touch the main scene

## Documentation

Design docs live in [`docs/`](docs/). Start with the gameplay outline ([English](docs/gameplay-outline.md) / [繁體中文](docs/gameplay-outline.zh-Hant.md)). **Shared names** for events, prefabs, and demo ids: [English](docs/shared-names.md) / [繁體中文](docs/shared-names.zh-Hant.md).

## Contributing (humans and any editor)

You do not need Cursor. Same conventions for everyone: [`CONTRIBUTING.md`](CONTRIBUTING.md).

## AI assistants (any tool)

**Source of truth:** [`AGENTS.md`](AGENTS.md) — Unity version, demo scope, prefabs, folders, events. Point whatever assistant you use at that file.

| Tool | Extra file (points at `AGENTS.md`) |
|---|---|
| Any / Codex / OpenCode | [`AGENTS.md`](AGENTS.md) |
| Cursor | [`.cursor/rules/`](.cursor/rules/) (auto-loads in this folder) |
| Claude Code | [`CLAUDE.md`](CLAUDE.md) |
| GitHub Copilot | [`.github/copilot-instructions.md`](.github/copilot-instructions.md) |

Unity Skills (**Window → UnitySkills**) is optional Editor automation. Install the AI-config pack for *your* IDE if you use it; it does not replace `AGENTS.md`.

## Project layout

```
Assets/
  Scenes/          Playable scenes
  Settings/        URP and render pipeline assets
docs/              Design docs (gameplay outline, etc.)
Packages/          manifest.json + package lock (do not delete)
ProjectSettings/   Editor and build settings
```

## Tech stack

- Unity **6000.3.21f1**
- **URP** (Universal Render Pipeline) — 2D template
- **Input System** (`com.unity.inputsystem`)
- **UGUI** for UI
- 2D packages (Animation, Tilemap, Aseprite import, etc.)
- **[Unity Skills](https://github.com/Besty0728/Unity-Skills)** — AI-driven Editor automation via REST

## Unity Skills

This project includes [Unity Skills](https://github.com/Besty0728/Unity-Skills) (`com.besty.unity-skills`) as a Git package in `Packages/manifest.json`. **You do not install it manually** — Unity Package Manager fetches it on first project open.

**Requirements:** Git installed, outbound access to `github.com`.

**Docs & source:** [github.com/Besty0728/Unity-Skills](https://github.com/Besty0728/Unity-Skills)

**Package URL** (already in manifest — for reference only):

```
https://github.com/Besty0728/Unity-Skills.git?path=/SkillsForUnity
```

### After cloning — using Unity Skills

1. Open the project in Unity and wait for packages to resolve.
2. Open **Window → UnitySkills** (or `Alt + Shift + U`).
3. Start the server with the toggle in the panel top bar.
4. **Using Cursor?** In the UnitySkills panel, go to **AI Config → Cursor → Install** to copy the AI skill files into this project. Restart Cursor afterward.
5. With the server running, your AI assistant can drive the Editor through Unity Skills (create objects, edit scenes, run tests, etc.).

See the upstream [Setup Guide](https://github.com/Besty0728/Unity-Skills/blob/main/docs/SETUP_GUIDE.md) for full installation, permission modes, and IDE support.

> **Note:** The Unity package (Editor plugin) and the Cursor skill files (installed via AI Config) are separate steps. The package installs automatically; the Cursor skill install is per-machine and optional — only needed if you use Cursor with Unity Skills.

## Troubleshooting

**Wrong Unity version warning**
Install **6000.3.21f1** via Unity Hub. Do not upgrade the project unless the team agrees.

**Missing textures / broken references after pull**
Run `git lfs pull`. Make sure Git LFS is installed (`git lfs install`).

**Merge conflicts in `.unity` or `.prefab` files**
Prefer prefab-based workflows to reduce this. Discuss in chat before two people edit the same scene.

**Package resolve errors on first open**
Let Unity finish importing. If a Git-based package fails, check network access to GitHub (e.g. `com.besty.unity-skills`).
