---
name: spec-create
description: Create a brand new Spec & Debugging Map. Use when no spec file exists yet for a module, or when one exists but is empty. Creates the spec file at `openspec/specs/<module-folder>/spec.md` and registers it in INDEX.md.
---

# How to Create a New Spec

## When to Use This

- No spec file exists for this module yet, OR
- A spec file exists but is marked `empty`

(Use `spec-update` instead if the spec is `partial` or `complete`.)

---

## Prompt Template

Use this template when invoking the skill. Provide all required sections:

```
using spec-create skill create spec file for the [MODULE NAME]

Entry points:

[List each entry point with this format:]
[ACTION/FEATURE]: [function-name] (file.ts)
[ACTION/FEATURE]: [function-name] (file.ts)
```

---

## What You'll Need

Before starting, gather:

1. **Module name** — Human-readable name (e.g., "Text Search", "Bookmark View")
2. **Output folder** — Short folder name under `openspec/specs/` (e.g., `text-search`)
3. **Source files** — List of TypeScript files to analyze (the user provides these)
4. **Entry points** — User provides a list of key functions that users or the system call

---

## Step-by-Step Process

### 1. Read the Spec Template
Open `.codestudio/skills/spec-template/TEMPLATE.md` and understand all 9 sections. Your output spec will follow this structure exactly.

### 2. Read the Shared Rules
Open `.codestudio/skills/SHARED-RULES.md`. These rules apply to everything you do.

### 3. Analyze the Source Code (Three Passes)

Use the Search-First approach from SHARED-RULES.md, guided by the entry points from the user's prompt:

**Pass 1 — Get oriented at entry points**
- For each entry point, locate the function/method in its file
- Read the function declaration, inputs, outputs, and immediate method calls
- Identify the main class(es) this entry point belongs to
- Read that class's constructor and all class-level field declarations
- Read all imports to understand module dependencies
- Extract: class name, all boolean flags, important state objects, module dependencies

**Pass 2 — Find public methods**
- Search for every `public` method
- Read each method's body once
- Extract and cache: which flags it sets/clears, which other methods it calls, inputs, outputs, any `// TODO` comments

**Pass 3 — Trace the execution chains**
- For each method identified in Pass 2, trace where it goes
- Follow method calls one level deep
- Stop when you hit rendering, file saving, DOM updates, or utility functions
- **CRITICAL:** For all user-provided entry points, trace completely to their conclusion by reading any additional files needed. Only add `→ [TODO: continues in filename.ts]` for paths NOT originating from user-provided entry points.

**Coverage gate:** After Pass 3, cross-check the entry points list. All user-provided entry points MUST be fully traced with zero TODOs. If any remain incomplete, read the necessary files and complete the trace before proceeding.

### 4. Fill Each Section of the Spec

**Section 1 (Purpose)**
Write 1–3 sentences describing what this module does, what it doesn't do, and what it depends on. Use only information from your three passes.

**Section 2 (Key Flags & State)**
Add one table row for each flag or state variable you found. Use exact names from the code. For "Set by" and "Cleared by," use exact method names (or `[TODO]` if unclear).

**Section 3 (Requirements)**
For each public method, write what it's supposed to do. Use the GIVEN/WHEN/THEN format so it reads naturally. If behavior is unclear, write `[TODO - verify behavior]`.

**Section 4 (Data Flows)**
Write out the complete path from user action to final result. Every flow line in the skill file MUST show the **complete call chain from the first user/API trigger to the final leaf**. See SHARED-RULES.md for anti-patterns to avoid and examples of correctly-scoped flows.

Do this for each major behavior you traced.

**Section 5 (Entry Points)**
Create a table of public/important methods with: method name, file, when to use it (symptom), what inputs it takes, what it produces.

**Section 6 (Public Settings)**
List all public properties/settings that users can configure. Include type, default value, and what it controls.

**Section 7 (Testing Checklist)**
For each scenario in Section 3, write 2–4 steps a human can follow to verify it works.

**Section 8 (Change Log)**
Add one row for today with type `new-spec` and list all files you analyzed.

**Section 9 (Technical Details)**
List the main files, dependencies, any known issues, and differences between Standalone and Server-side modes.

### 5. Mark Sections as Complete or TODO

Look for any `[TODO]` markers:
- If there are any → set header status to `partial`
- If zero `[TODO]` → set header status to `complete`

### 6. Write the Spec File

If creating a new file: use `create_file` tool to write `openspec/specs/<folder>/spec.md`
If overwriting an empty stub: use `replace_string_in_file` tool

### 7. Update INDEX.md

**If only a new file is generated**, add the **Spec File** entry with the corresponding module name to INDEX.md.

---

## What to Report When Done

Provide:
1. Path to the spec file created
2. Which sections are fully done and which have `[TODO]`
3. Total lines of code read
4. **Entry Points coverage:** all entry points from the prompt were traced (✓) or list which ones remain incomplete
5. Top 3 files to read next to resolve remaining `[TODO]` items
6. Confirmation that INDEX.md was updated