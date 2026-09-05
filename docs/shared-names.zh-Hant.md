# 共用命名 — Reise Demo

[English](shared-names.md)

**兩位程式與所有 AI 工具的契約。** 程式、Prefab、資源、分支、事件請用下列**完全相同**的字串。要新增命名請先 PR 更新本檔再使用。

玩法背景：[`gameplay-outline.zh-Hant.md`](gameplay-outline.zh-Hant.md)。

---

## Git 分支

| 格式 | 範例 | 負責 |
|---|---|---|
| `feature/board` | 棋盤、線、格子、棋子 | Dev B |
| `feature/trials` | 回合、沙漏、硬幣三盤 | Dev A |
| `feature/runes` | 擲符石、對話彈窗 | 任一 |
| `feature/narrative` | 卷軸、結局 | 任一 |
| `feature/characters` | 點數分配、棋子、好感 | 任一 |
| `feature/title` | 開始畫面場景 | 任一 |
| `feature/character-setup` | CharacterSetup 場景（點數分配） | 任一 |
| `feature/companion-pick` | CharacterSetup 上的開局選夥伴 | 任一 |
| `feature/quest-preview` | 點任務格時 ChatLog 顯示說明 | 任一 |

不要用 `dev-willy` 這類長期個人分支。

---

## 場景

| 場景 | 路徑 | 用途 |
|---|---|---|
| `TitleScreen` | `Assets/Scenes/TitleScreen.unity` | 開始選單。開始遊戲會載入 `CharacterSetup`。 |
| `CharacterSetup` | `Assets/Scenes/CharacterSetup.unity` | 點數分配，然後選夥伴。夥伴確認後載入 `MainGame`。 |
| `MainGame` | `Assets/Scenes/MainGame.unity` | 共用整合場景。保持薄 — 只放 Prefab。改動要協調。 |
| `BoardTest` | `Assets/Scenes/BoardTest.unity` | Dev B 棋盤試玩。可在 `feature/board` 上安心改。 |
| `RuneTest` | `Assets/Scenes/RuneTest.unity` | 符石／對話試玩。可在 `feature/runes` 上安心改。 |

完整循環從 `TitleScreen` 玩。跳過選單就 Play `CharacterSetup`。跳過選單與開局設定就 Play `MainGame`（棋盤；若沒確認過屬性，擲符石退回 `quest.statThreshold`）。棋盤在 `BoardTest` 玩，符石在 `RuneTest` 玩。把面板接進 `MainGame` 只在整合切片時做（獨立 PR／當週負責場景整合的人）。

`TitleScreen`、`CharacterSetup` 與 `MainGame` 是正式產品場景（Build Settings 這個順序）。功能測試場景**不要**加進 Build Settings，除非已變成正式產品場景。

---

## 資料夾

```
Assets/_Project/
  Core/              GameEvents、bootstrap、共用 enum
  Board/             BoardPanel、線、格子、放置
  Trials/            HourglassPanel、CoinTraysPanel、硬幣規則
  Runes/             DialoguePopup、符石邏輯
  Characters/        PlayerPiece、CharacterZone、好感、點數分配
  Narrative/         ScrollNarrator、結局
  UI/Controls/       ChoiceButton 等可重用元件
  Data/              ScriptableObject 資源 (.asset)
```

---

## Prefab

