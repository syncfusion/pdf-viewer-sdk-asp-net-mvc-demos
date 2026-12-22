# Redaction — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/Redaction.cshtml

---

## 1. Purpose

This module demonstrates enabling the PDF Viewer redaction toolbar and supporting user redaction workflows using the EJ2 PDF Viewer redaction editing UI. It is not responsible for server-side redaction persistence.

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| Redaction toolbar visibility | `boolean` | `documentLoad()` | none | Controls whether the redaction toolbar is shown via `viewer.toolbar.showRedactionToolbar(true)`. |

---

## 3. How It Should Work (Requirements)

### Requirement: Show redaction editing toolbar after document load

Users should see the redaction tools available in the toolbar once the PDF is loaded.

#### Scenario: documentLoad enables redaction toolbar
- **GIVEN** the PDF viewer instantiates with redaction-enabled toolbarItems
- **WHEN** `documentLoad()` runs
- **THEN** `viewer.toolbar.showRedactionToolbar(true)` is called to display the redaction toolbar.

---

## 4. How It Actually Works (Data Flows)

### Flow 1: Enable redaction toolbar on load

```
PdfViewer instantiation → DocumentLoad("documentLoad") → documentLoad()
  → viewer = document.getElementById('pdfviewer').ej2_instances[0]
  → viewer.toolbar.showRedactionToolbar(true)
```

- **Entry point:** `documentLoad()`

---

## 5. Where to Start Debugging (Entry Points)

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `documentLoad()` | Views/PdfViewer/Redaction.cshtml | Redaction toolbar isn’t visible | none | Calls `viewer.toolbar.showRedactionToolbar(true)`. |

---

## 6. Public Settings / API

| Property | Type | Default | What it controls |
|---|---|---|---|
| `DocumentLoad("documentLoad")` | `callback` | `documentLoad` | Callback that enables redaction toolbar. |
| `ToolbarSettings(... ToolbarItems=...)` | `object` | includes `RedactionEditTool` | Ensures redaction tool buttons exist in toolbar. |

---

## 7. Testing Checklist

- [ ] Redaction toolbar appears — Manual test: open page; confirm redaction tools are displayed.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §2, §3, §4, §5, §6 | Views/PdfViewer/Redaction.cshtml | Created spec for Redaction sample. |

---

## 9. Technical Details

### Main files:
- Views/PdfViewer/Redaction.cshtml

### Depends on:
- EJ2 PDF Viewer toolbar API `viewer.toolbar.showRedactionToolbar(true)`

### Environment notes:
- Standalone mode uses CDN `DocumentPath`.
