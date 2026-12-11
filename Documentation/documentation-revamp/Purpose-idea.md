# documentation / issue-3 / infrastructure-docs

> Branch: `documentation/issue-4/documentation-revamp` · Opened 2026-12-11 · Status: **awaiting confirmation**

## Purpose

The code has grown past what anyone can hold in their head, and the design doc's "Infrastructure and Code" section is empty. New contributors (and future us) need a visual, top-level map of how the scripts connect, plus a dated backlog so known problems aren't lost. The Word design doc stays with Ian; code documentation lives in the repo as Markdown next to the code it describes.

## Idea

A `documentation/` folder in the repo with three parts:

```mermaid
flowchart TD
    D["documentation/"] --> I["infrastructure/<br/>how the code fits together<br/>Mermaid diagrams"]
    D --> B["backlog/<br/>one file per date<br/>copied forward each time"]
    D --> N["design-notes/<br/>suggested design-doc changes for Ian"]
    D --> X["issue-N/<br/>Purpose · Idea · Plan · Tasks per change"]
    D --> R["README.md<br/>index + conventions"]
```

- **Mermaid** because diagrams live as text: they diff in git, render on GitHub automatically, and can be edited without a drawing tool.
- **Dated backlogs** instead of one living file, so the history of decisions is visible without digging through git.
- Each infrastructure page starts with a **snapshot line** (which branch/date it describes) so stale docs are obvious.


## Learn more

- Mermaid in GitHub Markdown: <https://docs.github.com/en/get-started/writing-on-github/working-with-advanced-formatting/creating-diagrams>
- Docs-as-code idea (keeping docs next to code, in version control): <https://www.writethedocs.org/guide/docs-as-code/>