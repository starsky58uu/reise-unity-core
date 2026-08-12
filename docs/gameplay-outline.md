# Reise — Gameplay Outline

[繁體中文](gameplay-outline.zh-Hant.md)

Working design for the Unity demo. Pitch source: [this video](https://www.youtube.com/watch?v=EzwodQILR18).

**Team:** two programmers + one designer. Art comes later.  
**This doc:** what the game is, what the demo must prove, how we split Unity work.  
**Not this doc:** clone/setup (see the [README](../README.md)).

Open questions are marked **TBD**. Do not treat TBD as decided.

---

## Pitch

A narrative strategy RPG on a physical board. You have **140 turns** to pass succession trials, chase story, and land an ending.

Three systems carry the fantasy:

1. **Trial coins** — time pressure you can see (bone / silver / gold trays).
2. **Fate runes** — attribute checks become a draw of 3-from-5 stones, unlocking dialogue.
3. **Star chart** — every choice slides you on a good/evil × order/chaos map, which feeds endings.

The UI should feel like objects on a table, not a standard RPG HUD.

---

## Core loop (one turn)

1. Place your piece on a board slot (optionally with equipment cards).
2. Confirm. The piece “goes” and comes back.
3. The story scroll opens and narrates what happened.
4. If the quest needs a check: throw fate runes → pick an unlocked line.
5. Affinity and alignment update. Trial coins may move.
6. Hourglass ticks. Every 5 turns a new coin enters play.
7. If no ending triggered → next turn.

Demo success = this loop plays once with placeholder art and fake text.

---

## Story (needed for the demo)

Three generations of royalty. The player is Yvelin’s child.

```
Kalia (previous / highest monarch)
├── Yulian (king; assassinated on the frontier)
│    ├── Dongri (Winter)
│    └── Lisi
└── Yvelin
     └── Player
```

Yulian held the royal sword **Shengmian** (“生免”). After his death it returns to Kalia. She declares: **Dongri, Lisi, or the player** — whoever passes the trials takes the sword and the throne.

That is the only plot the demo needs. Opening cinematic (ruined chessboard, Kalia shot, the masked demon revealing Kalia’s face) is flavor for later; skip it in the first playable.

---

## Board — 8 lanes

The board is **8 tracks**. Each is a faction / resource in the empire. Designer’s Ravnica guild notes are **reference only**, not in-game text.

| Lane | Domain |
|---|---|
| Yvelin | Royalty / magic |
| Kalia | Royalty / army |
| Player | Royalty |
| Dongri | Church, merchants, bureaucracy |
| Lisi | Army, church, soldiers |
| Frontier | Barbarians, minorities, war |
| Lords | Vassals, economy, mines |
| Magicians’ cabal | Black magic, assassination, intel |

Related off-board locations (not extra lanes in the demo): alchemy college, black market / tavern.

Characters lean toward certain lanes (Lisi → weapons/armor, Dongri → cabal, investigating Yulian’s death → frontier). Some slots are **trials**, some are ordinary quests.

**Demo uses 3 lanes:** Player, Dongri, Lisi. Enough to choose between “my line / cousin A / cousin B.”

---

## Table UI (what the player sees)

These are **screens / objects**, not a pile of unrelated buttons.

| Object | Role |
|---|---|
| Board | 8 lanes, slots, pieces |
| Ebony box | Holds unused pieces and cards (can stay off-screen in demo) |
| Story scroll | After a quest: typewriter narration |
| Hourglass | Turn count; one full cycle = 5 turns |
| Bone tray | Coins not yet in play |
| Silver tray | Active trials (pressure) |
| Gold tray | Completed trials |
| Organ | BGM picker — **dropdown in demo**, fancy model later |

Start-menu angel (wounded, thorn halo, bound wrists, scroll-as-menu) is art, not demo scope.

---

## Systems

### Trial coins

- Every **5 turns**, one coin moves **bone → silver**.
- Finish that trial: **silver → gold**.
- **Fail:** silver already has 3, and a 4th would enter → game over.
- Full game: 28 coins, 140-turn cap. Demo: **3 coins**.

### Pieces and cards

A piece is the player character. Card shows portrait, identity, and five stats: **Attack, Stamina, Agility, Wisdom, Intelligence**.

- Equipment: **max 2** equipped.
- Stat blessings: **unlimited stack** (TBD whether that stays — it fights the fate-stone economy).
- Slot UI shows required stat and duration in turns.

### Fate runes (locked: scheme C)

Five stones: **Slaughter, Dream, Attachment, Ecstasy, Bitterness**. Draw 3 → one of 10 named results.

Throws = current stat (stat 7 → 7 draws). Each draw is independent (5 pick 3 again). **Show unique results only**; repeats play a “already have this” beat, then fade.

Unlocked results become dialogue lines. Some results can share a line. Missing combos stay hidden.

**Fate Stone** (rare, from trials): skip the random draw, open all 10 (or a hidden 11th — **TBD**).

**TBD — late-game dump:** unlimited stat stacking can open all 10 every time and make Fate Stones pointless. Pick one:

- A. Cap throws (e.g. 15)
- B. Fate Stone unlocks an 11th option (designer-leaning)
- C. Some lines require a high stat, not just the combo

### Affinity (locked)

Hidden 7-band meter. Dialogue and AI read a **level**, not a raw int. Tune bands in data, not in code.

| Level | Range | Behaviour |
|---|---|---|
| Hostile | < 0 | Attacks the player |
| Stranger | 0–19 | Cold |
| Acquaintance | 20–39 | Situational |
| Neutral | 40–59 | Helps or not based on what you did |
| Familiar | 60–79 | Helps if asked |
| Close | 80–99 | Helps unasked |
| Devotion | 100 | Extra acts, sacrifice, or possessiveness |

### Alignment (star chart)

Player starts at the origin. Each choice adds a **Vector2**: X = good ↔ evil, Y = order ↔ chaos.

```
        Stargazer (Order)
              ●
              │
 Angel ●── Player ──● Demon
 (Good)       │        (Evil)
              ●
            Dragon (Chaos)
```

Endings read the quadrant (and affinity, and key items). You do **not** have to play all 140 turns — throne, killing the demon, or redemption can end early.

---

## Demo content (minimum)

Placeholder art and fake copy. Real text after the loop works.

| Data | Count | Why |
|---|---|---|
| Lanes | 3 | Player, Dongri, Lisi |
| Quests | 6 | 1 trial + 1 social per lane |
| Coins | 3 | Crown, Greed, Redemption |
| Rune results | **all 10** | A missing combo is a hole, not a shortcut |
| Characters | 5 | Dongri, Lisi, Yvelin, Kalia, Masked Demon |
| Endings | 2 | Coronation (gold Crown + good) / Collapse (silver overflow) |

Suggested quests (all fake titles):

| Lane | Trial | Other |
|---|---|---|
| Player | Crown trial (Attack 5) | Meet Dongri (Wisdom 3) → affinity |
| Dongri | Break a curse (Intelligence 6) | Watch the moon → affinity |
| Lisi | Frontier bandits (Attack 7) | Sparring (Agility 4) → equipment |

Suggested starting affinity (must match the band table): Dongri/Lisi 40 (Neutral), Yvelin 60 (Familiar), Kalia 20 (Acquaintance), Demon 0 (Stranger).

---

## Demo acceptance

Playable when all of this works in one sitting:

1. See 3 lanes with slots and quest hints.
2. Drop the piece on a slot → see the requirement.
3. Confirm → piece moves (a fade is enough).
4. Scroll opens; rune UI appears if the quest checks a stat.
5. Stones throw `stat` times, duplicates collapse, N choices show.
6. Pick a line → affinity, alignment, and coins update.
7. Hourglass ticks; at 0 a new coin hits silver (via bone).
8. Ending check; if not met, next turn.

That is the pitch to the designer: “the machine runs.”

---

## How we build it in Unity

This is a **small-game demo**, not a framework. Prefer thin scenes, fat prefabs, ScriptableObjects for authored data, and plain C# for rules (rune combinations, tray fail condition, affinity bands).

### Scenes stay thin

`MainGame.unity` should mostly **place prefabs and wire references**. Do not build the whole HUD as loose objects in the scene — two people editing that scene will fight Git.

Skip additive scenes until `MainGame` actually hurts. One scene + prefabs is enough for the demo.

Opening cinematic (later): a VideoPlayer clip, then load `MainGame`. Demo: skip, or a 1-second placeholder. Do **not** video the hourglass, coins, scroll, piece moves, or rune throws — those follow game state.

### Prefab screens, not every button

Prefab a **whole panel** (or a control you spawn many times). Do not prefab the unique “Play” button inside a menu that only exists once.

| Prefab | Kind | Notes |
|---|---|---|
| `BoardPanel` | Screen | Lanes + slots. Owns layout. |
| `LaneTrack` | Reusable | 3–8 instances. Data from a Lane asset. |
| `QuestSlot` | Reusable | Spawned per slot. |
| `CoinTraysPanel` | Screen | Bone / silver / gold as one unit. |
| `TrialCoin` | Reusable | Spawned; color/icon from data. |
| `HourglassPanel` | Screen | Number + later animation. |
| `ScrollNarrator` | Screen | Typewriter + open/close. |
| `DialoguePopup` | Screen | Rune throw + choice list. |
| `ChoiceButton` | Reusable | Spawned from unique rune results. |
| `CharacterZone` | Screen | Piece + 2 equipment slots. |
| `PlayerPiece` | Entity | Even if only one exists. |

**Do not** make `PlayButton.prefab`, `ConfirmButton.prefab`, etc. unless the same control is reused or spawned. Nested prefabs are fine: `ChoiceButton` inside `DialoguePopup`.

Shared / dangerous to edit at the same time: `MainGame.unity`, Input Actions, URP settings, tags/layers. One open PR on those at a time.

### Suggested folders

```
Assets/_Project/
  Core/           bootstrap, events, shared types
  Board/
  Trials/         coins, hourglass
  Runes/
  Characters/     piece, affinity
  Narrative/      scroll, dialogue, endings
  UI/Controls/    ChoiceButton and other reused controls
  Data/           ScriptableObject assets
```

Feature folders beat “Scripts / Prefabs / Scenes” dumps. Assembly definitions can wait until compile times hurt.

### Who does what (two programmers)

Do **not** split as “A never touches scenes, B never writes logic.” That creates a bottleneck and a god scene. Split by **feature**, same as the prefabs:

| Slice | Typical owner | Includes |
|---|---|---|
| Turn + coins + hourglass | Dev A | Rules **and** `HourglassPanel` / `CoinTraysPanel` |
| Board + piece + slots | Dev B | Rules for placement **and** `BoardPanel` / `PlayerPiece` |
| Runes + dialogue popup | whoever is free | Combination table **and** `DialoguePopup` |
| Scroll + endings | leftover | After the loop exists |
| Scene integration | **rotate** | Dropping prefabs into `MainGame`, wiring refs |

Agree a small **event / interface list** before both code (examples: `TrialCoinEnteredPlay`, `QuestConfirmed`, `DialogueChoicePicked`). Presentation listens; it does not own the rules.

Feature branches, short PRs, rebase often. See the README.

### Data vs code

| Lives in ScriptableObjects | Lives in runtime state | Lives in the scene |
|---|---|---|
| Lane/quest/coin/character/ending definitions | Current turn, tray contents, affinities, alignment | Layout, cameras, which prefabs are placed |
| Rune combo → line + alignment delta | Which combos are unlocked this throw | — |

Do not put current HP-style state on the ScriptableObject asset. Do not invent Yarn Spinner, encrypted saves, or a tween package until the loop needs them. uGUI is already in the project; keep it.

---

## Out of demo scope

- Opening / ending cinematics
- Save / load (and turn rewind)
- Hydraulic organ model
- Final art, fonts, music variations
- All 8 lanes, 28 coins, full 140-turn campaign
- Fate Stone item (design it, ship later unless the designer needs it in the first playable)

---

## TBD (designer)

1. Fate Stone vs unlimited stat stacking (A / B / C above).
2. What “demo accepted” means on their side (one loop vs a short scripted scenario).
3. When the first real text pass arrives.
4. Confirm equipment = 2 slots, stat buffs = unlimited (already said; still confirm against item 1).

---

## Build order

1. Prefab the empty panels and drop them in a thin `MainGame` scene. Fake buttons that fire events.
2. Turn + coin rules with the three trays moving.
3. Board placement + one quest check.
4. Rune throw (scheme C) + spawned choice buttons.
5. Affinity + alignment hooks on those choices.
6. Two endings.
7. Designer plays it. Then real text, then art.
