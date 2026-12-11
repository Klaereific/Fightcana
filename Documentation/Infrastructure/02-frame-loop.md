# 02 — The Frame Loop

> **Snapshot:** `main` as synced on 2026-12-08.

## What this page answers

What happens, in order, during one game frame. Fighting games are built on frames (1/60 s), so the order matters for anything involving timing, buffers or rollback.

## Two Unity callbacks, two speeds

| Callback | Runs | What we do there |
|---|---|---|
| `Update()` | once per **rendered** frame (varies with FPS) | read raw stick input, ground check, debug drawing |
| `FixedUpdate()` | exactly **60 times per second** (simulation tick) | buffer tick, state logic, physics, sync visuals |

Everything that affects gameplay should live in `FixedUpdate`, because that is the only callback with a fixed rate. That is the basis for determinism.

## One simulation tick (`PlayerStateMachine.FixedUpdate`)

```mermaid
sequenceDiagram
    autonumber
    participant U as Update (render rate)
    participant PSM as PlayerStateMachine
    participant BUF as InputBuffer
    participant ST as Current state
    participant RB as CustomRigidbody2D
    participant GO as GameObject transform

    Note over U: Between ticks
    U->>BUF: UpdateRawInput(stick) — builds inputByte, ORs pending button bits

    Note over PSM: FixedUpdate — 1/60 s
    PSM->>BUF: Tick()
    BUF->>BUF: compare with previous frame, store press / hold / release
    BUF-->>PSM: OnButtonInput event if an attack button was pressed
    PSM->>BUF: CheckDash / CheckBackDash
    alt dash detected
        PSM->>ST: TransitionToState(Dashing or AirDashing)
    end
    PSM->>PSM: UpdateFacingDirection()
    PSM->>ST: GetNextState()
    alt next state is the same
        PSM->>ST: UpdateState()
    else next state differs
        PSM->>ST: ExitState() on old, EnterState() on new
    end
    PSM->>RB: UpdatePhysics(1/60)
    PSM->>GO: copy rigidbody position to transform
```

## Key ideas

- **States never move the transform directly.** They set velocity on `CustomRigidbody2D`; the state machine steps physics once and then copies the result to the GameObject. One writer = predictable results.
- **A transition costs one tick.** A state sets `nextStateKey`; the switch happens at the *start* of the next `FixedUpdate` (in `StateManager.FixedUpdate`). Keep this in mind when counting frames.
- **Input is sampled in `Update`, consumed in `FixedUpdate`.** For rollback later, input should be sampled once per tick instead. → see backlog.

## Learn more

- Unity execution order (`Update` vs `FixedUpdate`): <https://docs.unity3d.com/Manual/ExecutionOrder.html>
- Fixed timestep explained ("Fix Your Timestep!"): <https://gafferongames.com/post/fix_your_timestep/>
- Why determinism matters for rollback (Infil's netcode article): <https://words.infil.net/w02-netcode.html>
- Mermaid sequence diagrams: <https://mermaid.js.org/syntax/sequenceDiagram.html>