| Prefab 名稱 | 路徑（在 `_Project` 下） | 動態生成？ |
|---|---|---|
| `TitleScreen` | `UI/Prefabs/TitleScreen.prefab` | 否 — `TitleScreen` 場景裡一個實例 |
| `BoardPanel` | `Board/Prefabs/BoardPanel.prefab` | 否 — 一個實例 |
| `LaneTrack` | `Board/Prefabs/LaneTrack.prefab` | Demo 內 3 個 |
| `QuestSlot` | `Board/Prefabs/QuestSlot.prefab` | 每格一個 |
| `PlayerPiece` | `Characters/Prefabs/PlayerPiece.prefab` | 否 — 一個實例 |
| `CharacterZone` | `Characters/Prefabs/CharacterZone.prefab` | 否 |
| `PointBuyPanel` | `Characters/Prefabs/PointBuyPanel.prefab` | 否 — `CharacterSetup` 場景裡一個實例 |
| `CompanionPickPanel` | `Characters/Prefabs/CompanionPickPanel.prefab` | 否 — `CharacterSetup` 場景裡一個實例 |
| `CompanionCard` | `UI/Controls/CompanionCard.prefab` | 是 — 每位開局同伴一張 |
| `StatRow` | `UI/Controls/StatRow.prefab` | 是 — 每項屬性一列 |
| `CoinTraysPanel` | `Trials/Prefabs/CoinTraysPanel.prefab` | 否 |
| `TrialCoin` | `Trials/Prefabs/TrialCoin.prefab` | 是 |
| `HourglassPanel` | `Trials/Prefabs/HourglassPanel.prefab` | 否 |
| `DialoguePopup` | `Runes/Prefabs/DialoguePopup.prefab` | 否 |
| `ChoiceButton` | `UI/Controls/ChoiceButton.prefab` | 是 |
| `ScrollNarrator` | `Narrative/Prefabs/ScrollNarrator.prefab` | 否 |
| `ChatLog` | `Narrative/Prefabs/ChatLog.prefab` | 否 |
| `ScrollEntry` | `UI/Controls/ScrollEntry.prefab` | 是 |

**不要** 建 `PlayButton.prefab`、`ConfirmButton.prefab`。確認按鈕放在 `BoardPanel`、`PointBuyPanel` 或 `CompanionPickPanel` 裡。

---

## C# 型別（命名空間）

| 命名空間 | 範例 |
|---|---|
| `Reise.Core` | `GameEvents`、`StatType`、`StatBlock`、`AffinityLevel` |
| `Reise.Board` | `BoardController`、`QuestSlotView`、`LaneTrackView` |
| `Reise.Trials` | `TurnController`、`CoinTrayController`、`HourglassView` |
| `Reise.Runes` | `RuneThrowController`、`DialoguePopupView` |
| `Reise.Characters` | `PlayerPieceView`、`AffinitySystem`、`PointBuy`、`PointBuyView`、`PointBuyController`、`PlayerStats`、`PlayerStatMemory`、`StatRowView`、`CompanionRoster`、`CompanionInfo`、`CompanionPick`、`CompanionPickView`、`CompanionPickController`、`CompanionCardView`、`CompanionMemory` |
| `Reise.Narrative` | `ScrollNarratorView`、`ScrollNarratorController`、`ChatLogView`、`ChatLogController`、`ScrollEntryView`、`EndingEvaluator` |
| `Reise.UI` | `TitleScreenView` |
| `Reise.Data` | `LaneDefinition`、`QuestDefinition`…（ScriptableObject） |

一個公開型別一個檔。檔名 = 型別名。

---

## ScriptableObject 型別

| 型別 | 資源檔命名 | 範例 |
|---|---|---|
| `LaneDefinition` | `Lane_<laneId>.asset` | `Lane_player.asset` |
| `QuestDefinition` | `Quest_<questId>.asset` | `Quest_player_crown_trial.asset` — `narrationText` 是確認後的彈窗旁白；`previewText` 是點格子時 ChatLog 的說明 |
| `CoinDefinition` | `Coin_<coinId>.asset` | `Coin_crown.asset` |
| `CharacterDefinition` | `Character_<characterId>.asset` | `Character_dongri.asset` |
| `StoneResultDefinition` | `StoneResult_<index>.asset` | `StoneResult_01.asset` |
| `EndingDefinition` | `Ending_<endingId>.asset` | `Ending_coronation.asset` |

全部放在 `Assets/_Project/Data/`。執行期狀態**不要**寫在這些 asset 上。

---

## Enum

### `StatType`

`Attack`, `Stamina`, `Agility`, `Wisdom`, `Intelligence`

### `AffinityLevel`（隱藏段 — 對話用 enum，不用 raw int）

`Hostile`, `Stranger`, `Acquaintance`, `Neutral`, `Familiar`, `Close`, `Devotion`

### `CoinTray`

`Bone`, `Silver`, `Gold`

### `RuneElement`（符石 1–5）

`Slaughter`, `Dream`, `Attachment`, `Ecstasy`, `Bitterness`

