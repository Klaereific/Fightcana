# 05 — Attack Pipeline (Normals)

> **Snapshot:** `main` as synced on 2026-12-08. Core of **issue-3 (normals)**.
> Files: `PlayerStateMachine.cs`, `InputBuffer.cs`, `Player_Attacking.cs`, `Attack.cs`, `CharacterParameters.cs`, `Hitbox.cs`, `Player.cs`.

## What this page answers

The complete path from pressing **X (Light)** to the opponent losing health, and where a designer edits each part.

## End to end

```mermaid
sequenceDiagram
    autonumber
    actor P as Player presses X
    participant IS as Input System
    participant BUF as InputBuffer
    participant CTX as PlayerStateContext
    participant IDLE as Player_Idle
    participant ATK as Player_Attacking
    participant CP as CharacterParameters
    participant HB as Hitbox
    participant OPP as Opponent Player

    P->>IS: buttonWest
    IS->>BUF: LightAttack.performed → AddButtonPress(LIGHT)
    Note over BUF: next Update ORs LIGHT into inputByte
    BUF->>BUF: Tick() stores press byte
    BUF->>CTX: OnButtonInput(history)
    CTX->>CTX: isAttacking = true
    IDLE->>IDLE: sees isAttacking → nextState = Attacking
    Note over ATK: next tick: EnterState
    ATK->>ATK: EvaluateButtons1 — which button in last 5 frames?
    ATK->>CP: gWest_attackDict (Light list)
    ATK->>ATK: EvaluateButtons2 — first Attack whose input pattern matches
    ATK->>HB: copy damage / stun / force, reset
    ATK->>ATK: animator.Play(_animationKey)
    loop every tick
        ATK->>ATK: frame_count++
        alt frame == startup
            ATK->>HB: set position, size, activate
        end
        alt active frames
            ATK->>HB: CheckForHits()
            HB->>OPP: TakeDamage() or GoIntoBlock()
        end
        alt frame == startup + duration
            ATK->>HB: deactivate
        end
        alt frame >= total
            ATK->>ATK: nextState = Idle
        end
    end
```

## Step 1 — Which button? (`EvaluateButtons1`)

Looks at the **last 5 frames** (press *or* hold) and picks one list:

```mermaid
flowchart TD
    A["Buttons seen in last 5 frames"] --> L{"LIGHT?"}
    L -- yes --> GW["gWest_attackDict"]
    L -- no --> M{"MEDIUM?"}
    M -- yes --> GN["gNorth_attackDict"]
    M -- no --> H{"HEAVY?"}
    H -- yes --> GE["gEast_attackDict"]
    H -- no --> S{"SPECIAL?"}
    S -- yes --> GS["gSouth_attackDict"]
    S -- no --> NONE["null → back to Idle"]
```

The order is a **priority**: if L and H both land in the 5-frame window, **L wins**. Nobody decided this as a design rule; it's a side effect of the `if/else` order. → backlog / design question.

Only the **ground** lists (`g*`) are read. `CharacterParameters` also has crouching (`c*`) and aerial (`a*`) lists, but `Player_Attacking` never chooses them. Crouching normals currently have to live in the `g*` list with a `2` direction in their pattern. → backlog, likely in scope for issue-3.

## Step 2 — Which attack? (`EvaluateButtons2`)

Each `Attack` has an input pattern written in numpad + button pairs (`_input_vir`), e.g. 236L:

```mermaid
flowchart LR
    p1["dir 2<br/>↓"] --> p2["dir 3<br/>↘"] --> p3["dir 6 + L<br/>→ + Light"]
```

`Attack.Init()` translates each pair into an input byte. The matcher then walks the history **backwards from newest**, matching the last pattern step first:

- `_inputWindow`: how many frames back it may search.
- `_inputTolerance`: how many frames may pass between two steps before the match resets.
- **Facing left** → left/right bits are swapped (`SwitchBitsIfOneIsActive`), so patterns are always written facing right.
- **First match in the array wins.**

> ⚠️ **Order the list from most specific to least specific.** A plain `5L` pattern (`dir 5` = no direction bits, just LIGHT) matches *any* frame where Light was pressed, so placed first it would steal `2L` and `236L`. Matching uses `(frame & pattern) != 0`, which means "shares at least one bit", not "equals". That's loose on purpose or by accident; worth deciding.

## Step 3 — Frame data

`Attack` fields, edited in the Inspector on the character's `CharacterParameters`:

```mermaid
gantt
    title Example normal: _startup 5, _duration 3, _recovery 10
    dateFormat X
    axisFormat %s
    Startup, frames 1 to 4     : t1, 0, 4s
    Active, frames 5 to 7      : crit, t2, after t1, 3s
    Recovery, frames 8 to 17   : t3, after t2, 10s
```

| Field | Meaning | Unit |
|---|---|---|
| `_startup` | frame the hitbox turns on (FGC convention: includes first active frame) | frames |
| `_duration` | active frames | frames |
| `_recovery` | frames after hitbox turns off | frames |
| `_position`, `_size` | hitbox offset and size, local to the player | Unity units |
| `_damage` | health removed on hit | HP (max 100) |
| `_hitstun` / `_blockstun` | frames the opponent is stuck | frames |
| `_hitForce` / `_blockForce` | pushback strength (decays ×0.8 per frame) | velocity |
| `_animationKey` | Animator state name to `Play` | string |
| `_inputWindow`, `_inputTolerance`, `_input_vir` | input pattern (Step 2) | frames / numpad |

## Step 4 — Hit or block (`Hitbox.CheckForHits`)

```mermaid
flowchart TD
    C["Active frame: OverlapBoxAll at hitbox"] --> T{"Collider tagged Player<br/>and not the attacker?"}
    T -- no --> X["ignore"]
    T -- yes --> D{"Already hit this swing?"}
    D -- yes --> X
    D -- no --> B{"opponent.isBlocking?"}
    B -- yes --> GB["GoIntoBlock(blockstun, blockForce)<br/>→ OnBlock event"]
    B -- no --> TD["TakeDamage(damage, hitstun, hitForce)<br/>→ OnHit event, meter gain"]
    GB --> M["hasHitPlayer = true"]
    TD --> M
```

One hit per swing (`hasHitPlayer`). Multi-hit normals will need this reset per hit.

## Things to verify in play mode

These come from reading the code, not from running it.

- [ ] Hitbox **mirrors when facing left**: `localPosition = _position` doesn't flip x (the old commented code did).
- [ ] `Hitbox.sourceTransform` is **set** for the persistent hitbox. Only `SpawnHitbox` sets it in code. If it's null, a player could hit themself.
- [ ] `Context._hitbox` points at a **scene object**, not the prefab asset (`hitboxPref.GetComponent<Hitbox>()`).

## Learn more

- Frame data (startup / active / recovery): <https://glossary.infil.net/?t=Frame%20Data>
- Hitstun and blockstun: <https://glossary.infil.net/?t=Hitstun>
- Normals and how they're named (5L, 2M, j.H): <https://www.dustloop.com/w/Notation>
- `Physics2D.OverlapBoxAll`: <https://docs.unity3d.com/ScriptReference/Physics2D.OverlapBoxAll.html>
- Mermaid Gantt (used for the frame bar): <https://mermaid.js.org/syntax/gantt.html>