# Organize Pages — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/OrganizePages.cshtml

---

## 1. Purpose

This module demonstrates the PDF Viewer’s Page Organizer experience, loading a CDN PDF and controlling whether the page organizer UI is opened by default. It also supports an optional `viewer.serviceUrl` toggle reload mechanism.

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `isInitialLoading` | `boolean` | `var isInitialLoading = true` and `documentLoad()` | — | Ensures the page organizer is opened only once for initial load. |
| `viewer.isPageOrganizerOpen` | `boolean` | `documentLoad()` | — | Controls whether the page organizer dialog is opened. |
| `viewer.serviceUrl` | `string` | `change(args)` | `change(args)` | Switches between standalone (`''`) and server (`@serviceUrl`) behavior. |

---

## 3. How It Should Work (Requirements)

### Requirement: Toggle page organizer open state on first load

The page organizer should be opened on first document load and closed on subsequent loads.

#### Scenario: First document load opens organizer
- **GIVEN** `isInitialLoading` is `true`
- **WHEN** `DocumentLoad(documentLoad)` runs
- **THEN** set `viewer.isPageOrganizerOpen = true`
- **AND THEN** set `isInitialLoading = false`.

#### Scenario: Subsequent loads close organizer
- **GIVEN** `isInitialLoading` is `false`
- **WHEN** `documentLoad()` runs again
- **THEN** set `viewer.isPageOrganizerOpen = false`.

---

### Requirement: serviceUrl toggle reloads viewer

#### Scenario: change(args) updates serviceUrl and reloads
- **GIVEN** `args.checked` from the UI
- **WHEN** `change(args)` runs
- **THEN** set `viewer.serviceUrl = ''` when checked, otherwise `@serviceUrl`
- **AND THEN** call `viewer.dataBind()` and `viewer.load(viewer.documentPath, null)`.

---

## 4. How It Actually Works (Data Flows)

### Flow 1: DocumentLoad controls page organizer open state

`DocumentLoad(documentLoad) → documentLoad()`
→ `viewer = document.getElementById('pdfviewer').ej2_instances[0]`
→ if `isInitialLoading`:
- `viewer.isPageOrganizerOpen = true`
- set `isInitialLoading = false`
→ else:
- `viewer.isPageOrganizerOpen = false`

- **Entry point:** `documentLoad()` in Views/PdfViewer/OrganizePages.cshtml

---

### Flow 2: serviceUrl toggle reload

`UI triggers change(args) → change(args)`
→ `viewer = document.getElementById('pdfviewer').ej2_instances[0]`
→ if `args.checked`: `viewer.serviceUrl = ''` else `viewer.serviceUrl = '@serviceUrl'`
→ `viewer.dataBind()`
→ `viewer.load(viewer.documentPath, null)`

- **Entry point:** `change(args)` in Views/PdfViewer/OrganizePages.cshtml

---

## 5. Where to Start Debugging (Entry Points)

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `documentLoad()` | Views/PdfViewer/OrganizePages.cshtml | Organizer opens repeatedly or never opens | `isInitialLoading` and DocumentLoad events | Sets `viewer.isPageOrganizerOpen` and toggles `isInitialLoading`. |
| `change(args)` | Views/PdfViewer/OrganizePages.cshtml | serviceUrl toggle doesn’t reload | `args.checked` | Updates `viewer.serviceUrl`, calls `viewer.dataBind()` and `viewer.load(...)`. |

---

## 6. Public Settings / API

| Property | Type | Default | What it controls |
|---|---|---|---|
| `viewer.isPageOrganizerOpen` | `boolean` | — | Opens/closes the page organizer UI. |
| `viewer.serviceUrl` | `string` | — | Backend base used by viewer service operations. |

---

## 7. Testing Checklist

- [ ] First load opens organizer — Manual test: open page; confirm organize pages UI opens.
- [ ] Refresh/reload hides organizer — Manual test: reload page and confirm state behavior based on `isInitialLoading`.
- [ ] serviceUrl toggle reload — Manual test: toggle UI and confirm the PDF reloads.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §2, §3, §4, §5, §6 | Views/PdfViewer/OrganizePages.cshtml | Created spec for Organize Pages sample. |

---

## 9. Technical Details

### Main files:
- Views/PdfViewer/OrganizePages.cshtml

### Notable configuration:
- `PageOrganizerSettings(showImageZoomingSlider = true)`
- PDF loaded via `DocumentPath('https://cdn.syncfusion.com/content/pdf/pdf-succinctly.pdf')`