### `StoneResult`（10 種組合結果）

`Eternity`, `Madness`, `Calamity`, `Ruin`, `Martyrdom`, `Obsession`, `Bliss`, `Downfall`, `Mercy`, `Redemption`

顯示名稱／假台詞放 asset；enum id 維持英文 PascalCase。

---

## Demo 內容 ID

ScriptableObject 上的 `laneId`、`questId` 等字串請用下表。

### 線（Demo 用 3／完整遊戲 10）

Demo 循環只用前 3 條。其餘 7 條已建好 `LaneDefinition` 資產（配色照公會對照），但沒有任務，等企劃補內容。

| `laneId` | 顯示 | 公會對照 |
|---|---|---|
| `player` | 玩家 | 俄佐立 Azorius |
| `dongri` | 冬日 | 歐佐夫 Orzhov |
| `lisi` | 黎斯 | 波洛斯 Boros |
| `yvelin` | 伊芙琳 | 俄佐立 Azorius |
| `kalia` | 卡利亞 | 俄佐立 Azorius |
| `frontier` | 邊際 | 古魯 Gruul |
| `lords` | 領主之國 | 瑟雷尼亞 Selesnya |
| `cabal` | 魔術集會 | 底密爾 Dimir |
| `alchemy` | 煉金學院 | 伊捷／析米克 Izzet/Simic |
| `blackmarket` | 黑市／酒館 | 拉鐸司／葛加理 Rakdos/Golgari |

### 任務（6）

| `questId` | `laneId` | 試煉？ | 備註 |
|---|---|---|---|
| `player_crown_trial` | `player` | 是 | 攻擊 ≥ 5，連 `coin_crown` |
| `player_meet_dongri` | `player` | 否 | 智慧 ≥ 3 |
| `dongri_break_curse` | `dongri` | 是 | 智力 ≥ 6，連 `coin_redemption` |
| `dongri_watch_moon` | `dongri` | 否 | — |
| `lisi_bandits` | `lisi` | 是 | 攻擊 ≥ 7，連 `coin_greed` |
| `lisi_sparring` | `lisi` | 否 | 敏捷 ≥ 4 |

### 硬幣（3）

| `coinId` | 顯示 |
|---|---|
| `crown` | 王權 |
| `greed` | 貪婪 |
| `redemption` | 救贖 |

進場順序＝上表順序。**Demo 銀盤容量 = 2**（`CoinTrays.DemoSilverCapacity`）：第 3 枚硬幣要進場時 `TrialOverflowGameOver`。完整遊戲為 3。

### 角色（線上 NPC）

| `characterId` | 起始好感 | `AffinityLevel` |
|---|---|---|
| `dongri` | 40 | Neutral |
| `lisi` | 40 | Neutral |
| `yvelin` | 60 | Familiar |
| `kalia` | 20 | Acquaintance |
| `masked_demon` | 0 | Stranger |

### 同伴（10）

屬性寫在 `Character_<id>.asset`。開局從五位 `availableAtStart` **選 1**。沒選到的之後還會遇見 — 不是互斥分歧。

| `characterId` | 顯示名 | 開局可選 | STR | CON | DEX | WIS | INT |
|---|---|---|---|---|---|---|---|
| `reia` | 蕾雅 | 是 | 2 | 3 | 3 | 7 | 5 |
| `astrope` | 阿斯特羅佩 | 是 | 3 | 4 | 6 | 3 | 4 |
| `valeria` | 瓦萊麗亞 | 是 | 7 | 6 | 4 | 2 | 1 |
| `daphne` | 達芙妮 | 是 | 1 | 2 | 4 | 6 | 7 |
| `hephaestus` | 海菲斯特 | 是 | 6 | 7 | 3 | 1 | 3 |
| `claire` | 克萊兒 | 否 | 1 | 1 | 3 | 7 | 8 |
| `ferrier` | 斐利埃 | 否 | 2 | 2 | 6 | 3 | 7 |
| `vianceir` | 維安賽希爾 | 否 | 2 | 3 | 3 | 6 | 6 |
| `lan` | 藍 | 否 | 2 | 2 | 2 | 6 | 8 |
| `ignis` | 伊格尼斯 | 否 | 8 | 6 | 3 | 1 | 2 |

