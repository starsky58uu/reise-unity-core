# Shared names — Reise demo

[繁體中文](shared-names.zh-Hant.md)

**Contract for both programmers and all AI tools.** Use these exact strings in code, prefabs, assets, branches, and events. If you need a new name, add it here in a PR before using it.

Gameplay context: [`gameplay-outline.md`](gameplay-outline.md).

---

## Git branches

| Pattern | Example | Owner |
|---|---|---|
| `feature/board` | Board, lanes, slots, piece | Dev B |
| `feature/trials` | Turn, hourglass, coin trays | Dev A |
| `feature/runes` | Rune throw, dialogue popup | Either |
| `feature/narrative` | Scroll, endings | Either |
| `feature/characters` | Point buy, piece, affinity | Either |
| `feature/title` | Title screen scene | Either |
| `feature/character-setup` | CharacterSetup scene (point buy) | Either |
| `feature/companion-pick` | Starting companion pick on CharacterSetup | Either |
| `feature/quest-preview` | Quest slot click shows description in ChatLog | Either |

Never `dev-willy` / long-lived personal branches.

---

## Scenes

| Scene asset | Path | Purpose |
|---|---|---|
| `TitleScreen` | `Assets/Scenes/TitleScreen.unity` | Start menu. New Game loads `CharacterSetup`. |
| `CharacterSetup` | `Assets/Scenes/CharacterSetup.unity` | Point buy, then companion pick. Companion confirm loads `MainGame`. |
| `MainGame` | `Assets/Scenes/MainGame.unity` | Shared integration scene. Thin — prefab instances only. Coordinate edits. |
| `BoardTest` | `Assets/Scenes/BoardTest.unity` | Dev B board playtest. Safe to change on `feature/board`. |
| `RuneTest` | `Assets/Scenes/RuneTest.unity` | Rune / dialogue playtest. Safe on `feature/runes`. |

Play the full loop from `TitleScreen`. Skip the menu by playing `CharacterSetup`. Skip menu and setup by playing `MainGame` (board; throws fall back to `quest.statThreshold` if stats were never confirmed; companion pick is ignored until a piece is spawned). Play board work in `BoardTest`, runes in `RuneTest`. Wire panels into `MainGame` only when integrating slices (separate PR / owned by whoever does scene integration that week).

`TitleScreen`, `CharacterSetup`, and `MainGame` are product scenes (Build Settings, that order). Do **not** add feature test scenes to Build Settings until they become real product scenes.

---

## Folders

```
Assets/_Project/
  Core/              GameEvents, bootstrap, shared enums
  Board/             BoardPanel, lanes, slots, placement
  Trials/            HourglassPanel, CoinTraysPanel, coin rules
  Runes/             DialoguePopup, rune logic
  Characters/        PlayerPiece, CharacterZone, affinity, point buy
  Narrative/         ScrollNarrator, endings
  UI/Controls/       ChoiceButton and other reused widgets
  Data/              ScriptableObject assets (.asset)
```

---

## Prefabs

| Prefab name | Path (under `_Project`) | Spawns? |
|---|---|---|
| `TitleScreen` | `UI/Prefabs/TitleScreen.prefab` | No — one instance in `TitleScreen` scene |
| `BoardPanel` | `Board/Prefabs/BoardPanel.prefab` | No — one instance |
| `LaneTrack` | `Board/Prefabs/LaneTrack.prefab` | 3 in demo |
| `QuestSlot` | `Board/Prefabs/QuestSlot.prefab` | Per slot |
| `PlayerPiece` | `Characters/Prefabs/PlayerPiece.prefab` | No — one instance |
| `CharacterZone` | `Characters/Prefabs/CharacterZone.prefab` | No |
| `PointBuyPanel` | `Characters/Prefabs/PointBuyPanel.prefab` | No — one instance in `CharacterSetup` scene |
| `CompanionPickPanel` | `Characters/Prefabs/CompanionPickPanel.prefab` | No — one instance in `CharacterSetup` scene |
| `CompanionCard` | `UI/Controls/CompanionCard.prefab` | Yes — one per starting companion |
| `StatRow` | `UI/Controls/StatRow.prefab` | Yes — one per stat |
| `CoinTraysPanel` | `Trials/Prefabs/CoinTraysPanel.prefab` | No |
| `TrialCoin` | `Trials/Prefabs/TrialCoin.prefab` | Yes |
| `HourglassPanel` | `Trials/Prefabs/HourglassPanel.prefab` | No |
| `DialoguePopup` | `Runes/Prefabs/DialoguePopup.prefab` | No |
| `ChoiceButton` | `UI/Controls/ChoiceButton.prefab` | Yes |
| `ScrollNarrator` | `Narrative/Prefabs/ScrollNarrator.prefab` | No |
| `ChatLog` | `Narrative/Prefabs/ChatLog.prefab` | No |
| `ScrollEntry` | `UI/Controls/ScrollEntry.prefab` | Yes |

Do **not** create `PlayButton.prefab`, `ConfirmButton.prefab`, etc. Confirm lives inside `BoardPanel`, `PointBuyPanel`, or `CompanionPickPanel`.

