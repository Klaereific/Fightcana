# Fightcana — Code Documentation

Visual, top-level documentation of how the Unity project's code fits together. The game design itself lives in Ian's design doc; this folder covers **code and infrastructure**.

## Layout

```text
documentation/
├── README.md                     ← you are here
├── infrastructure/               ← how the code works, with diagrams
│   ├── 01-overview.md            ← all systems on one page
│   ├── 02-frame-loop.md          ← what happens each 1/60 s tick
│   ├── 03-input-buffer.md        ← bytes, press/hold/release, 40-frame history
│   ├── 04-state-machine.md       ← player states and transitions
│   └── 05-attack-pipeline.md     ← button press → hitbox → damage (normals)
├── backlog/
│   └── 2026-12-11.md             ← one file per date, copied forward
├── design-notes/
│   └── 2026-12-11-for-ian.md     ← suggested design-doc changes
└── issue-3/
    └── infrastructure-docs.md    ← Purpose · Idea · Plan · Tasks for this change
```

**Suggested reading order:** 01 → 02 → 03 → 04 → 05.

## Conventions

- **Per-change files:** `[key]/issue-#/[description]`, where key is `bug`, `feature`, `documentation` or `refactor`. Each has Purpose, Idea, Plan, Tasks.
- **Backlog:** new file per date (`YYYY-MM-DD.md`). Copy the latest, update it, never edit old ones.
- **Snapshot line:** every infrastructure page states which branch/date it describes. Update it when you re-check the page.
- **Diagrams:** Mermaid code blocks (```` ```mermaid ````). Keep each diagram small enough to read; split rather than cram.
- **Every page ends with "Learn more" links** for the concepts it uses.

## Viewing the diagrams

- **GitHub** renders Mermaid automatically.
- **VS Code's** built-in Markdown preview does *not*. Install **Markdown Preview Mermaid Support** (`bierner.markdown-mermaid`), then open a file and press `Ctrl+Shift+V`.
- To try out a diagram quickly, paste it into the live editor: <https://mermaid.live>

## Learn more

- Mermaid docs: <https://mermaid.js.org/intro/>
- VS Code extension: <https://marketplace.visualstudio.com/items?itemName=bierner.markdown-mermaid>
- Markdown basics: <https://www.markdownguide.org/basic-syntax/>