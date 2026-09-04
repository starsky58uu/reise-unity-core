# reise-unity-core

[English](README.md)

**Reise** 的 Unity 核心專案 — URP 2D，Unity 6。

## 需求

| 工具 | 版本／說明 |
|---|---|
| [Unity Hub](https://unity.com/download) | **6000.3.21f1**（透過 Hub 安裝 — 版本鎖在 `ProjectSettings/ProjectVersion.txt`） |
| [Git](https://git-scm.com/) | 任一近期版本 |
| [Git LFS](https://git-lfs.com/) | 必要 — 美術／音訊二進位檔走 LFS |

Windows 上 Git for Windows 通常已含 Git LFS。執行 `git lfs version` 確認。

## Clone

```bash
git clone https://gitea.bongo-rohu.ts.net/reise/reise-unity-core.git
cd reise-unity-core
```

若 clone 時沒有 LFS：

```bash
git lfs install
git lfs pull
```

## Clone 之後

1. **安裝正確的 Unity 版本** — 開 Unity Hub → Installs → 若沒有就裝 **6000.3.21f1**。
2. **開啟專案** — Hub → Add → 選 clone 下來的資料夾（內含 `Assets/` 與 `ProjectSettings/` 的那一層）。
3. **等第一次匯入** — Unity 會在本機重建 `Library/`，正常，可能要幾分鐘。
4. **開啟遊玩場景** — 完整循環用 `Assets/Scenes/TitleScreen.unity`；跳過選單用 `CharacterSetup.unity`；跳過選單與開局設定用 `MainGame.unity`。
5. **按 Play** 確認能跑。

**不要** commit 或分享 `Library/`、`Logs/`、`Temp/`、`UserSettings/` — 這些已在 ignore 裡。

## Git LFS

二進位資源（PNG、PSD、FBX、WAV 等）走 Git LFS。規則在 `.gitattributes`。

pull 到有 LFS 檔的更新後：

```bash
git lfs pull
```

查看哪些檔在 LFS 上：

```bash
git lfs ls-files
```

若資源變成很小的 pointer 檔（約 130 bytes）而不是真檔案，執行 `git lfs pull`。

## 分支流程

- `main` — 穩定、可玩的分支
- `feature/<名稱>` — 短期功能分支

```bash
git checkout main
git pull
git checkout -b feature/my-feature
# ... 開發、commit ...
git push -u origin feature/my-feature
```

完成後在 Gitea 開 pull request。避免長期個人分支。

### 兩人開發小提示

- Prefab **整塊畫面／面板**，不是每個按鈕各做一個
- 場景要薄 — 玩法物件放 Prefab
- 協調共享資產的修改（`InputSystem_Actions.inputactions`、URP 設定、tags/layers）
- 兩人都會動主場景時，每個 PR 只讓一人負責場景整合

## 文件

設計文件在 [`docs/`](docs/)。玩法大綱：[English](docs/gameplay-outline.md) / [繁體中文](docs/gameplay-outline.zh-Hant.md)。**共用命名**（事件、Prefab、demo id）：[English](docs/shared-names.md) / [繁體中文](docs/shared-names.zh-Hant.md)。

## 貢獻（人類與任何編輯器）

不一定要用 Cursor。所有人同一套規範：[`CONTRIBUTING.md`](CONTRIBUTING.md)。

## AI 助理（任何工具）

**唯一依據：** [`AGENTS.md`](AGENTS.md) — Unity 版本、Demo 範圍、Prefab、資料夾、事件。不管你用哪種助理，都指向這份檔。

| 工具 | 額外檔案（指向 `AGENTS.md`） |
|---|---|
| 通用 / Codex / OpenCode | [`AGENTS.md`](AGENTS.md) |
| Cursor | [`.cursor/rules/`](.cursor/rules/)（在此資料夾開啟時自動載入） |
| Claude Code | [`CLAUDE.md`](CLAUDE.md) |
| GitHub Copilot | [`.github/copilot-instructions.md`](.github/copilot-instructions.md) |

Unity Skills（**Window → UnitySkills**）是選用的 Editor 自動化。若要用，在 *你的* IDE 裝 AI 設定包；不能取代 `AGENTS.md`。

## 專案結構

```
Assets/
  Scenes/          可玩場景
  Settings/        URP 與渲染管線資源
docs/              設計文件（玩法大綱等）
Packages/          manifest.json + package lock（勿刪）
ProjectSettings/   Editor 與 Build 設定
```

## 技術棧

- Unity **6000.3.21f1**
- **URP**（Universal Render Pipeline）— 2D 範本
- **Input System**（`com.unity.inputsystem`）
- **UGUI** 做 UI
- 2D 套件（Animation、Tilemap、Aseprite 匯入等）
- **[Unity Skills](https://github.com/Besty0728/Unity-Skills)** — 透過 REST 驅動 Editor 的 AI 自動化

## Unity Skills

本專案在 `Packages/manifest.json` 已含 [Unity Skills](https://github.com/Besty0728/Unity-Skills)（`com.besty.unity-skills`）Git 套件。**不必手動安裝** — 第一次開專案時 Unity Package Manager 會拉下來。

**需求：** 已安裝 Git、能連 `github.com`。

**文件與原始碼：** [github.com/Besty0728/Unity-Skills](https://github.com/Besty0728/Unity-Skills)

**套件 URL**（已在 manifest — 僅供參考）：

```
https://github.com/Besty0728/Unity-Skills.git?path=/SkillsForUnity
```

### Clone 之後 — 使用 Unity Skills

1. 在 Unity 開專案，等套件解析完成。
2. 開 **Window → UnitySkills**（或 `Alt + Shift + U`）。
3. 用面板上方開關啟動 server。
4. **用 Cursor？** 在 UnitySkills 面板 **AI Config → Cursor → Install**，把 AI skill 檔複製進專案。之後重開 Cursor。
5. Server 跑著時，AI 助理可透過 Unity Skills 操作 Editor（建物件、改場景、跑測試等）。

完整安裝、權限模式、IDE 支援見上游 [Setup Guide](https://github.com/Besty0728/Unity-Skills/blob/main/docs/SETUP_GUIDE.md)。

> **注意：** Unity 套件（Editor 外掛）與 Cursor skill 檔（經 AI Config 安裝）是兩步。套件會自動裝；Cursor skill 是每台機器、選用 — 只有用 Cursor + Unity Skills 才需要。

## 疑難排解

**Unity 版本不符**
透過 Unity Hub 安裝 **6000.3.21f1**。除非團隊同意，不要升級專案。

**Pull 後貼圖缺失／參考斷掉**
執行 `git lfs pull`。確認已裝 Git LFS（`git lfs install`）。

**`.unity` 或 `.prefab` 合併衝突**
多用 Prefab 流程可減少衝突。兩人改同一場景前先溝通。

**第一次開啟時套件解析失敗**
等 Unity 匯入完成。Git 套件失敗時檢查能否連 GitHub（例如 `com.besty.unity-skills`）。