### 結局（2）

| `endingId` | 觸發（摘要） |
|---|---|
| `coronation` | 金盤有 `coin_crown` + 善良陣營 |
| `collapse` | 銀盤溢出 Game Over |

---

## 事件（`Reise.Core.GameEvents`）

放在 `Core/GameEvents.cs` 的 static 事件或小型 bus。**括號為 payload 型別。**

### 棋盤（Dev B 觸發）

| 事件 | 時機 | Payload |
|---|---|---|
| `QuestSlotSelected` | 點格子 | `questId` |
| `QuestConfirmed` | 確認放置 | `questId` |
| `PieceMoveStarted` | 棋子移向格子 | `questId` |
| `PieceMoveFinished` | 棋子回到原位 | `questId` |

### 試煉／時間（Dev A 觸發）

| 事件 | 時機 | Payload |
|---|---|---|
| `TurnAdvanced` | 回合結束 | `turnNumber` |
| `HourglassTicked` | 沙漏 −1 | `turnsUntilCoin` |
| `TrialCoinEnteredPlay` | 骨盤 → 銀盤 | `coinId` |
| `TrialCompleted` | 銀盤 → 金盤 | `coinId` |
| `TrialOverflowGameOver` | 第 4 枚要進已滿的銀盤 | — |

### 開局設定

| 事件 | 時機 | Payload |
|---|---|---|
| `PointBuyConfirmed` | 玩家鎖定 20 點分配 | `StatBlock` |
| `CompanionPicked` | 玩家鎖定開局同伴 | `characterId` |

### 好感／陣營（Dev A 觸發）

| 事件 | 時機 | Payload |
|---|---|---|
| `AffinityChanged` | 某角色好感變動 | `characterId`, `value`, `AffinityLevel` |
| `AlignmentChanged` | 星盤位移 | `x`, `y` |

**星盤正負號（已定，照 `StoneResult_*.asset` 的實際資料）：**

| 軸 | 正 | 負 |
|---|---|---|
| X | **善良** | 邪惡 |
| Y | **秩序** | 混沌 |

⚠️ 這跟 `gameplay-outline` 那張 ASCII 圖的左右相反（圖上天使在左）。**以本表為準**，填新資料前先看這裡。

### 符石／敘事（負責該切片的人觸發）

| 事件 | 時機 | Payload |
|---|---|---|
| `RuneThrowStarted` | 任務要屬性判定 | `questId`, `StatType`, `statValue` |
| `RuneThrowFinished` | 不重複結果已知 | `questId`, `IReadOnlyList<StoneResult>` |
| `DialogueChoicePicked` | 玩家選台詞 | `questId`, `StoneResult` |
| `ScrollNarrationStarted` | 旁白彈窗展開 | `questId` |
| `ScrollNarrationFinished` | 旁白彈窗收起 | `questId` |
| `EndingTriggered` | 遊戲結束 | `endingId` |

### 規則 → 畫面

View **訂閱**；不要改托盤／回合／好感狀態。各功能資料夾的 Controller／Service 在狀態變更後 **觸發** 事件。

---

## 輸入（Demo 預設）

- **開始遊戲：** `TitleScreen` 的開始遊戲會載入 `CharacterSetup`
- **選任務：** 點 `QuestSlot` — `ChatLog` 顯示該任務的 `previewText`
- **確認移動：** `BoardPanel` 內的 Confirm 按鈕（不是獨立 Prefab）
- **分配開局點數：** 每列 `StatRow` 的 `+` / `−`；剩餘 0 時按 `PointBuyPanel` 裡的確認（進入選夥伴）
- **選開局同伴：** 點 `CompanionCard`；按 `CompanionPickPanel` 裡的確認（載入 `MainGame`）
- **推進旁白：** 點 `ScrollNarrator` 彈窗（跳過打字機，或繼續）
- 拖放：Demo v1 **不做**，除非兩人都同意並更新本檔

---

## 修改本檔

新增 Prefab、事件、enum 或 demo id → 合併程式前 PR 更新 **英文與繁中** 兩份 `shared-names`。
