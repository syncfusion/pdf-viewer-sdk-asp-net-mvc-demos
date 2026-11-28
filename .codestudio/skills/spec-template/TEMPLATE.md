# <Module Name> — Spec & Debugging Map

> **Status:** `empty` | `partial` | `complete`
> **Last updated:** YYYY-MM-DD
> **Analyzed files:** `src/path/file.ts`, `src/path/file2.ts`

---

## 1. Purpose

<!--
One short paragraph:
- What does this module do?
- What is it NOT responsible for?
- What other modules does it work with?
-->

---

## 2. Key Flags & State

<!--
Every boolean flag or state variable that changes behavior.
This helps you understand how the module works and why bugs occur.
-->

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `flagName` | `boolean` | `methodA()` | `methodB()` | What behavior it controls |

---

## 3. How It Should Work (Requirements)

<!--
What the module is supposed to do.
Each Requirement has one or more Scenarios that describe expected behavior.
Use GIVEN/WHEN/THEN format so it reads like plain English.
-->

### Requirement: <What should happen>

<One sentence explaining what the user should see or experience>

#### Scenario: <Specific situation>
- **GIVEN** <starting condition>
- **WHEN** <user action>
- **THEN** <expected result>

---

## 4. How It Actually Works (Data Flows)

<!--
Step-by-step: what happens from the moment the user clicks/calls something to the final result.
Start with the trigger (button click, API call).
End with the result (page updated, file saved, etc.).
Include file names so you know where to look.
Example: User clicks button → handler (toolbar.ts) → update (state.ts) → render (view.ts) → page shows change
-->

### Flow 1: <What user is trying to do>

```
[Starting action] → method1 (file.ts) → method2 (file.ts) → [final result]
```

- **Entry point:** `src/path/file.ts`
- **Important flags:** `flag1`, `flag2`
- **Special notes:** Edge cases or important details

---

## 5. Where to Start Debugging (Entry Points)

<!--
When a bug report comes in, use this table to know which method to inspect first.
Match the symptom to the "Start here when…" column.
-->

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `methodName()` | `src/path/file.ts` | <describe symptom> | param1, param2 | what it produces |

---

## 6. Public Settings / API

<!--
All the properties users can configure for this module.
These define the API contract and are critical for features.
-->

| Property | Type | Default | What it controls |
|---|---|---|---|
| `settingName` | `string` | `'value'` | Description |

---

## 7. Testing Checklist

<!--
Before shipping, verify these scenarios work correctly.
Tied directly to the Scenarios in Section 3.
-->

- [ ] **[Scenario name]** — Manual test: steps to verify...

---

## 8. Change History

<!--
Every fix, enhancement, or change to this module gets a line here.
This helps track what was changed and why.
-->

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| YYYY-MM-DD | bug-fix | §4, §5 | `file.ts` | Brief description |

---

## 9. Technical Details

<!--
Implementation notes, dependencies, known issues, environment differences.
Facts that help understand how the code is organized.
-->

### Main files:
    - list files
### Depends on:
    - list other modules
###  Known issues:
    - list any problems
### Environment notes:
    - Differences between Standalone and Server-side modes
