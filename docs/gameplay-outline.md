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

## Setup (once, before the board)

Before the board appears, the player does two things — see [Character setup](#character-setup-point-buy--companion-pick).

1. **Spend points on base stats.**
2. **Pick a starting companion** (the ones you skip still show up later).

## Core loop (one turn)

1. **Click a lane** → the story scroll previews what is happening on that line right now.
2. Place your piece on the **bottom slot of that lane** (optionally with equipment cards). **Dispatch as many pieces as you have, or none at all.**
3. Confirm. Each dispatched piece animates **from the bottom of its lane to the top**.
4. The story scroll opens and narrates what happened on the way.
5. If the quest needs a check: throw fate runes → pick an unlocked line.
6. Affinity and alignment update. Trial coins may move.
7. Hourglass ticks. Every 5 turns a new coin enters play.
8. If no ending triggered → next turn.

Demo success = this loop plays once with placeholder art and fake text.

### Step 1: click a lane for the preview

Clicking **costs no turn** — it is a preview, and the player can check as many lanes as they like before deciding. The scroll describes the current state of that line so the player can judge whether it is worth sending someone. For example:

> The king is holding a festival here.
> Sending the princess would open a different set of quests.

The point is that **who you send changes what you meet**. Same lane, same turn, different character → a different quest set. So the preview should hint at *who suits this place*, not just report events.

> **Settled: the preview changes with the story**, not one fixed line per lane. The designer will supply the text.
>
> For code this means the preview **cannot live on `LaneDefinition`** (that is static data). It needs a separate "lane state → preview text" lookup driven by the current turn and story progress.

### Step 2: how many pieces you dispatch

**Settled: dispatch as many pieces as you have in hand, or none at all.**

| Case | Allowed |
|---|---|
| Only the player piece | ✔ |
| Player and companion each on a lane | ✔ |
| Every piece you hold, all dispatched | ✔ |
| Nothing dispatched, skip the turn | ✔ |

One piece occupies one lane.

**What dispatch costs: the quest ties the piece up.**

**Settled: some quests take several turns to return from, others return in one.** This is `QuestDefinition.duration`, and it means "**how many turns this quest occupies the piece**".

| duration | Meaning |
|---|---|
| 1 | Goes out this turn, available again next turn |
| 3 | That piece is out of your hand for the next 3 turns |

So "send as many as you hold" is not "mindlessly send everything, every turn":

- Send a piece on a duration-5 quest and you are down a piece for five turns.
- When pieces are scarce, **holding one back for a better quest next turn** is a real choice.
- That is what keeps "or none at all" a live option.

> **For code:** each piece needs runtime state for "turns still occupied". Pieces return on the `duration` countdown, not the moment the quest resolves.

> **TBD — when a long quest narrates is undecided.** For a duration-3 quest, do the scroll and runes play **on the turn you dispatch** (the piece is then merely "not back yet"), or **on turn 3 when it arrives**?
>
> This decides whether one turn can fire several scrolls and several rune checks at once — three pieces arriving in the same turn would mean three checks back to back. The designer must settle it before the turn flow can be written.

### Step 3: the piece travels bottom to top

Lanes are **vertical**. The piece starts on the bottom slot and travels up the lane to the top.

This replaces the older "the piece goes and comes back" wording. Movement is **one-way and visible** — the player can see which slots the piece passed.

---

## Story (needed for the demo)

The **Linxing Empire** is built from countless races, each with its own king and lands, all sworn to the **Stargazers** — who hold the strongest magical knowledge and constitution, foresee the future, speak with gods, and hold back the evil god.

Three generations of royalty. The player is Yvelin’s child.

```
Romulus (elder brother) ── Kalia (younger brother)
│                          │
│                          ├── Yulian (the ruler; assassinated on the frontier)
⋯ (three generations)      │    ├── Dongri (elder son)
│                          │    └── Lisi (younger son)
Reia                       └── Yvelin
                                └── Player
```

- **Romulus is the elder, Kalia the younger.** Romulus should have inherited the throne but was executed for reasons never made public, which is how the crown reached Kalia.
- **Yulian is the ruler**, Kalia’s son. **Dongri is the elder son, Lisi the younger.**

Yulian held the royal sword **Shenmian** (“深湎”). After his death it returns to Kalia, who declares: **Dongri, Lisi, or the player** — whoever passes the **28 trials** takes the sword and the throne.

Character stances (ruled by the designer):

| Character | Stance |
|---|---|
| Kalia | Master of mind manipulation and foresight. Once ended a Stargazer schism single-handed |
| Yulian | Mercy and justice; stabilised friction between the races. Master of the sword and of many races’ magic |
| Yvelin | Guarding the people is her duty. Proud but not arrogant; insists on rank and responsibility |
| **Dongri** (elder) | **Black magic.** Believes it can fight the evil god if used correctly |
| **Lisi** (younger) | **Alchemy.** Opposes sorcery; wants alchemy and philosophy made common |

That is the only plot the demo needs. Opening cinematic (ruined chessboard, Kalia shot, the masked demon revealing Kalia’s face) is flavor for later; skip it in the first playable.

### The truth underneath (needed for writing lines; not implemented in the demo)

From Reia’s story line. **This is the foundation for the later plot, not a demo system:**

- Stargazer magic is paid for by draining mortal lifespan and souls. The first Stargazers were exiled bodiless “holy spirits” who subdued and steered a soul-devouring evil god to win their power.
- **Soul binding:** if a Stargazer dies, countless subjects die with them, and the loose magic tears the land apart.
- **Romulus** split into two personalities — a raging conqueror and a restrained protector — while holding the evil god down. When that failed he begged Kalia to run him through and take the crown. The world read it as fratricide and usurpation.
- **System ceiling:** draining only the empire’s own people causes genetic decay and collapsing lifespans. Draining **barbarian souls** instead keeps the empire strong and lets it control its subjects’ memories. Kalia has carried that alone for decades.
- Yulian quietly steered his two sons toward replacements: **Dongri into black magic, Lisi into alchemy.**

This is why the **Frontier (barbarian)** lane is the moral core of the full game. The demo does not use it.

---

## Board — 10 lanes

The board is **10 tracks**. Each is a faction / resource in the empire. Designer’s Ravnica guild notes are **reference only**, not in-game text.

| # | Lane | Domain | Guild analog |
|---|---|---|---|
| 1 | Yvelin | Royalty / magic | Azorius |
| 2 | Kalia | Royalty / army | Azorius |
| 3 | Player | Royalty | Azorius |
| 4 | Dongri | Church, merchants, bureaucracy (**both good and chaotic**) | Orzhov |
| 5 | Lisi | Army, church, soldiers | Boros |
| 6 | Frontier | Barbarians, minorities, war | Gruul |
| 7 | Lords | Vassal states, economy, rice farming (**TBD — the designer's note reads 道做**), mines | Selesnya |
| 8 | Magicians’ cabal | Black magic, assassination, intel | Dimir |
| 9 | **Alchemy college** | Science, chemistry, mad mages, biological modification | Izzet / Simic |
| 10 | **Black market / tavern** | Mercenaries, murder, theft, body disposal, commoners | Rakdos / Golgari |

Lanes 9 and 10 were previously listed as off-board locations; **the designer promoted them to full lanes**.

Characters lean toward certain lanes (Lisi → weapons/armor, Dongri → cabal, investigating Yulian’s death → frontier). Some slots are **trials**, some are ordinary quests.

Reia carries Stargazer blood, so **any quest touching royal rites or special domains can be assigned to her**.

> This used to read "companion dispatch is not in the demo". **No longer true** — the designer ruled that a companion is a dispatchable piece, so dispatch is a core mechanic. See [Character setup](#character-setup-point-buy--companion-pick) for demo scope.

**Demo uses 3 lanes:** Player, Dongri, Lisi. Enough to choose between “my line / cousin A / cousin B.”

### Lane shape and interaction

Lanes are **vertical columns**, not horizontal bars. One lane is a stack of slots running bottom to top.

```
      ▲  end
      │
    ┌───┐
    │slot│   ← trial or ordinary quest
    ├───┤
    │slot│
    ├───┤
    │slot│
    └───┘
      ↑  the piece starts here
```

One turn on a lane, in order:

| Step | Player does | Screen |
|---|---|---|
| 1 | Click a lane | Scroll previews what is happening on that line (**costs no turn**) |
| 2 | Place the piece on the bottom slot | Slot shows required stat and duration |
| 3 | Press confirm | Piece animates **bottom → top** along the lane |
| 4 | — | Scroll narrates what happened on the way |
| 5 | Pick a line of dialogue | Rune throw → dialogue popup |

**Who you send changes what you meet.** Same lane, same turn, different character → a different quest set. That is what the lane preview needs to convey, not just a report of current events.

---

## Table UI (what the player sees)

These are **screens / objects**, not a pile of unrelated buttons.

| Object | Role |
|---|---|
| Board | 10 lanes, slots, pieces |
| Ebony box | Holds unused pieces and cards; attach equipment before departure (see [Ebony box](#ebony-box)) |
| Story scroll | Overlay typewriter after a quest (see [Story scroll](#story-scroll)) |
| Hourglass | Turn count; one full cycle = 5 turns |
| Bone tray | Coins not yet in play |
| Silver tray | Active trials (pressure) |
| Gold tray | Completed trials |
| Organ | BGM picker — **dropdown in demo**, fancy model later |

Start-menu angel (wounded, thorn halo, bound wrists, scroll-as-menu) is art, not demo scope.

---

## Systems

### Character setup (point buy + companion pick)

A one-time setup after starting the game and before the board appears. Once done, the core loop begins. **This initial spend cannot be redone**, though points grow with the story (see below).

#### 1. Spend points on base stats

Five stats. The designer's document uses English abbreviations; here is the mapping to our `StatType`:

| Designer | 中文 | `StatType` |
|---|---|---|
| STR | 攻擊 | `Attack` |
| CON | 體力 | `Stamina` |
| DEX | 敏捷 | `Agility` |
| WIS | 智慧 | `Wisdom` |
| INT | 智力 | `Intelligence` |

**Why this step decides the whole run**

Stats are not damage numbers — they are **how many rune throws you get**:

```
point spend → stat value → throws on that quest → how many lines you can say
```

So the point spread decides **what kind of talker you are**. A high-Attack character gets many options on Attack quests and only two or three on Intelligence quests, where the path narrows. It is the player's earliest and largest bet on the whole narrative.

**Settled: the player's starting total is 20**

Same budget as all ten companions (see the tables below), so the player and the companions start equally strong and differ only in shape.

**Points grow.** The player's total can rise as the story progresses — 20 is a **starting budget, not a lifetime cap**. Note for code: the total is **runtime state** and must not be baked into a ScriptableObject.

**TBD**

1. Per-stat floor and cap?
2. Can the player reset / respec?
3. Growth timing and size — +1 per completed trial? only at specific story beats?

**Code status**

`PointBuyPanel` lives in `CharacterSetup`. Confirm opens `CompanionPickPanel` on the same scene (five starting companions). Companion confirm loads `MainGame`. The player spends **20 points** (demo floor 0, no per-stat cap; Confirm unlocks when remaining is 0). Reset is allowed on the point-buy screen only. Confirmed values live in `PlayerStatMemory` and the pick in `CompanionMemory` so they survive the scene load; `PlayerStats` on MainGame Systems reads the spend — not a ScriptableObject. The board does not spawn a companion piece yet. After point-buy confirm, rune throws use the player's value for `requiredStat`. Scenes without a confirmed spend (BoardTest, or Play `MainGame` directly) still fall back to `quest.statThreshold`.

#### 2. Pick a starting companion

The designer has given stats for all 10 companions, split into "available at start" and "appears later".

**Available at start**

| Companion | Race | STR | CON | DEX | WIS | INT |
|---|---|---|---|---|---|---|
| Reia | Stargazer | 2 | 3 | 3 | 7 | 5 |
| Astrope | Demon | 3 | 4 | 6 | 3 | 4 |
| Valeria | Barbarian | 7 | 6 | 4 | 2 | 1 |
| Daphne | Flower spirit / human | 1 | 2 | 4 | 6 | 7 |
| Hephaestus | Dwarf | 6 | 7 | 3 | 1 | 3 |

**Appears later (met through the story)**

| Companion | Race | STR | CON | DEX | WIS | INT |
|---|---|---|---|---|---|---|
| Claire | Human | 1 | 1 | 3 | 7 | 8 |
| Ferrier | Elf | 2 | 2 | 6 | 3 | 7 |
| Vianceir | Fallen angel | 2 | 3 | 3 | 6 | 6 |
| Lan | Merfolk | 2 | 2 | 2 | 6 | 8 |
| Ignis | Dragonkin | 8 | 6 | 3 | 1 | 2 |

> **Every companion totals 20 points.** That is a deliberate design budget, not a coincidence — all ten are equally strong and differ only in shape. The player's starting total is settled at the same 20.

**The ones you skip do not disappear**

This is the most important sentence in this system. The companion pick is **not an exclusive branch**:

| | Companion you picked | Companion you skipped |
|---|---|---|
| When they appear | With you from the start | Still met later in the story |
| Effect | Helps you push that line early; the road is smoother | No content is locked away |

So the choice shapes **opening pace and which line runs smoothly first**, not "you will never see this character". The player cannot pick wrong.

**Settled: pick 1 at start. A companion is a piece you can dispatch.**

A companion is **not** a passive bonus applied to the player — they are a **second piece on the board**:

| | Player piece | Companion piece |
|---|---|---|
| Where stats come from | The 20 points spent at setup (grows) | Fixed values in the table above |
| What it can do | Placed on a lane, runs quests, throws runes | The same |
| How many | 1 | 1 at start, more as the story adds them |

So "pick a companion" = **pick the stat shape of your second piece**. Take Valeria (STR 7 / CON 6) and you have a piece that carries force quests; take a high-INT character and you have one that walks the scholarly lines. The player's own piece covers the other half.

This is also why "who you send changes what you meet" in *Board* holds up — you genuinely have someone to choose between.

> This overturns the old "companion dispatch is not in the demo" assumption. Dispatch is now a core mechanic, not a bonus. Whether the demo includes it is a separate question (see Demo scope below).

**Settled: per turn, dispatch as many pieces as you hold, or none.** See [Step 2](#step-2-how-many-pieces-you-dispatch), including the cost problem that rule creates.

**TBD**

1. Does the companion piece get its own equipment slots (the player has 2)?
2. At which turn / story beat do the unpicked companions appear?
3. Does the pick shift opening affinity (see the suggested starting values under *Affinity*)?
4. Can two pieces be sent to the **same lane**?

**Demo scope**

The demo only uses Reia's beat 1 as its real-text sample. Companion pick is in: `TitleScreen` → `CharacterSetup` / `PointBuyPanel` → `CompanionPickPanel` (1 of 5) → `MainGame`. The pick is remembered; spawning the companion piece is a later slice. Throws use the spent stats.

### Trial coins

- Every **5 turns**, one coin moves **bone → silver**.
- Finish that trial: **silver → gold**.
- **Fail:** a coin tries to enter a full silver tray → game over. The coin never actually lands in silver; it stops in the bone tray and the run ends.
- Full game: 28 coins, 140-turn cap, silver capacity **3**.
- **Demo: 3 coins, silver capacity 2** — the third coin entering ends the run (designer ruling). The player has 15 turns and must finish at least one trial to survive.

### Pieces and cards

A piece is **one dispatchable character** — one for the player, one for each companion who joins. The card shows portrait, identity, and five stats: **Attack, Stamina, Agility, Wisdom, Intelligence**.

- Equipment: **max 2** equipped.
- Stat blessings: **unlimited stack** (TBD whether that stays — it fights the fate-stone economy).
- Slot UI shows the required stat and **`duration` (how many turns the piece is tied up)**.

### Ebony box

Holds the **pieces and cards not yet in play**. It is the player's hand, shaped like a wooden box on the table rather than a row of UI card slots.

**What is inside**

| Contents | Notes |
|---|---|
| Pieces not deployed | One player piece plus one companion; the full game adds more as the story goes |
| Equipment cards | Attached to a piece before it goes out, **max 2** |
| Stat blessing cards | Raise stats; currently unlimited stack (TBD, see *Pieces and cards*) |

**When it is used**

**Step 2** of the core loop — "place a piece on the bottom slot of that lane (**equipment cards optional**)". The order is:

```
click a lane for the preview → open box → attach equipment to each piece you are sending (max 2 each) → close box → place pieces at the lane bottoms → confirm
```

Equipment cannot change after confirm. **The box is a pre-departure action**, not something you open mid-quest.

**Why it matters (it is not just storage)**

Equipment sets stats, stats set **how many rune throws you get**, and throws set how many dialogue options unlock:

```
which equipment you pick → stat value → number of rune throws → how many lines you can say
```

It is the only optimisation the player makes before entering the narrative. Without the box, stats are fixed and the rune step has no player decision in it.

**TBD**

1. Box capacity (how many cards)?
2. Where equipment comes from — quest rewards, trial rewards, or a starting set?
3. Does unequipped gear return to the box, or is it consumed?

**Demo scope**

Previously written as "can stay off-screen in demo". A **minimum version**: one button opens a panel listing equipment cards, click two to attach. The physical look (open/close animation, wood grain) is art and can come later.

> Prefab name undecided. Add it to [`shared-names.md`](shared-names.md) first if we build it (suggested: `EbonyBoxPanel`).

### Story scroll

Unrolls after a quest and narrates what just happened with a **typewriter** effect. Demo ships this as an overlay popup. The HUD log beside the ebony box (`ChatLog`) shows a quest's `previewText` when that slot is clicked. It does not drive the turn. The overlay narrator still unrolls after confirm.

**How it divides work with the rune dialogue**

These two get confused most often. The difference is **who is speaking**:

| | Story scroll | Runes → dialogue |
|---|---|---|
| Who speaks | **Narrator** (third person, the game speaks) | **Player** (first person, you speak) |
| What it says | What happened | How you respond |
| Player does | Watches | Chooses |
| Numeric consequence | None | Yes — affinity + alignment |

In one line: **the scroll asks, the runes and dialogue answer.**

Without the scroll, the rune popup appears out of nowhere and the player has no idea what they are responding to — the piece merely ran from the bottom of the lane to the top, and only the scroll narrates that trip.

**Position in the loop**

```
confirm → piece runs up the lane
            ↓
   📜 scroll unrolls, typewriter narrates what just happened
            ↓
   does this quest need a check?
      ├─ no  → overlay closes → resolve → next turn
      └─ yes
            ↓
   🎲 throw runes × (stat value) → unlock N distinct results
            ↓
   💬 pick one unlocked line
            ↓
   affinity + alignment update → next turn
```

**Behaviour**

- Unroll → typewriter per character → wait for a click when done → roll up.
- Clicking mid-typewriter **skips the animation and shows the full text** (it does not skip the text).
- One overlay at a time. The board is not interactable while the narrator is open.

**Where the text comes from**

`QuestDefinition.narrationText` (TextArea) is the overlay after confirm. `QuestDefinition.previewText` is the ChatLog line when a slot is clicked without confirming.

Check-type quests may need two overlay passages (setup before the check, wrap-up after the choice). **TBD.**

**Code status**

`ScrollNarratorView` and `ScrollNarratorController` live on `Narrative/Prefabs/ScrollNarrator.prefab` as an overlay. After the piece lands, `BoardController` raises `ScrollNarrationStarted`. The overlay types; if `statThreshold > 0`, it raises `RuneThrowStarted` **before** `ScrollNarrationFinished` so the turn does not advance on the same frame. Throw count is the player's current value for `requiredStat` when `PlayerStats` has been confirmed; otherwise `quest.statThreshold` (BoardTest). `TurnController` ends the turn on overlay close when there is no check, or on `DialogueChoicePicked` when there is. `ChatLog` sits beside the ebony box: clicking a `QuestSlot` shows that quest's `previewText` (title + body). It does not drive the turn.

### Fate runes (locked: scheme C)

Five stones: **Slaughter, Dream, Attachment, Ecstasy, Bitterness**. Draw 3 → one of 10 named results.

Throws = current stat (stat 7 → 7 draws). Each draw is independent (5 pick 3 again). **Show unique results only**; repeats play a “already have this” beat, then fade.

Unlocked results become dialogue lines. Some results can share a line. Missing combos stay hidden.

**Fate Stone** (rare, from trials): skip the random draw, open all 10 (or a hidden 11th — **TBD**).

**Late-game dump — deferred, keep as is.**

If a stat climbs to around 30, every throw opens all 10 results, so the throw carries no tension and the Fate Stone (whose whole function is "open all 10") becomes worthless.

Reference numbers (5 pick 3 is exactly 10 combos — this is the coupon-collector problem):

| Stat / throws | Distinct options on average |
|---|---|
| 3 | 2.7 |
| 5 | 4.1 |
| 7 | 5.2 |
| 10 | 6.5 |
| 15 | 7.9 |
| 20 | 8.8 |
| 30 | 9.6 |

**Designer ruling: stats should not realistically reach 30. Keep the current rule and re-evaluate once the text arrives.** The three candidate fixes stay on the shelf:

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

### Companion arcs (12 beats) — new

The designer’s cadence. **This is the full game’s schedule, not demo scope**, but the event system has to be able to hold it.

- Each character gets **12 interactions**, one every **8 turns** → one arc spans 96 turns (cap is 140).
- Each turn fires **two characters**; the next turn fires the other two.
  Example: turn 1 A B → turn 2 C D → turn 9 A B → turn 10 C D.
- Each character explores **one thematic mission** (Reia’s is “the lie of rule”).

**This is not the same thing as dispatching pieces — do not conflate them:**

| | 12-beat interaction | Dispatching a piece |
|---|---|---|
| What it is | **A story scene** — the character comes to you | **A player action** — you send them up a lane |
| Who starts it | The game (on schedule, when the turn comes) | **The player** |
| What the player does | Watches, then picks a line | Decides who goes to which lane |

"Two characters fire per turn" means **two story scenes**, not "two pieces may move per turn".

The real relationship is **upstream feeding downstream**:

```
the 12-beat schedule decides when a new companion appears
        ↓
once they appear → they become one of your pieces
        ↓
how many pieces you hold is fed by story progress
```

So you start with 2 (player + the companion you picked), and the five "appears later" companions join on schedule, growing your hand over time.

| # | Beat | Role |
|---|---|---|
| 1 | First meeting | Surface impression |
| 2 | Probing | Deepens that impression |
| 3 | Turn | Reverses it |
| 4 | Accomplice | |
| 5 | Conflict | |
| 6 | Major turn | |
| 7 | Route split | Player picks a branch (one is the default) |
| 8 | Loss of control | |
| 9 | Vulnerability | |
| 10 | Eve of the battle | |
| 11 | Climax | Follows the branch from beat 7 |
| 12 | Epilogue | Ending |

**Companion roster (designer’s list):** Reia (Stargazer), Astrope (demon), Ferrier (elf), Ignis (dragonkin), Daphne (flower spirit), Vianceir (fallen angel), Claire (human), Valeria (barbarian), Hephaestus (dwarf), Lan (merfolk).

Their **stats and appearance timing** are in the two tables under [Character setup](#character-setup-point-buy--companion-pick) (source: designer's 初始人物數值).

**Only Reia’s 12 beats are written**; the rest have a profile and a few endings. So Reia is the only companion the demo can use with real text.

The shape of beat 7, “route split” (Reia’s arc) — this is exactly the data the **alignment** shift consumes:

| Option | Content |
|---|---|
| A | Shift the blame: frame another character |
| B | Break her out: help her flee the city |
| **C (default)** | Swear to share the sentence: persuade Kalia to grant a deadline |
| D | Go for broke: stage a coup and kill Kalia |

**What this means for code:** branches are not binary, and beat 11’s content depends on beat 7. Story data has to store “which beat, which branch” — do not model an arc as one linear array of lines.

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
| Characters | 6 | Dongri, Lisi, Yvelin, Kalia, Masked Demon, **Reia** |
| Endings | 2 | Coronation (gold Crown + good) / Collapse (silver overflow) |
| Starting points | 20 | Same as all ten companions |
| Companion choices | 1 of 5 | UI on `CharacterSetup`; pick remembered, piece not spawned yet |
| Pieces | 2 | Player + companion, to exercise multi-piece dispatch |

Suggested quests (all fake titles):

| Lane | Trial | Other |
|---|---|---|
| Player | Crown trial (Attack 5) | Meet Dongri (Wisdom 3) → affinity |
| Dongri | Break a curse (Intelligence 6) | Watch the moon → affinity |
| Lisi | Frontier bandits (Attack 7) | Sparring (Agility 4) → equipment |

Suggested starting affinity (must match the band table): Dongri/Lisi 40 (Neutral), Yvelin 60 (Familiar), Kalia 20 (Acquaintance), Demon 0 (Stranger), Reia 40 (Neutral — they met as children, then spent years apart with no shared memories).

**Reia’s beat 1 works as the demo’s real-text sample:** assassins jump the player → Reia saves them → she proudly recalls “protecting you, driving off the thugs” as children, while the player already knows the royal guards trailing them did the actual work. One interaction, one rune check, one affinity shift — exactly what the loop has to prove.

---

## Demo acceptance

Playable when all of this works in one sitting:

0. Setup: spend 20 points → pick 1 of 5 starting companions → the board unlocks.
1. See 3 lanes with slots and quest hints.
2. **Click a lane → the scroll shows the preview (costs no turn).**
3. Drop pieces at the lane bottoms → see the requirement. **Send as many as you hold.**
4. Confirm → pieces move **bottom to top** (a fade is enough).
5. Scroll opens; rune UI appears if the quest checks a stat.
6. Stones throw `stat` times, duplicates collapse, N choices show.
7. Pick a line → affinity, alignment, and coins update.
8. Hourglass ticks; at 0 a new coin hits silver (via bone).
9. Ending check; if not met, next turn.

That is the pitch to the designer: “the machine runs.”

---

## How we build it in Unity

This is a **small-game demo**, not a framework. Prefer thin scenes, fat prefabs, ScriptableObjects for authored data, and plain C# for rules (rune combinations, tray fail condition, affinity bands).

### Scenes stay thin

`MainGame.unity` should mostly **place prefabs and wire references**. Do not build the whole HUD as loose objects in the scene — two people editing that scene will fight Git.

The start menu is a separate product scene (`TitleScreen`). Point buy and companion pick share `CharacterSetup`. New Game **replaces** TitleScreen with CharacterSetup; companion Confirm **replaces** CharacterSetup with MainGame (not additive). Skip additive gameplay scenes until `MainGame` actually hurts.

Opening cinematic (later): a VideoPlayer clip, then the title, then `CharacterSetup`, then `MainGame`. Demo: skip the clip. Do **not** video the hourglass, coins, scroll, piece moves, or rune throws — those follow game state.

### Prefab screens, not every button

Prefab a **whole panel** (or a control you spawn many times). Do not prefab the unique “Play” button inside a menu that only exists once.

| Prefab | Kind | Notes |
|---|---|---|
| `BoardPanel` | Screen | Lanes + slots. Owns layout. |
| `LaneTrack` | Reusable | 3–10 instances. Data from a Lane asset. |
| `QuestSlot` | Reusable | Spawned per slot. |
| `CoinTraysPanel` | Screen | Bone / silver / gold as one unit. |
| `TrialCoin` | Reusable | Spawned; color/icon from data. |
| `HourglassPanel` | Screen | Number + later animation. |
| `ScrollNarrator` | Screen | Overlay typewriter + open/close. |
| `ChatLog` | Screen | HUD log beside the ebony box. Slot click shows `previewText`. |
| `PointBuyPanel` | Screen | Own `CharacterSetup` scene: spend 20 points → companion pick. Confirm lives on the panel. |
| `CompanionPickPanel` | Screen | Same `CharacterSetup` scene, after point buy: pick 1 of 5 → `MainGame`. Confirm lives on the panel. |
| `TitleScreen` | Screen | Own scene. New Game loads `CharacterSetup`. |
| `StatRow` | Reusable | One spawned row per stat. |
| `CompanionCard` | Reusable | One spawned card per starting companion. |
| `DialoguePopup` | Screen | Rune throw + choice list. |
| `ChoiceButton` | Reusable | Spawned from unique rune results. |
| `ScrollEntry` | Reusable | Spawned `ChatLog` line. |
| `CharacterZone` | Screen | Piece + 2 equipment slots. **With multiple pieces: one zone each, or one zone that switches? TBD.** |
| `PlayerPiece` | **Reusable** | One for the player and one per companion; **spawned dynamically**. (`shared-names` still says "one instance" — stale.) |

**Do not** make `PlayButton.prefab`, `ConfirmButton.prefab`, etc. unless the same control is reused or spawned. Nested prefabs are fine: `ChoiceButton` inside `DialoguePopup`.

Shared / dangerous to edit at the same time: `MainGame.unity`, Input Actions, URP settings, tags/layers. One open PR on those at a time.

### Suggested folders

```
Assets/_Project/
  Core/           bootstrap, events, shared types
  Board/
  Trials/         coins, hourglass
  Runes/
  Characters/     piece, affinity, point buy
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
| Scroll narrator (after confirm) | leftover | Wired after the piece lands |
| Lane preview + ebony box | leftover | After the confirm loop exists |
| Scene integration | **rotate** | Dropping prefabs into `MainGame`, wiring refs |

Agree a small **event / interface list** before both code — see [`docs/shared-names.md`](shared-names.md). Presentation listens; it does not own the rules.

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
- All 10 lanes, 28 coins, full 140-turn campaign
- The full 12-beat companion schedule and all 10 companions (the demo ships only Reia’s beat 1 as a sample)
- ~~Companion dispatch~~ — **overturned**: a companion is a dispatchable piece, so this is a core mechanic. Whether the demo includes it is undecided
- Fate Stone item (design it, ship later unless the designer needs it in the first playable)

---

## TBD (designer)

1. ~~Fate Stone vs unlimited stat stacking~~ — **deferred**: the designer expects stats never to reach 30. Keep as is, re-evaluate when the text arrives.
2. What “demo accepted” means on their side (one loop vs a short scripted scenario).
3. When the first real text pass arrives.
4. Confirm equipment = 2 slots, stat buffs = unlimited (already said; still confirm against item 1).
5. **12 beats × 8 turns vs 140 turns / 28 coins:** one arc costs 96 turns, and characters fire two at a time. How many arcs can run at once? What happens to arcs that do not fit (cut short vs compressed)?
6. When the remaining 9 companions get their 12 beats. Today they have a profile and a few endings.
7. **Ebony box:** capacity cap? Where equipment cards come from (quest/trial rewards vs a starting set)? Does unequipped gear return to the box or get consumed?
8. **Scroll narration text:** do check-type quests need one passage or two (setup before the check, wrap-up after the choice)? This decides whether `QuestDefinition` gains one field or two.
9. **Point detail:** per-stat floor/cap? Respec allowed? Growth timing and size (+1 per trial? only at story beats?).
10. Does the companion piece get its own equipment slots (the player has 2)? Can two pieces be sent to the **same lane**? **For a long quest (duration > 1), do the scroll and runes play on the dispatch turn or the arrival turn?**
11. **Unpicked companions:** at which turn / story beat do they appear? Does the pick shift opening affinity?
12. **Lane preview text** delivery date (the designer confirmed it is coming). Fake text until then.

### Settled (where the two source documents disagreed)

Ruled by the designer. These are no longer TBD:

| Question | Ruling |
|---|---|
| Who uses black magic | **Dongri (elder) = black magic; Lisi (younger) = alchemy** (matches 人物故事.docx; 蕾雅劇情線.docx has them swapped) |
| Is Romulus older or younger | **Romulus is the elder, Kalia the younger** |
| Yulian’s role | **The ruler** |
| Demo silver tray capacity | **2** — the third coin entering is game over (the full game keeps 3) |
| Player's starting points | **20** — same as all ten companions; **grows with the story**, so 20 is a starting value, not a cap |
| Companions picked at start | **1** |
| What a companion is | **A piece you can dispatch**, not a passive bonus. Overturns the old "no companion dispatch in demo" |
| Lane preview text | **Changes with the story**, not fixed copy. Designer will supply the text |
| Pieces dispatched per turn | **As many as you hold, or none** |
| What dispatch costs | **The quest ties the piece up**: `QuestDefinition.duration` = turns the piece is occupied. Some quests return in one turn, some take several |

---

## Build order

1. Prefab the empty panels and drop them in a thin `MainGame` scene. Fake buttons that fire events.
2. Turn + coin rules with the three trays moving.
3. Board placement + one quest check.
4. Rune throw (scheme C) + spawned choice buttons.
5. Affinity + alignment hooks on those choices.
6. Two endings.
7. Designer plays it. Then real text, then art.
