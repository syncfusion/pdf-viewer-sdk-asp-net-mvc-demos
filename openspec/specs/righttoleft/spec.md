# Right To Left — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/RightToLeft.cshtml

---

## 1. Purpose

This module demonstrates Right-to-Left (RTL) localization with the Syncfusion EJ2 PDF Viewer by enabling RTL mode, setting the locale to `ar-AE`, and configuring a localized author name when the document is loaded. It also supports optional `viewer.serviceUrl` toggling with reload.

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `viewer.annotationSettings.author` | `string` | `documentLoad()` | — | Author displayed for created annotations in RTL locale. |
| `viewer.serviceUrl` | `string` | `change(args)` | `change(args)` | Switches between standalone (`''`) and server (`@serviceUrl`) behavior. |

---

## 3. How It Should Work (Requirements)

### Requirement: Configure author in documentLoad

When the PDF loads, the sample should set the annotation author to the Arabic value.

#### Scenario: documentLoad applies RTL annotation author
- **GIVEN** the PDF viewer is initialized with `EnableRtl(true)` and `Locale('ar-AE')`
- **WHEN** `DocumentLoad(documentLoad)` fires
- **THEN** `documentLoad()` sets `viewer.annotationSettings.author = 'مقبول'`.

---

### Requirement: serviceUrl toggle reloads viewer

The viewer should reload using the updated `serviceUrl`.

#### Scenario: Toggle checked/unchecked
- **GIVEN** `args.checked` from the UI
- **WHEN** `change(args)` runs
- **THEN** set `viewer.serviceUrl = ''` when checked, otherwise set `viewer.serviceUrl = '@serviceUrl'`
- **AND THEN** call `viewer.dataBind()` and `viewer.load(viewer.documentPath, null)`.

---

## 4. How It Actually Works (Data Flows)

### Flow 1: Apply author translation on DocumentLoad

`DocumentLoad(documentLoad) → documentLoad()`
→ `viewer = document.getElementById('pdfviewer').ej2_instances[0]`
→ `viewer.annotationSettings.author = 'مقبول'`

- **Entry point:** `documentLoad()` in Views/PdfViewer/RightToLeft.cshtml

---

### Flow 2: Reload after serviceUrl update

`UI triggers change(args) → change(args)`
→ get `viewer` instance
→ set `viewer.serviceUrl` based on `args.checked`
→ `viewer.dataBind()`
→ `viewer.load(viewer.documentPath, null)`

- **Entry point:** `change(args)` in Views/PdfViewer/RightToLeft.cshtml

---

## 5. Where to Start Debugging (Entry Points)

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `documentLoad()` | Views/PdfViewer/RightToLeft.cshtml | Annotation author is not Arabic | RTL page load | Sets `viewer.annotationSettings.author`. |
| `change(args)` | Views/PdfViewer/RightToLeft.cshtml | serviceUrl toggle doesn’t reload or uses wrong backend | `args.checked` | Updates `viewer.serviceUrl`, calls `viewer.dataBind()`, reloads document. |

---

## 6. Public Settings / API

| Property | Type | Default | What it controls |
|---|---|---|---|
| `viewer.annotationSettings.author` | `string` | — | Annotation author metadata. |
| `viewer.serviceUrl` | `string` | — | Backend base used for viewer operations. |

---

## 7. Testing Checklist

- [ ] RTL rendering — Manual test: open page and verify Arabic UI strings appear.
- [ ] Author applied — Manual test: create an annotation and confirm author metadata shows expected Arabic value.
- [ ] serviceUrl toggle reload — Manual test: toggle UI and ensure the PDF reloads.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §2, §3, §4, §5, §6 | Views/PdfViewer/RightToLeft.cshtml | Created spec for Right To Left sample. |

---

## 9. Technical Details

### Main files:
- Views/PdfViewer/RightToLeft.cshtml

### Notable settings:
- `EnableRtl(true)` and `Locale('ar-AE')`
- RTL localization loaded via `ej.base.L10n.load({ 'ar-AE': { 'PdfViewer': { ... }}})`
