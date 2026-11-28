# Annotations — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/Annotations.cshtml

---

## 1. Purpose

This module demonstrates creating a variety of annotations programmatically on document load (markup, shapes, measurements, free text, stamps, handwritten signature, ink, and sticky notes) using the EJ2 PDF Viewer `annotation.addAnnotation(...)` API. It is not responsible for user-driven annotation editing persistence.

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `args.documentName` (in `documentLoad(arg)`) | `string` | `documentLoad(arg)` event arg | next load | Determines whether the programmatic annotation set runs for annotations-v2.pdf. |
| `viewer.serviceUrl` | `string` | `change(args)` | `change(args)` | Toggles service integration endpoint (`@serviceUrl`) or disables it (`''`). |
| Annotation lock flags | `boolean` | `annotation.addAnnotation(...)` options | none | Some added annotations set `isLock` (e.g., FreeText has `isLock: false`, StickyNotes has `isLock: false`). |

---

## 3. How It Should Work (Requirements)

### Requirement: Add predefined annotations on initial document load

Users should see multiple annotation types appear in the loaded PDF.

#### Scenario: documentLoad runs for annotations-v2.pdf
- **GIVEN** the PDF viewer loads a document
- **WHEN** `documentLoad(arg)` executes and `arg.documentName === 'annotations-v2.pdf'`
- **THEN** the sample calls `viewer.annotation.addAnnotation(...)` repeatedly to add:
  - Highlight, Underline, Strikethrough, Squiggly
  - Line, Arrow, Rectangle, Circle, Polygon
  - Distance, Perimeter, Area, Radius, Volume
  - FreeText, Stamp variants, HandWrittenSignature variants, Ink, StickyNotes

#### Scenario: Optional serviceUrl toggle reloads viewer
- **GIVEN** a UI checkbox triggers `change(args)`
- **WHEN** `args.checked` is true
- **THEN** `viewer.serviceUrl = ''`, then `viewer.dataBind()` and `viewer.load(viewer.documentPath, null)`.

---

## 4. How It Actually Works (Data Flows)

### Flow 1: Add annotation set after document is loaded

```
PdfViewer instantiation → DocumentLoad("documentLoad") → documentLoad(arg)
  → viewer = document.getElementById('pdfviewer').ej2_instances[0]
  → if (arg.documentName === 'annotations-v2.pdf')
      → viewer.annotation.addAnnotation("Highlight", ...)
      → viewer.annotation.addAnnotation("Underline", ...)
      → viewer.annotation.addAnnotation("Strikethrough", ...)
      → viewer.annotation.addAnnotation("Squiggly", ...)
      → viewer.annotation.addAnnotation("Line", ...)
      → viewer.annotation.addAnnotation("Arrow", ...)
      → viewer.annotation.addAnnotation("Rectangle", ...)
      → viewer.annotation.addAnnotation("Circle", ...)
      → viewer.annotation.addAnnotation("Polygon", ...)
      → viewer.annotation.addAnnotation("Distance", ...)
      → viewer.annotation.addAnnotation("Perimeter", ...)
      → viewer.annotation.addAnnotation("Area", ...)
      → viewer.annotation.addAnnotation("Radius", ...)
      → viewer.annotation.addAnnotation("Volume", ...)
      → viewer.annotation.addAnnotation("FreeText", ...)
      → viewer.annotation.addAnnotation("Stamp", ..., "Approved")
      → viewer.annotation.addAnnotation("Stamp", ..., null, "SignHere")
      → viewer.annotation.addAnnotation("Stamp", ..., null, null, "Confidential")
      → viewer.annotation.addAnnotation("Stamp", ..., customStamps=[{customStampName, customStampImageSource}])
      → viewer.annotation.addAnnotation("HandWrittenSignature", ... Draw, Upload)
      → viewer.annotation.addAnnotation("HandWrittenSignature", ...)
      → viewer.annotation.addAnnotation("Initial", ... Draw, Upload)
      → viewer.annotation.addAnnotation("Ink", ...)
      → viewer.annotation.addAnnotation("StickyNotes", ...)
```

- **Entry point:** `documentLoad(arg)`
- **Important flags:** `arg.documentName`
- **Special notes:** Signature and initial annotations set `signatureItem` and use `path` strings containing base64 image/path data.

---

### Flow 2: Toggle serviceUrl and reload

```
UI triggers change(args) → viewer from ej2_instances[0]
  → viewer.serviceUrl = '' or '@serviceUrl'
  → viewer.dataBind()
  → viewer.load(viewer.documentPath, null)
```

---

## 5. Where to Start Debugging (Entry Points)

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `documentLoad(arg)` | Views/PdfViewer/Annotations.cshtml | Annotations not appearing or wrong document gating | `arg.documentName` | Retrieves viewer and adds annotations via `viewer.annotation.addAnnotation(...)` when documentName matches. |
| `change(args)` | Views/PdfViewer/Annotations.cshtml | ServiceUrl toggle doesn’t reload | `args.checked` | Sets `viewer.serviceUrl`, calls `viewer.dataBind()`, and reloads `viewer.load(viewer.documentPath, null)`. |

---

## 6. Public Settings / API

| Property | Type | Default | What it controls |
|---|---|---|---|
| `DocumentPath` | `string` | https://cdn.syncfusion.com/content/pdf/annotations-v2.pdf | Source PDF. |
| `ResourceUrl` | `string` | https://cdn.syncfusion.com/ej2/23.2.6/dist/ej2-pdfviewer-lib | Viewer library resources. |
| `DocumentLoad("documentLoad")` | `callback` | `documentLoad` | Callback used to programmatically add annotations. |
| `DownloadEnd("documentLoad")` | `callback` | `documentLoad` | Reuses the same callback name after download events. |
| `viewer.serviceUrl` | `string` | runtime-dependent | Toggle endpoint used in `change(args)`. |

---

## 7. Testing Checklist

- [ ] Initial annotations appear — Manual test: open page; verify highlight/underline/shape annotations visible.
- [ ] Document gating works — Manual test: ensure `arg.documentName` matches annotations-v2.pdf.
- [ ] ServiceUrl toggle reload — Manual test: trigger change(args); verify reload.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §2, §3, §4, §5, §6 | Views/PdfViewer/Annotations.cshtml | Created spec for Annotations sample. |

---

## 9. Technical Details

### Main files:
- Views/PdfViewer/Annotations.cshtml

### Depends on:
- EJ2 PDF Viewer annotation module via `viewer.annotation.addAnnotation(...)`

### Known issues:
- Programmatic annotation placement depends on hardcoded bounds/offset coordinates.

### Environment notes:
- Standalone uses CDN `DocumentPath`. Optional serviceUrl integration is toggled by `change(args)`. 
