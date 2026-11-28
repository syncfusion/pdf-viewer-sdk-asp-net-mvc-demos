# Read-Only — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/ReadOnly.cshtml

---

## 1. Purpose

This module configures the Syncfusion EJ2 PDF Viewer to display a PDF and restrict user edits by locking annotation behavior and marking form fields as read-only. It is not responsible for authentication/authorization; it only enforces read-only behavior inside the viewer.

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `viewer.serviceUrl` | `string` | `change(args)` | `change(args)` | Toggles whether viewer operations use a server endpoint (`@serviceUrl`) or run without service integration (`''`). |
| `viewer.contextMenuOption` | `string` | `documentLoad()` | `documentLoad()` | Disables context menu functionality by setting it to `'None'`. |
| `viewer.enablePageOrganizer` | `boolean` | `documentLoad()` | `documentLoad()` | Turns off the page organizer UI when set to `false`. |
| Form field `isReadOnly` | `boolean` | `documentLoad()` via `updateFormField(...)` | `documentLoad()` | Makes each retrieved form field read-only by updating the field model with `{ isReadOnly: true }`. |

---

## 3. How It Should Work (Requirements)

### Requirement: Render PDF in read-only mode

Users should see a PDF displayed where annotations and form fields cannot be edited.

#### Scenario: Document is loaded and read-only enforcement runs
- **GIVEN** the page is opened and the PDF viewer instantiates with a restricted-form document
- **WHEN** the viewer invokes the `documentLoad()` callback
- **THEN** `viewer.contextMenuOption` is set to `'None'`
- **AND** `viewer.enablePageOrganizer` is set to `false`
- **AND** the sample calls `viewer.retrieveFormFields()` and updates every field using `viewer.formDesignerModule.updateFormField(...)` with `{ isReadOnly: true }`.

#### Scenario: Optional serviceUrl toggle occurs
- **GIVEN** the viewer is rendered and a UI element triggers `change(args)`
- **WHEN** `args.checked` is `true`
- **THEN** `viewer.serviceUrl` becomes `''`, the viewer rebinds, and the document is reloaded.
- **AND WHEN** `args.checked` is `false`
- **THEN** `viewer.serviceUrl` becomes `@serviceUrl`, then the viewer rebinds and reloads.

---

## 4. How It Actually Works (Data Flows)

### Flow 1: Enforce read-only UI and form fields on load

```
Page renders → Html.EJS().PdfViewer(...)
  .DocumentPath(...) → .ResourceUrl(...) → .EnableStickyNotesAnnotation(false)
  → .DocumentLoad("documentLoad") → .AnnotationSettings(annotationSettings)
  → .ToolbarSettings(...) → .EnableAnnotationToolbar(false)
  → .EnableDownload(false) → .Render()
  → viewer initializes → documentLoad() runs
  → viewer.contextMenuOption = 'None'
  → viewer.enablePageOrganizer = false
  → viewer.retrieveFormFields()
  → for-loop → viewer.formDesignerModule.updateFormField(viewer.formFieldCollections[x], { isReadOnly: true })
```

- **Entry point:** Views/PdfViewer/ReadOnly.cshtml
- **Important flags:** none (viewer flags are set in `documentLoad()`)
- **Special notes:** The sample assumes `viewer.formDesignerModule` and `viewer.formFieldCollections` are available after `Render()` and before/at `documentLoad()`.

---

### Flow 2: Toggle serviceUrl and reload

```
UI triggers change(args) → get viewer from document.ej2_instances[0]
  → viewer.serviceUrl updated ('' or '@serviceUrl')
  → viewer.dataBind() → viewer.load(viewer.documentPath, null)
```

- **Entry point:** `change(args)` in Views/PdfViewer/ReadOnly.cshtml
- **Important flags:** `args.checked`
- **Special notes:** The viewer reload uses `viewer.documentPath`.

---

## 5. Where to Start Debugging (Entry Points)

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `documentLoad()` | Views/PdfViewer/ReadOnly.cshtml | Read-only enforcement does not apply to form fields or UI | viewer instance ready | Sets `viewer.contextMenuOption`, disables page organizer, retrieves form fields, and updates each with `{ isReadOnly: true }`. |
| `change(args)` | Views/PdfViewer/ReadOnly.cshtml | Service integration toggle doesn’t reload or doesn’t switch endpoints | `args.checked` | Updates `viewer.serviceUrl`, calls `viewer.dataBind()`, then calls `viewer.load(viewer.documentPath, null)`. |

---

## 6. Public Settings / API

| Property | Type | Default | What it controls |
|---|---|---|---|
| `DocumentPath` | `string` | https://cdn.syncfusion.com/content/pdf/restricted-formfield.pdf | Source URL of the PDF shown in the viewer. |
| `ResourceUrl` | `string` | https://cdn.syncfusion.com/ej2/23.2.6/dist/ej2-pdfviewer-lib | URL of the viewer library resources. |
| `EnableStickyNotesAnnotation(false)` | `boolean` | `false` | Disables sticky note annotations. |
| `DocumentLoad("documentLoad")` | `callback` | `documentLoad` | Callback invoked after document load to enforce read-only state. |
| `AnnotationSettings(annotationSettings)` with `IsLock = true` | `PdfViewerAnnotationSettings` | `IsLock = true` | Locks annotation behavior. |
| `EnableAnnotationToolbar(false)` | `boolean` | `false` | Hides annotation toolbar. |
| `EnableDownload(false)` | `boolean` | `false` | Disables download action in the viewer. |
| `viewer.serviceUrl` | `string` | (runtime-dependent) | Toggles service API integration for operations. |

---

## 7. Testing Checklist

- [ ] Read-only UI enforcement — Manual test: open the page; verify context menu is disabled and page organizer is not available.
- [ ] Read-only form fields — Manual test: load the restricted-formfield PDF; verify all form fields cannot be edited.
- [ ] ServiceUrl toggle reload — Manual test: trigger the UI calling `change(args)`; verify `viewer.load(viewer.documentPath, null)` reloads the same document.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §2, §3, §4, §5, §6 | Views/PdfViewer/ReadOnly.cshtml | Created spec for Read-Only sample. |

---

## 9. Technical Details

### Main files:
- Views/PdfViewer/ReadOnly.cshtml

### Depends on:
- CDN EJ2 PDF Viewer library (`ResourceUrl`)
- Form designer module functionality used via `viewer.formDesignerModule.updateFormField(...)`

### Known issues:
- If `documentLoad()` runs before form designer module initialization, `viewer.formDesignerModule` may be undefined; verify callback timing.

### Environment notes:
- Standalone rendering uses CDN `DocumentPath`. Optional service integration is only enabled when `viewer.serviceUrl` is set via `change(args)`.
