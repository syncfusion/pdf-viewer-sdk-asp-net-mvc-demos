# Default Functionalities — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/Default.cshtml

---

## 1. Purpose

This module instantiates the Syncfusion EJ2 PDF Viewer in the browser for default PDF viewing and core interactions (navigation, zooming, selection, search, and printing) using a CDN-hosted document. It is not responsible for server-side annotation/signature persistence; any optional server integration is controlled via a runtime toggle that sets `viewer.serviceUrl`.

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `viewer.serviceUrl` | `string` | `change(args)` | `change(args)` | Controls whether the viewer routes operations through an API endpoint (`@serviceUrl`) or runs without service integration (`''`). |

---

## 3. How It Should Work (Requirements)

### Requirement: Load and operate PDF viewer with default features

Users should see a PDF rendered in the viewer with the built-in toolbar and standard interactions.

#### Scenario: Page loads with CDN document
- **GIVEN** the page is opened in the browser
- **WHEN** the Razor helper instantiates the PDF Viewer
- **THEN** the PDF is loaded from https://cdn.syncfusion.com/content/pdf/pdf-succinctly.pdf and displayed in the viewer.

#### Scenario: Toggle service integration (if the UI checkbox triggers `change(args)`)
- **GIVEN** the viewer is already rendered and a control triggers `change(args)` with `args.checked`
- **WHEN** `args.checked` is `true`
- **THEN** the code sets `viewer.serviceUrl = ''`, rebinds via `viewer.dataBind()`, and reloads via `viewer.load(viewer.documentPath, null)`.
- **AND WHEN** `args.checked` is `false`
- **THEN** the code sets `viewer.serviceUrl = '@serviceUrl'`, rebinds via `viewer.dataBind()`, and reloads via `viewer.load(viewer.documentPath, null)`.

---

## 4. How It Actually Works (Data Flows)

### Flow 1: Initial viewer instantiation and PDF render

```
Razor view render → Html.EJS().PdfViewer("pdfviewer")
  .DocumentPath(CDN pdf) → .ResourceUrl(CDN pdfviewer lib) → .Render()
  → PDF viewer initializes and loads document
```

- **Entry point:** Views/PdfViewer/Default.cshtml
- **Important flags:** none
- **Special notes:** The view also defines a `change(args)` function, but it only affects behavior when an external UI element triggers it.

---

### Flow 2: Toggle serviceUrl and reload

```
UI triggers change(args) → get viewer from document.ej2_instances[0]
  → viewer.serviceUrl updated ('' or '@serviceUrl')
  → viewer.dataBind() → viewer.load(viewer.documentPath, null)
```

- **Entry point:** `change(args)` in Views/PdfViewer/Default.cshtml
- **Important flags:** `args.checked`
- **Special notes:** The function reloads using `viewer.documentPath`, so the document content stays aligned with the configured `DocumentPath`.

---

## 5. Where to Start Debugging (Entry Points)

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `change(args)` | Views/PdfViewer/Default.cshtml | serviceUrl toggle doesn’t take effect or viewer doesn’t reload | `args.checked` | Sets `viewer.serviceUrl`, calls `viewer.dataBind()`, then reloads using `viewer.load(viewer.documentPath, null)`. |

---

## 6. Public Settings / API

| Property | Type | Default | What it controls |
|---|---|---|---|
| `DocumentPath` | `string` | https://cdn.syncfusion.com/content/pdf/pdf-succinctly.pdf | Source URL of the PDF shown in the viewer. |
| `ResourceUrl` | `string` | https://cdn.syncfusion.com/ej2/23.2.6/dist/ej2-pdfviewer-lib | URL of the EJ2 PDF Viewer library resources. |
| `viewer.serviceUrl` | `string` | (runtime-dependent) | API base used for viewer service operations when toggled by `change(args)`. |

---

## 7. Testing Checklist

- [ ] Initial viewer renders CDN document — Manual test: open the page; confirm the PDF renders and the toolbar is visible.
- [ ] ServiceUrl toggle reload — Manual test: trigger the UI that calls `change(args)`; confirm `serviceUrl` switches and the document reloads.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §2, §3, §4, §5, §6 | Views/PdfViewer/Default.cshtml | Created spec for Default Functionalities sample. |

---

## 9. Technical Details

### Main files:
- Views/PdfViewer/Default.cshtml

### Depends on:
- EJ2 PDF Viewer client resources loaded via `ResourceUrl`

### Known issues:
- If the UI that triggers `change(args)` is missing, `viewer.serviceUrl` will never be toggled by this sample.

### Environment notes:
- Standalone behavior uses CDN `DocumentPath`. Optional service integration is only enabled when `viewer.serviceUrl` is set to `@serviceUrl`.
