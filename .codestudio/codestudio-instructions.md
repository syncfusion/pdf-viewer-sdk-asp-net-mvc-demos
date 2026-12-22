# PR and branch standard

This is not a Context Gate step. It applies from the start of the harness to every task.
`<ID>` is the ADO work item id, digits only. If unsure, ask. Never leave XXXXX.

```text
Bug:     branch EJ2-<ID> | commit "<ID>: <summary>" | title "Bug(<ID>): <title>"
         | body = .agent/pr-templates/bug.md as-is
Feature: branch EJ2-<ID> | commit "<ID>: <summary>" | title "Feature(<ID>): <title>"
         | body = .agent/pr-templates/feature.md as-is
General: branch docs/<name> | commit "docs: <summary>" | title = short description
```

The repo CI fails if any of these deviate. PRs use the cloud agent's built-in Gitea integration. Do not use gitea-ops. Do not reference GITEA_TOKEN.

# Code Studio Instructions (EJ2 PDF Viewer ASP.NET MVC Samples)

## Non‑Negotiable Project Rules

- **Strict refactor policy:** refactor only newly added code for the current fix/feature; don’t “clean up” legacy.
- **Minimal diffs:** keep changes small, localized, and directly tied to the request.
- **No formatting sweeps:** avoid large formatting/renaming unless explicitly requested.
- **Preserve public behavior:** don’t change exported APIs/behavior unless required and documented.

## Repo Workflow (Quickstart)

From the repository root:

```bash
npm install
gulp mvc-version-update
```

Then run the ASP.NET MVC demo (e.g., via Visual Studio: Ctrl+F5).

Demo URL (PDF viewer sample pages): /PdfViewer/Default

## How to Work (Agent Expectations)

- **Route changes by code (no docs assumed):**
  - MVC routing is defined by controllers in `Controllers/PdfViewer/` and views in `Views/PdfViewer/`.
  - Each sample page corresponds to a controller action + a Razor view under `Views/PdfViewer/*.cshtml`.
  - The PDF viewer runtime uses existing Scripts/Content assets already wired in the MVC views.
- Prefer the smallest viable fix (single insertion point; minimal blast radius).
- When changing behavior, include a brief validation checklist (manual demo steps).
- Environment checks:
  - **Standalone (browser + server):** verify PDF assets load (document path) and any required network access if applicable.
  - **Server-side (MVC endpoints):** verify `Load`/`ValidatePassword` endpoints, reachability, CORS (if applicable), and response behavior.

## Product Detail

This repo is the EJ2 PDF Viewer ASP.NET MVC Sample Browser with feature-wise demos implemented as themed Razor view pages.

Key folders:
- `Controllers/PdfViewer/`: controller actions for each sample page and server endpoints.
- `Views/PdfViewer/`: Razor views for each sample category (default, annotations, signatures, forms, etc.).
- `Content/` and `Scripts/`: static styling and viewer-related JavaScript assets.

## Contribution Guide (What to update)

When adding or changing a PDF Viewer sample:
1. Update/implement the sample in `Views/PdfViewer/<Sample>.cshtml`.
2. Ensure routing includes the sample by confirming the corresponding controller action exists in `Controllers/PdfViewer/`.
3. If the sample affects server-side document loading/signature endpoints, update controller logic in `Controllers/PdfViewer/`.
4. Validate by opening the affected sample page(s) directly (e.g., `/PdfViewer/Default`).

## Primary Responsibilities

- Identify the correct subsystem/files quickly using the controller + view mapping rules above.
- Implement safe, minimal changes aligned with repo rules.
- Provide clear, reviewable steps and a brief validation plan.
- Escalate when blocked (routing mismatch, asset loading, CORS/service reachability, or endpoint response issues).
