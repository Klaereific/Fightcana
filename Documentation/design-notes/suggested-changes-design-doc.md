# Design Doc Notes for Ian - 2026-12-11

Changes for the overarching design doc in /Documentation/Fightcana_DesignDoc.pdf

## 1. Fill "Infrastructure and Code"

Your note asks for a layman's version. Suggest linking or summarising these pages instead of rewriting them:

| Design doc wants | Point to |
|---|---|
| How the pieces connect | `infrastructure/01-overview.md` |
| How a button press becomes a move | `infrastructure/05-attack-pipeline.md` |
| Where to edit frame data in Unity | `05-attack-pipeline.md` → "Step 3 — Frame data" |
| How motion inputs (236 etc.) are read | `infrastructure/03-input-buffer.md` |

## 2. Add a notation primer

The Block and Moveset sections already use numpad notation (4, 1, 7, 236L), but Controls only uses words. Suggested box under **Controls**:

```text
7 8 9      ↖ ↑ ↗
4 5 6  =   ← • →      (facing right; 6 is always "toward the opponent")
1 2 3      ↙ ↓ ↘

5L = standing Light   2M = crouching Medium   j.H = jumping Heavy
236 = quarter-circle forward   214 = quarter-circle back   623 = dragon punch
```

The code uses the same numbers (`IntPair.dir` in `Attack.cs`), so designers and code will describe moves the same way.

## 3. Inconsistencies to resolve

A lot of these require full re-writes given that for example the existing card system will be scrapped and re-made based on the new rogue-like style which Im personally not 100% sure how it will work needs mapping of how it would work before re-writes.

| # | Section | Issue | Suggested fix |
|---|---|---|---|
| 1 | The Deck/Meter vs Deck, Limbo, and Graveyard | Deck minimum is **16** in one, **15** in the other (code: `CardManager.deckSize = 16`) | Pick one |
| 2 | Deck, Limbo, and Graveyard → Option 2 | Says "X button (*Arcana Attack*)"; X is Light, A is Arcana Charge | Change to A |
| 3 | Throughout | Same button called *Arcana Charge*, *Arcana Attack*; code calls it `Special` | Choose one name; code will follow (backlog R-5) |
| 4 | Cards (onboarding) vs Controls | "Card Selection button" vs "Card Use/Pull" | Use one name |
| 5 | Noor → Eagle Step / Quick Spike | H version called "EX", but EX is defined as the meter-spending version; Quick Spike 236H costs a bar | Clarify: is H = EX for Noor, or are EX moves a separate input? |
| 6 | Button Usage and Distribution | Placeholder "(use the @ for the Gatling chp)" | Link to "Gatling, Combos, and Combat" |
| 7 | Cover | Year says 2025 | Update |

## 4. Design questions the code raises

These are behaviours the code already has where nobody picked the rule on purpose. They need a design decision:

1. **Two buttons at once.** If L and H are pressed within ~5 frames, the code picks L. Should it be the heavier one, the later one, or a special input (e.g. L+M = throw)?
2. **Loose vs strict directions.** A pattern step of `3` (↘) currently also accepts `2` (↓) or `6` (→) alone. That's lenient, which can feel good, but it can also cause wrong moves.
3. **Crouch-block direction.** Code blocks while crouching on *either* horizontal direction; the design doc says down-back (1). Assume the doc wins unless told otherwise.

## Learn more

- Numpad notation reference: <https://www.dustloop.com/w/Notation>
- Input leniency, explained: <https://glossary.infil.net/?t=Leniency># Design Doc Notes for Ian — 2026-12-11

> Ian owns `Fightcana_DesignDoc.docx`. This file lists suggested changes from the code side; nothing here edits the design doc directly.

## 1. Fill "Infrastructure and Code"

Your note asks for a layman's version. Suggest linking or summarising these pages instead of rewriting them:

| Design doc wants | Point to |
|---|---|
| How the pieces connect | `infrastructure/01-overview.md` |
| How a button press becomes a move | `infrastructure/05-attack-pipeline.md` |
| Where to edit frame data in Unity | `05-attack-pipeline.md` → "Step 3 — Frame data" |
| How motion inputs (236 etc.) are read | `infrastructure/03-input-buffer.md` |

## 2. Add a notation primer

The Block and Moveset sections already use numpad notation (4, 1, 7, 236L), but Controls only uses words. Suggested box under **Controls**:

```text
7 8 9      ↖ ↑ ↗
4 5 6  =   ← • →      (facing right; 6 is always "toward the opponent")
1 2 3      ↙ ↓ ↘

5L = standing Light   2M = crouching Medium   j.H = jumping Heavy
236 = quarter-circle forward   214 = quarter-circle back   623 = dragon punch
```

The code uses the same numbers (`IntPair.dir` in `Attack.cs`), so designers and code will describe moves the same way.

## 3. Inconsistencies to resolve

| # | Section | Issue | Suggested fix |
|---|---|---|---|
| 1 | The Deck/Meter vs Deck, Limbo, and Graveyard | Deck minimum is **16** in one, **15** in the other (code: `CardManager.deckSize = 16`) | Pick one |
| 2 | Deck, Limbo, and Graveyard → Option 2 | Says "X button (*Arcana Attack*)"; X is Light, A is Arcana Charge | Change to A |
| 3 | Throughout | Same button called *Arcana Charge*, *Arcana Attack*; code calls it `Special` | Choose one name; code will follow (backlog R-5) |
| 4 | Cards (onboarding) vs Controls | "Card Selection button" vs "Card Use/Pull" | Use one name |
| 5 | Noor → Eagle Step / Quick Spike | H version called "EX", but EX is defined as the meter-spending version; Quick Spike 236H costs a bar | Clarify: is H = EX for Noor, or are EX moves a separate input? |
| 6 | Button Usage and Distribution | Placeholder "(use the @ for the Gatling chp)" | Link to "Gatling, Combos, and Combat" |
| 7 | Cover | Year says 2025 | Update |

## 4. Design questions the code raises

These are behaviours the code already has where nobody picked the rule on purpose. They need a design decision:

1. **Two buttons at once.** If L and H are pressed within ~5 frames, the code picks L. Should it be the heavier one, the later one, or a special input (e.g. L+M = throw)?
2. **Loose vs strict directions.** A pattern step of `3` (↘) currently also accepts `2` (↓) or `6` (→) alone. That's lenient, which can feel good, but it can also cause wrong moves.
3. **Crouch-block direction.** Code blocks while crouching on *either* horizontal direction; the design doc says down-back (1). Assume the doc wins unless told otherwise.

## Learn more

- Numpad notation reference: <https://www.dustloop.com/w/Notation>
- Input leniency, explained: <https://glossary.infil.net/?t=Leniency>