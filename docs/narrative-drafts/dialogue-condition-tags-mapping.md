# 試算表欄位 → 程式對映說明

對象：[dialogue-condition-tags-example.xlsx](dialogue-condition-tags-example.xlsx) 填完之後，要轉成 Unity 資料的人（Dev A／Bee）。

一句話先講結論：**「語氣變體」跟「鎖定」這兩組欄位，目前專案裡還是沒有對應的執行邏輯**，要新寫程式才會動。但「預設台詞可以依任務換一份」這件事，**2026-11-07 已經接起來了**——下面先說更新後的現狀，再逐欄對映。

## 先說現狀（已更新）

- ~~RuneThrowController 用一個全域字典，不分任務都講同一句~~ —— **已改掉**。現在 `RuneThrowController` 多了一個 `quests` 欄位（Inspector 裡要把 `Quest_*.asset` 拖進去，見文末「讓它在遊戲裡生效」），查詢改成「先找這個任務的 `dialogueGroupId` 有沒有專屬那一份，沒有才退回全域預設」，邏輯在 `ResolveDefinition()`。
- `StoneResultDefinition` 新增了 `dialogueGroupId` 欄位（留空＝全域預設，照今天的 10 份；填了＝只有同一個 `dialogueGroupId` 的任務會用這份，蓋過全域）。
- 新增一支匯入工具：選單 **Reise → Runes → Import Dialogue CSV**（[ReiseDialogueCsvImporter.cs](../../Assets/_Project/Editor/ReiseDialogueCsvImporter.cs)），讀 CSV 自動建立/更新 `StoneResultDefinition` 資產，不用在 Inspector 一欄一欄手填。CSV 欄位、範例見 [stone-result-import-template.csv](stone-result-import-template.csv)。
- 語氣變體（依種族/好感/陣營換句話）、鎖定（條件不符就不出現這個選項）——**這兩個還是沒做**，維持原本的結論：等企劃填出夠多真內容，覺得真的常用再回來做。

所以現在試算表的「任務／幕」＋「預設台詞」兩欄已經是**真的能用**的欄位；「語氣變體」「鎖定」兩組還是草稿階段。

## 逐欄對映

| 試算表欄位 | 對到的程式 | 現況 |
|---|---|---|
| 節點代號 | 不對應現有欄位；轉檔時自己取的 key | 新的，不要塞進 `StoneResult` enum（那 10 個名字已定案） |
| 任務／幕 | `QuestDefinition.questId` → `StoneResultDefinition.dialogueGroupId` | **已有且能用**：CSV 的 `questId` 欄填了，就只有這個任務用這份文字 |
| 說話的人 | `CharacterDefinition.characterId` / `displayName`；寫「（玩家選項）」＝那是玩家講的那句 | 已有 |
| 預設台詞 | `StoneResultDefinition.dialogueText` | **已有且能用**，CSV 匯入工具直接寫這欄 |
| 語氣變體條件／台詞 | 現有結構沒有「依條件換句話」的欄位，見下面「怎麼補」 | **新的，還沒做** |
| 鎖定條件／備註 | 現有程式沒有「不顯示這個選項」的概念，見下面「怎麼補」 | **新的，還沒做** |
| 選了之後的效果 | `StoneResultDefinition.alignmentDelta`（Vector2）＋ `affinityCharacterId`／`affinityDelta` | 已有且能用，CSV 匯入工具也會寫這幾欄；但**一句話只能影響一個好感對象＋一組陣營位移**，效果欄寫更多東西時轉檔要拆 |
| 下一步 | 目前資料是「一個任務一次判定」的平的結構，沒有鏈式「接下一句」欄位 | 不在這次範圍，規模更大，見文末 |

## 條件欄最後會讀到哪裡

語氣變體條件／鎖定條件兩欄，寫的雖然是白話，但轉成程式後都是讀同一批東西：