---

## C# types (namespaces)

| Namespace | Examples |
|---|---|
| `Reise.Core` | `GameEvents`, `StatType`, `StatBlock`, `AffinityLevel` |
| `Reise.Board` | `BoardController`, `QuestSlotView`, `LaneTrackView` |
| `Reise.Trials` | `TurnController`, `CoinTrayController`, `HourglassView` |
| `Reise.Runes` | `RuneThrowController`, `DialoguePopupView` |
| `Reise.Characters` | `PlayerPieceView`, `AffinitySystem`, `PointBuy`, `PointBuyView`, `PointBuyController`, `PlayerStats`, `PlayerStatMemory`, `StatRowView`, `CompanionRoster`, `CompanionInfo`, `CompanionPick`, `CompanionPickView`, `CompanionPickController`, `CompanionCardView`, `CompanionMemory` |
| `Reise.Narrative` | `ScrollNarratorView`, `ScrollNarratorController`, `ChatLogView`, `ChatLogController`, `ScrollEntryView`, `EndingEvaluator` |
| `Reise.UI` | `TitleScreenView` |
| `Reise.Data` | `LaneDefinition`, `QuestDefinition`, … (ScriptableObjects) |

One public type per file. File name = type name.

---

## ScriptableObject types

| Type | Asset file pattern | Example asset |
|---|---|---|
| `LaneDefinition` | `Lane_<laneId>.asset` | `Lane_player.asset` |
| `QuestDefinition` | `Quest_<questId>.asset` | `Quest_player_crown_trial.asset` — `narrationText` is the overlay after confirm; `previewText` is the ChatLog description on click |
| `CoinDefinition` | `Coin_<coinId>.asset` | `Coin_crown.asset` |
| `CharacterDefinition` | `Character_<characterId>.asset` | `Character_dongri.asset` |
| `StoneResultDefinition` | `StoneResult_<index>.asset` | `StoneResult_01.asset` |
| `EndingDefinition` | `Ending_<endingId>.asset` | `Ending_coronation.asset` |

All under `Assets/_Project/Data/`. Runtime state does **not** live on these assets.

---

## Enums

### `StatType`

`Attack`, `Stamina`, `Agility`, `Wisdom`, `Intelligence`

### `AffinityLevel` (hidden bands — use enum in dialogue, not raw int)

`Hostile`, `Stranger`, `Acquaintance`, `Neutral`, `Familiar`, `Close`, `Devotion`

### `CoinTray`

`Bone`, `Silver`, `Gold`

### `RuneElement` (stones 1–5)

`Slaughter`, `Dream`, `Attachment`, `Ecstasy`, `Bitterness`

### `StoneResult` (10 combo outcomes)

`Eternity`, `Madness`, `Calamity`, `Ruin`, `Martyrdom`, `Obsession`, `Bliss`, `Downfall`, `Mercy`, `Redemption`

Display names / fake dialogue stay in assets; enum ids stay English PascalCase.

---

## Demo content IDs

Use these `string` ids on ScriptableObjects (`laneId`, `questId`, etc.).

### Lanes (Demo uses 3 / full game uses 10)

The demo loop only uses the first 3. The other 7 have `LaneDefinition` assets already (tinted per guild analog) but no quests yet — waiting on the designer.

| `laneId` | Display | Guild analog |
|---|---|---|
| `player` | Player | Azorius |
| `dongri` | Dongri | Orzhov |
| `lisi` | Lisi | Boros |
| `yvelin` | Yvelin | Azorius |
| `kalia` | Kalia | Azorius |
| `frontier` | Frontier | Gruul |
| `lords` | Lords | Selesnya |
| `cabal` | Magicians' cabal | Dimir |
| `alchemy` | Alchemy college | Izzet/Simic |
| `blackmarket` | Black market / tavern | Rakdos/Golgari |

### Quests (6)

| `questId` | `laneId` | Trial? | Notes |
|---|---|---|---|
| `player_crown_trial` | `player` | yes | Attack ≥ 5, links `coin_crown` |
| `player_meet_dongri` | `player` | no | Wisdom ≥ 3 |
| `dongri_break_curse` | `dongri` | yes | Intelligence ≥ 6, links `coin_redemption` |
| `dongri_watch_moon` | `dongri` | no | — |
| `lisi_bandits` | `lisi` | yes | Attack ≥ 7, links `coin_greed` |
| `lisi_sparring` | `lisi` | no | Agility ≥ 4 |

### Coins (3)

| `coinId` | Display |
|---|---|
| `crown` | Crown |
| `greed` | Greed |
| `redemption` | Redemption |

Coins enter play in the order above. **Demo silver tray capacity = 2** (`CoinTrays.DemoSilverCapacity`): the third coin arriving raises `TrialOverflowGameOver`. The full game uses 3.

### Characters (lane NPCs)

| `characterId` | Start affinity (int) | `AffinityLevel` |
|---|---|---|
| `dongri` | 40 | Neutral |
| `lisi` | 40 | Neutral |
| `yvelin` | 60 | Familiar |
| `kalia` | 20 | Acquaintance |
| `masked_demon` | 0 | Stranger |

