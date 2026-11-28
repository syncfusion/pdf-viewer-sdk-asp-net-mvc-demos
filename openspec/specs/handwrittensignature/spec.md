# Handwritten Signature — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/HandwrittenSignature.cshtml

---

## 1. Purpose

This module configures the PDF Viewer to enter handwritten signature annotation mode when the document first loads, using `viewer.annotation.setAnnotationMode('HandWrittenSignature')`. It is not responsible for server-side signature validation.

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `isInitialLoading` | `boolean` | `documentLoad()` | none | Ensures the signature mode is set only once during initial load. |
| `viewer.serviceUrl` | `string` | `change(args)` | `change(args)` | Toggles service endpoint (`@serviceUrl`) or disables (`''`). |

---

## 3. How It Should Work (Requirements)

### Requirement: Enter handwritten signature mode on initial load

Users should see the viewer ready to draw a handwritten signature.

#### Scenario: Initial document load sets annotation mode
- **GIVEN** the page loads with handwritten signature PDF
- **WHEN** `documentLoad()` is invoked and `isInitialLoading` is `true`
- **THEN** `viewer.annotation.setAnnotationMode('HandWrittenSignature')` is called
- **AND** `isInitialLoading` becomes `false`.

---

## 4. How It Actually Works (Data Flows)

### Flow 1: DocumentLoad sets signature mode once

```
PdfViewer .DocumentLoad("documentLoad") → documentLoad()
  → viewer = document.getElementById('pdfviewer').ej2_instances[0]
  → if (isInitialLoading) viewer.annotation.setAnnotationMode('HandWrittenSignature')
  → isInitialLoading = false
```

### Flow 2: Optional serviceUrl toggle and reload

```
UI triggers change(args) → viewer from ej2_instances
  → viewer.serviceUrl = '' or '@serviceUrl'
  → viewer.dataBind() → viewer.load(viewer.documentPath, null)
```

---

## 5. Where to Start Debugging (Entry Points)

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `documentLoad()` | Views/PdfViewer/HandwrittenSignature.cshtml | Signature mode not activated on first load | viewer instance | Calls `viewer.annotation.setAnnotationMode('HandWrittenSignature')` and flips `isInitialLoading`. |
| `change(args)` | Views/PdfViewer/HandwrittenSignature.cshtml | serviceUrl toggle doesn’t apply | `args.checked` | Sets `viewer.serviceUrl`, then calls `viewer.dataBind()` and `viewer.load(...)`. |

---

## 6. Public Settings / API

| Property | Type | Default | What it controls |
|---|---|---|---|
| `DocumentPath` | `string` | https://cdn.syncfusion.com/content/pdf/handwritten-signature.pdf | Signature sample document URL. |
| `ResourceUrl` | `string` | https://cdn.syncfusion.com/ej2/23.2.6/dist/ej2-pdfviewer-lib | Viewer library resources URL. |
| `DocumentLoad("documentLoad")` | `callback` | documentLoad | Entry callback to set annotation mode. |
| `viewer.serviceUrl` | `string` | runtime-dependent | Optional service integration toggled by `change(args)`. |

---

## 7. Testing Checklist

- [ ] Signature mode on first load — Manual test: open page; verify handwritten signature tool is selected.
- [ ] ServiceUrl toggle — Manual test: trigger change(args) and verify reload.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §2, §3, §4, §5, §6 | Views/PdfViewer/HandwrittenSignature.cshtml | Created spec for HandwrittenSignature sample. |

---

## 9. Technical Details

### Main files:
- Views/PdfViewer/HandwrittenSignature.cshtml

### Depends on:
- EJ2 PDF Viewer `annotation` module via `viewer.annotation.setAnnotationMode(...)`

### Environment notes:
- Standalone document rendering via CDN `DocumentPath`. Optional server integration only if `viewer.serviceUrl` is set by `change(args)`.
