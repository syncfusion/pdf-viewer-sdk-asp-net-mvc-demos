# Sample Browser Harness — ASP.NET MVC

## 1. Overview

Gated execution harness for the EJ2 PDF Viewer ASP.NET MVC Sample Browser.
All agent assets live in `.agent/`.

Two runners, on purpose:

| Runner | Role |
|---|---|
| `python .agent/bin/harness.py` | Control plane: `doctor`, `gate run`, `cp-lock`, task evidence |
| `python .agent/bin/sample_harness.py` | Five blocking sample gates (01–05) |

Do not call `harness.py gate 01`. That command belongs to the control-plane driver and will not run these gates.

```
Request -> Workflow Selection -> Agent Execution -> Code Changes -> sample_harness gates -> Result Summary
```

## 2. Supported Workflows

| Request | Workflow | Agent |
|---|---|---|
| New sample | `workflows/new-sample-workflow.md` | `agents/sample-creator.md` |
| Defect in a sample | `workflows/bug-fix-workflow.md` | `agents/bug-fix-agent.md` |
| README / descriptions / links | `workflows/documentation-workflow.md` | `agents/documentation-agent.md` |
| Package updates | `workflows/dependency-maintenance-workflow.md` | `agents/dependency-agent.md` |

Prompts: `prompts/*.md`. Templates: `templates/*.md`.
Factory agents (review, PR, escalation, root cause) remain beside these four.

## 3. Gate Sequence

| Gate | Command | Type |
|---|---|---|
| 01 Structure Validation | `python .agent/bin/sample_harness.py gate 01` | Blocking |
| 02 Dependency Validation | `... gate 02` | Blocking |
| 03 Version Validation | `... gate 03` | Blocking |
| 04 Compilation Validation | `... gate 04` | Blocking |
| 05 Build Validation | `... gate 05` | Blocking |

All gates: `python .agent/bin/sample_harness.py gate all`.

## 4. Validation Rules

- Each gate returns exactly PASS, FAIL or SKIP.
- A blocking FAIL stops execution. Fix the cause. Never weaken the gate or the config to force PASS.
- SKIP is never PASS. It is only for a check that cannot run or does not apply, and the detail must say why.
- Gate definitions: `gates/*.md`. Config: `harness.config.json`.

## 5. Platform facts (do not invent the missing pieces)

- Samples are Razor views in `Views/PdfViewer/` plus controller actions in `Controllers/PdfViewer/`. There is no per-sample folder registry. `samples` in config is null. Gate 01 checks required paths and `Scripts/sampleOrder.json`.
- Product packages are NuGet in `packages.config` (`Syncfusion.AspNetMvc.*`). Gate 03 aligns those versions.
- `package-lock.json` is gitignored and absent. `lockPolicy` is `absent-by-policy`. Gate 02 therefore SKIPs npm lock sync. That SKIP is not a PASS.
- `package.json` has no `lint` or `typecheck` script. Gate 04 SKIPs. Do not add those scripts only to satisfy the gate.
- Build command is `dotnet build EJ2MVCSampleBrowser.csproj`. It does not need `node_modules`. A missing Visual Studio web targets import is a real FAIL, not a SKIP.
- There is no test suite. Do not claim tests pass.

## 6. Execution Guidelines

1. Identify the workflow. 2. Load the agent. 3. Analyse the nearest existing sample (controller + view). 4. Apply a minimal change. 5. Run `sample_harness.py gate all`. 6. Fill `templates/implementation-summary.md`. 7. Hand over artifacts.

## 7. Deliverable Expectations

Every run ends with workflow, agent, files modified, files added, build status, gate results, and overall result. SKIP lines must stay labeled SKIP.

## 8. Repository Constraints

- Do not modify unrelated samples, add dependencies, or reformat unrelated files.
- Reuse existing components and navigation.
- No hardcoded Syncfusion license keys. Do not suppress license banners.
- No test authoring, coverage, browser automation, or deployment gates exist in this harness.
- Registration for a new sample is a controller action, a Razor view, and an entry the sample browser already uses (`Scripts/sampleOrder.json` when that file lists the sample). Confirm the existing sample before adding a registry file.