### Companions (10)

Stats live on `Character_<id>.asset`. Starting pick is **1 of the five** `availableAtStart` rows. Skipped companions still appear later — the pick is not an exclusive branch.

| `characterId` | Display | Available at start | STR | CON | DEX | WIS | INT |
|---|---|---|---|---|---|---|---|
| `reia` | 蕾雅 | yes | 2 | 3 | 3 | 7 | 5 |
| `astrope` | 阿斯特羅佩 | yes | 3 | 4 | 6 | 3 | 4 |
| `valeria` | 瓦萊麗亞 | yes | 7 | 6 | 4 | 2 | 1 |
| `daphne` | 達芙妮 | yes | 1 | 2 | 4 | 6 | 7 |
| `hephaestus` | 海菲斯特 | yes | 6 | 7 | 3 | 1 | 3 |
| `claire` | 克萊兒 | no | 1 | 1 | 3 | 7 | 8 |
| `ferrier` | 斐利埃 | no | 2 | 2 | 6 | 3 | 7 |
| `vianceir` | 維安賽希爾 | no | 2 | 3 | 3 | 6 | 6 |
| `lan` | 藍 | no | 2 | 2 | 2 | 6 | 8 |
| `ignis` | 伊格尼斯 | no | 8 | 6 | 3 | 1 | 2 |

### Endings (2)

| `endingId` | Trigger (summary) |
|---|---|
| `coronation` | Gold tray has `coin_crown` + alignment good |
| `collapse` | Silver overflow game over |

---

## Events (`Reise.Core.GameEvents`)

Static C# events or a small bus in `Core/GameEvents.cs`. **Payload types in parentheses.**

### Board (Dev B raises)

| Event | When | Payload |
|---|---|---|
| `QuestSlotSelected` | Player clicks a slot | `questId` |
| `QuestConfirmed` | Player confirms placement | `questId` |
| `PieceMoveStarted` | Piece anim toward slot | `questId` |
| `PieceMoveFinished` | Piece back at rest | `questId` |

### Trials (Dev A raises)

| Event | When | Payload |
|---|---|---|
| `TurnAdvanced` | After a turn completes | `turnNumber` |
| `HourglassTicked` | Sand countdown −1 | `turnsUntilCoin` |
| `TrialCoinEnteredPlay` | Bone → silver | `coinId` |
| `TrialCompleted` | Silver → gold | `coinId` |
| `TrialOverflowGameOver` | 4th coin would enter full silver | — |

### Character setup

| Event | When | Payload |
|---|---|---|
| `PointBuyConfirmed` | Player locks the 20-point spend | `StatBlock` |
| `CompanionPicked` | Player locks the starting companion | `characterId` |

### Affinity / alignment (Dev A raises)

| Event | When | Payload |
|---|---|---|
| `AffinityChanged` | A character's affinity moves | `characterId`, `value`, `AffinityLevel` |
| `AlignmentChanged` | Star chart shifts | `x`, `y` |

**Star chart signs (settled, taken from the actual `StoneResult_*.asset` data):**

| Axis | Positive | Negative |
|---|---|---|
| X | **Good** | Evil |
| Y | **Order** | Chaos |

⚠️ This is mirrored horizontally versus the ASCII chart in `gameplay-outline` (which draws the angel on the left). **This table wins** — check it before authoring new alignment data.

### Runes / narrative (whoever owns slice)

| Event | When | Payload |
|---|---|---|
| `RuneThrowStarted` | Quest needs stat check | `questId`, `StatType`, `statValue` |
| `RuneThrowFinished` | Unique results known | `questId`, `IReadOnlyList<StoneResult>` |
| `DialogueChoicePicked` | Player picks a line | `questId`, `StoneResult` |
| `ScrollNarrationStarted` | Overlay narrator opens | `questId` |
| `ScrollNarrationFinished` | Overlay narrator closes | `questId` |
| `EndingTriggered` | Game ends | `endingId` |

### Rules → presentation

Views **subscribe**; they do not mutate tray/turn/affinity state. Controllers/services in each feature folder **raise** events after state changes.

---

## Input (demo default)

- **New game:** 開始遊戲 on `TitleScreen` loads `CharacterSetup`
- **Select quest:** click `QuestSlot` — `ChatLog` shows that quest's `previewText`
- **Confirm move:** `Confirm` button inside `BoardPanel` (not a separate prefab)
- **Spend starting points:** `+` / `−` on each `StatRow`; `Confirm` inside `PointBuyPanel` when remaining is 0 (opens companion pick)
- **Pick starting companion:** click a `CompanionCard`; `Confirm` inside `CompanionPickPanel` (loads `MainGame`)
- **Advance narrator:** click the `ScrollNarrator` overlay (skip typewriter, or continue)
- Drag-and-drop: **not** in demo v1 unless both devs agree here first

---

## Changing this file

Any new prefab, event, enum value, or demo id → PR that updates **both** `shared-names.md` and `shared-names.zh-Hant.md` before the code merges.
