# 04 — Player State Machine

> **Snapshot:** `main` as synced on 2026-12-08. Files: `StateManager.cs`, `BaseState.cs`, `PlayerState.cs`, `PlayerStateMachine.cs`, `Player_*.cs`.

## What this page answers

Which states exist, what moves a player from one to another, and how a state class is structured.

## Class structure

```mermaid
classDiagram
    class StateManager~EState~ {
        <<abstract MonoBehaviour>>
        #Dictionary States
        +currentState
        +FixedUpdate()
        +TransitionToState(key)
    }
    class PlayerStateMachine {
        +EPlayerState enum
        -PlayerStateContext _context
        +FixedUpdate()
        -InitializeStates()
    }
    class BaseState~EState~ {
        <<abstract>>
        +StateKey
        +EnterState()
        +UpdateState()
        +ExitState()
        +GetNextState()
    }
    class PlayerState {
        <<abstract>>
        #Context
        #nextStateKey
    }
    class Player_Idle
    class Player_Walk
    class Player_Attacking
    class Player_Hit
    StateManager <|-- PlayerStateMachine
    BaseState <|-- PlayerState
    PlayerState <|-- Player_Idle
    PlayerState <|-- Player_Walk
    PlayerState <|-- Player_Attacking
    PlayerState <|-- Player_Hit
    PlayerStateMachine o-- PlayerState : holds 12 states
```

Every state has the same four methods:

| Method | When | Typical use |
|---|---|---|
| `EnterState` | once, on entry | set animator, reset timers, zero velocity |
| `UpdateState` | every tick while active | read buffer, count frames, decide `nextStateKey` |
| `ExitState` | once, on leaving | clean up (e.g. restore collider size after Duck) |
| `GetNextState` | every tick | returns `nextStateKey`; if different, the machine transitions |

## State graphs (as the code behaves today)

Split into three views so each stays readable. Idle is the hub in all of them.

### A. Neutral: moving and attacking

```mermaid
stateDiagram-v2
    direction LR
    [*] --> Idle
    Idle --> Walk: 4 or 6
    Walk --> Idle: no direction
    Idle --> Duck: 2
    Walk --> Duck: 2
    Duck --> Idle: 2 released
    Idle --> Jump: 8
    Walk --> Jump: 8
    Jump --> Idle: landed
    Idle --> Attacking: isAttacking (button event)
    Walk --> Attacking: input > 15
    Duck --> Attacking: input > 15
    Attacking --> Idle: total frames done, or no match
```

### B. Getting hit or blocking

```mermaid
stateDiagram-v2
    direction LR
    Idle --> Hit: _isHit
    Walk --> Hit: _isHit
    Hit --> Idle: hitstun over
    Hit --> Attacking: hitstun over and isAttacking
    Blocking --> Idle: blockstun over, not holding back
    Blocking --> Blocking: still holding back
    note right of Blocking
        No state transitions INTO Blocking yet
    end note
```

### C. Dashes (forced by the state machine itself)

```mermaid
stateDiagram-v2
    direction LR
    Idle --> Dashing: 66
    Walk --> Dashing: 66
    Idle --> BackDashing: 44
    Walk --> BackDashing: 44
    Dashing --> Idle: 0.2 s timer
    BackDashing --> Idle: timer
    Jump --> AirDashing: 66, once per jump
    Jump --> AirBackDashing: 44, once per jump
```

Dash transitions are forced by `PlayerStateMachine.FixedUpdate`, not decided by the states. It calls `TransitionToState` directly, before the current state's own logic runs.

## Gaps the diagram makes visible

These come from reading the code. Verify each one in play mode before acting on it.

- **Nothing transitions *into* `Blocking`.** `Player.GoIntoBlock` sets `Context._isBlocking`, but no state checks it (the old check in Walk is commented out). Blocked hits may currently play no blockstun.
- **`Attacking`, `Duck` and `Jump` never check `_isHit`.** A player hit during an attack, crouch or jump keeps going; there's no hitstun. (`Attacking`'s check is commented out.)
- **Only Idle can start an attack via the event.** Walk/Duck use the `input > 15` shortcut instead. Two different triggers for the same thing.
- **`Knocked` exists but nothing enters it.**

All are listed in the backlog.

## Animator link

States drive the Animator with two integers, `State` and `Form` (e.g. Duck = `State 3`, Hit = `State 4, Form 0`). `Player_Attacking` is the exception: it calls `animator.Play(_animationKey)` directly (the temporary "Option A" approach).

## Learn more

- State pattern for games: <https://gameprogrammingpatterns.com/state.html>
- Mermaid state diagrams: <https://mermaid.js.org/syntax/stateDiagram.html>
- Mermaid class diagrams: <https://mermaid.js.org/syntax/classDiagram.html>
- C# generics (`StateManager<EState>`): <https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/generics>