- **種族** → `CharacterDefinition.race`（純字串，例如 `"龍人"`——照 `Character_ignis.asset` 現有值，不是範例表上寫的「龍人族」；這種字要跟企劃核對清楚，打錯字就比對不到，不會報錯，只會悄悄失效）
- **好感 ≥ 某等級** → `AffinitySystem.TrackFor(characterId).Level`（[AffinitySystem.cs:63](../../Assets/_Project/Characters/AffinitySystem.cs)），拿 `AffinityLevel` enum 比大小
- **陣營象限／陣營善惡值** → `AlignmentTrack.Current.Quadrant` 或 `.Current.X`（[AlignmentTrack.cs](../../Assets/_Project/Narrative/Rules/AlignmentTrack.cs)）
- **數值門檻（如「智力 < 6」）** → 派同伴去：`CharacterDefinition.intelligence`；玩家自己去：`PlayerStats.Get(StatType.Intelligence)`（[PlayerStats.cs:16](../../Assets/_Project/Characters/PlayerStats.cs)）

**還沒有答案、要先問企劃的事**：玩家自己被派出去時，種族要讀哪裡？專案裡**沒有任何欄位記錄玩家的種族**（`CharacterDefinition.race` 只有同伴在用）。如果企劃要的條件包含「玩家本人種族」，得先決定這個值從哪來，不是我能自己假設的。

## 怎麼補「語氣變體」跟「鎖定」

兩個都會動到同一個地方：[DialoguePopupView.cs:107](../../Assets/_Project/Runes/DialoguePopupView.cs) 那個 `foreach (var result in results)`，現在是每個擲出來的結果都無條件生一顆按鈕、無條件顯示 `definition.dialogueText`。

- **鎖定**：在這個迴圈前面加一道篩選，依條件把某些 `StoneResult` 從 `results` 剔除，再往下生按鈕。
- **語氣變體**：讓 `dialogueText` 的決定不再是直接讀欄位，而是「先看條件符不符合，符合就換一句」。資料面要幫 `StoneResultDefinition` 加類似 `DialogueVariant[]`（條件＋替代文字）的欄位，查詢邏輯比照新加的 `RuneThrowController.ResolveDefinition()`（現在是「有沒有這個任務的專屬版本」，以後要擴充成「有沒有符合條件的變體」）。

## 讓「任務專屬台詞」在遊戲裡真的生效（Unity 裡要做的一步）

程式改完了，但還有一步**只能在 Unity Editor 裡做**，我沒辦法幫你點：

1. 打開 `MainGame.unity`（或 `RuneTest.unity`，看你在哪個場景測）。
2. 找到掛 `RuneThrowController` 的物件，Inspector 現在多了一欄 **Quests**（陣列）。
3. 把用得到的 `Quest_*.asset`（例如 `Quest_dongri_break_curse`）拖進那個陣列。

**沒拖之前完全不會壞**——`quests` 留空時，查詢永遠退回全域預設，跟改之前一模一樣。拖了之後，CSV 裡有填 `questId` 的那幾句才會真的在對應任務跑出來。

## 怎麼用匯入工具

1. 企劃／你在 [dialogue-condition-tags-example.xlsx](dialogue-condition-tags-example.xlsx) 或任何試算表寫台詞。
2. 整理成 [stone-result-import-template.csv](stone-result-import-template.csv) 那 8 欄的格式（`questId` 留空＝改全域預設；填了＝只有那個任務用）。存成 CSV 時選 **UTF-8**（Google Sheets 的「下載→逗號分隔值」本來就是 UTF-8；Excel 要選「CSV UTF-8」那個選項，不要選一般「CSV」，不然中文字會亂碼）。
3. Unity 選單 **Reise → Runes → Import Dialogue CSV**，選那個 CSV 檔，Console 會印出新增/更新幾份。

## 建議的下一步（不是現在就要做）

1. 語氣變體、鎖定這兩欄還是先讓企劃填**真的**任務內容觀察用量，用得少就手動寫死幾個 `if` 就夠。
2. 真的常用再回來決定資料結構要怎麼擴充，到時候我可以幫忙改 `StoneResultDefinition` / `DialoguePopupView` / `RuneThrowController`。
3. 玩家種族那個缺口，先問企劃這個條件會不會用在玩家本人身上。
4. 「下一步／接到哪個節點」那欄要認真做，八成會變成跟企劃講的「12 幕路線分歧」TBD 同一個題目，規模比這次大，建議分開處理，不要跟語氣/鎖定這個小題目綁在一起做。
