# 01 — System Overview

> **Snapshot:** `main` as synced on 2026-12-08. 

## What this page answers

Which scripts exist, which ones talk to each other, and where data flows at the highest level. The other pages in `infrastructure/` zoom into each box.

## The big picture

```mermaid
flowchart LR
    subgraph Hardware["Controller / Keyboard"]
        PAD["Gamepad buttons + D-pad"]
    end

    subgraph InputLayer["Input layer"]
        IS["Unity Input System<br/>PlayerControls.inputactions"]
        LEG["Legacy Input Manager<br/>Input.GetKey / GetAxis"]
    end

    subgraph PerPlayer["One per player (P1 and P2)"]
        PSM["PlayerStateMachine<br/>(MonoBehaviour, the 'brain')"]
        CTX["PlayerStateContext<br/>(shared data bag)"]
        BUF["InputBuffer<br/>40-frame history"]
        STATES["Player_* states<br/>Idle, Walk, Attacking ..."]
        CP["CharacterParameters<br/>attack lists"]
        RB["CustomRigidbody2D<br/>custom physics"]
        HB["Hitbox"]
        PL["Player<br/>health, events, card input"]
        AN["Animator"]
        CM["CardManager<br/>deck, hand, meter"]
    end

    subgraph Match["Match level"]
        GH["GameHandler<br/>facing + distance"]
        CAM["CameraMovement"]
        UI["HealthBar / HandDisplay"]
    end

    PAD --> IS --> PSM
    PAD --> LEG --> PL
    PSM --> BUF
    PSM --> CTX
    CTX --> STATES
    BUF --> STATES
    CP --> STATES
    STATES --> RB
    STATES --> AN
    STATES --> HB
    HB -- "TakeDamage / GoIntoBlock" --> PL
    PL -- "OnHit / OnBlock events" --> CTX
    PL --> CM
    GH --> PL
    PL --> UI
    CM --> UI
```

## Read it like this

| Box | Job | One-line mental model |
|---|---|---|
| **PlayerStateMachine** | Owns everything for one player; runs the 60 Hz loop | The conductor |
| **PlayerStateContext** | Plain C# object holding shared variables (buffer, rigidbody, flags) | The whiteboard every state writes on |
| **InputBuffer** | Stores the last 40 frames of input as bytes | The tape recorder |
| **Player_\* states** | One class per state (Idle, Walk, Attacking, …) decides behaviour and the next state | The rules of each pose |
| **CharacterParameters** | Inspector lists of `Attack` objects per button and stance | The move list |
| **CustomRigidbody2D** | Our own physics so results are identical every run | The deterministic body |
| **Hitbox** | Box that checks overlap with the opponent during active frames | The fist |
| **Player** | Health, hit/block events, card button handling | The character sheet |
| **GameHandler** | Decides who faces which way and blocks walking past max distance | The referee |
| **CardManager** | Deck, hand, graveyard, draw meter | The card table |

## Things worth knowing up front

1. **Two input systems run side by side.** Attacks and movement use the new Input System (`PlayerControls`). Cards (RB = `JoystickButton5`) and parts of `Player`/`Player_Hit` still use the legacy Input Manager. This works but means two places to rebind controls. → see backlog.
2. **Facing direction is decided in two places.** `GameHandler.Update` sets `Player.rev`; `PlayerStateMachine.UpdateFacingDirection` sets `flipped`. Most state code reads `rev`. → see backlog.
3. **Communication pattern:** downward calls (state machine → states → rigidbody) are direct method calls; upward signals (Player → Context, InputBuffer → Context) use C# **events**. This keeps `Player` from needing to know about the state machine.

## Learn more

- Mermaid flowchart syntax (how this diagram is written): <https://mermaid.js.org/syntax/flowchart.html>
- State pattern, the idea behind `Player_*` classes: <https://gameprogrammingpatterns.com/state.html>
- C# events (how `OnHit`/`OnBlock` work): <https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/events/>
- Unity Input System overview: <https://docs.unity3d.com/Packages/com.unity.inputsystem@1.7/manual/index.html>