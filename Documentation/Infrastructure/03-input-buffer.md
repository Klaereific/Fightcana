# 03 — Input Buffer

> **Snapshot:** `main` as synced on 2026-12-08. Files: `InputButton.cs`, `InputBuffer.cs`, `CircularBuffer.cs`.

## What this page answers

How a button press becomes data the game can search ("did the player do 236L in the last 15 frames?").

## 1. One frame of input = one byte

Each bit is a yes/no for one input. Defined in `InputButtons`:

```mermaid
flowchart LR
    subgraph Buttons["bits 4–7: buttons"]
        direction LR
        b7["bit 7<br/>SPECIAL<br/>128"] ~~~ b6["bit 6<br/>HEAVY<br/>64"] ~~~ b5["bit 5<br/>MEDIUM<br/>32"] ~~~ b4["bit 4<br/>LIGHT<br/>16"]
    end
    subgraph Directions["bits 0–3: directions"]
        direction LR
        b3["bit 3<br/>LEFT<br/>8"] ~~~ b2["bit 2<br/>UP<br/>4"] ~~~ b1["bit 1<br/>RIGHT<br/>2"] ~~~ b0["bit 0<br/>DOWN<br/>1"]
    end
    Buttons ~~~ Directions
```

- Bits 0–3 = directions, bits 4–7 = attack buttons.
- **`value > 15` means "some attack button is involved"**, because any button bit is worth at least 16. Several states use this shortcut.
- Example: holding down-forward (facing right) and pressing Light = `DOWN | RIGHT | LIGHT` = `1 + 2 + 16` = **19**.

Controller mapping (from `PlayerControls.inputactions`):

| Xbox | PlayStation | Input System path | Action | Bit |
|---|---|---|---|---|
| X | □ | `buttonWest` | LightAttack | `LIGHT` |
| Y | △ | `buttonNorth` | MediumAttack | `MEDIUM` |
| B | ○ | `buttonEast` | HeavyAttack | `HEAVY` |
| A | ✕ | `buttonSouth` | SpecialAttack (design doc: *Arcana Charge*) | `SPECIAL` |

## 2. Press, hold, release

Every tick, `InputBuffer.Tick()` compares the current byte with the previous frame and stores **three** bytes:

```mermaid
stateDiagram-v2
    direction LR
    [*] --> Off
    Off --> Press: bit turns on
    Press --> Hold: still on next frame
    Hold --> Hold: still on
    Press --> Release: turns off
    Hold --> Release: turns off
    Release --> Off: next frame
```

`frame = [press, hold, release]` — so the game can tell "just pressed" from "still holding".

> **Current limitation:** attack buttons arrive as one-shot `performed` callbacks (`AddButtonPress`), so they are recorded as **presses only**. Holding a button is not tracked yet. That matters later for charge moves and negative edge. → backlog.

## 3. The 40-frame history

```mermaid
flowchart LR
    old["oldest<br/>index 0"] --- f1["..."] --- f2["..."] --- f3["frame t-2"] --- f4["frame t-1"] --- new["newest<br/>index 39 (tail)"]
    tick(["Tick() enqueues"]) --> new
    new -. "older frames fall off the left" .-> old
```

A **circular buffer** keeps exactly 40 frames (≈ 0.67 s). New frames push the oldest out, and nothing is reallocated.

Readers:
- `GetCurrentFrame()`: just the newest frame (Idle, Walk, Duck, Jump use this).
- `GetBufferArray()`: the whole history, oldest → newest (attacks and dashes search this).

## 4. Pattern searches built on top

| Check | Where | Rule in plain words |
|---|---|---|
| Dash | `CheckDash` | forward pressed **now**, a gap with no forward, then forward pressed again within the last 20 frames |
| Back dash | `CheckBackDash` | same with back |
| Attacks | `Player_Attacking.EvaluateButtons2` | see [05 — Attack pipeline](05-attack-pipeline.md) |

**Forward/back are relative.** `GetForwardMask(isFlipped)` returns RIGHT or LEFT depending on facing, so "6" always means *toward the opponent*.

## Debug tip

Press **Tab** in play mode → `DebugHistory` prints the last 15 frames as arrows (`↘`, `→` …) with press/hold hex values.

## Learn more

- Bitwise operators in C# (`|`, `&`, `<<`): <https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators>
- Circular buffer concept: <https://en.wikipedia.org/wiki/Circular_buffer>
- Input buffering in fighting games: <https://glossary.infil.net/?t=Buffer>
- Numpad notation (why directions are numbers): <https://www.dustloop.com/w/Notation>