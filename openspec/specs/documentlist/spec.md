# Document List — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/DocumentList.cshtml

---

## 1. Purpose

This module displays a list of available documents in a table and lets users open a selected PDF in an EJ2 PDF Viewer inside an EJ2 Dialog. It is not responsible for storing document files; it only consumes the ViewData data source and reconfigures the viewer into View or Edit mode.

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `dialogObj` | `EJ2 Dialog instance` | `created()` | `dlgButtonClick()` / dialog lifecycle | Holds the dialog instance used to show/hide the document viewer. |
| `mode` | `string` | `commandClick(args)` | `commandClick(args)` | Controls whether the opened document is in `"View"` or `"Edit"` configuration. |
| `viewer.serviceUrl` | `string` | `change(args)` | `change(args)` | Controls whether viewer operations use an API endpoint (`@serviceUrl`) or run without service integration (`''`). |
| `pdfViewer.enablePageOrganizer` | `boolean` | `documentLoaded()` | `documentLoaded()` | Enables/disables the page organizer depending on `mode`. |
| `viewer.*FieldSettings` (text/radio/dropdown/checkbox/etc.) | `object` | `commandClick(args)` | `commandClick(args)` | Configures read-only vs editable behavior for form fields based on selected mode. |
| `viewer.contextMenuOption` | `string` | `commandClick(args)` | `commandClick(args)` | Disables context menu in View mode (`"None"`) and enables it in Edit mode (`"Block"`). |
| `viewer.annotationSettings.isLock` | `boolean` | `commandClick(args)` | `commandClick(args)` | Locks annotations in View mode (`isLock: true`) and unlocks them in Edit mode (`isLock: false`). |

---

## 3. How It Should Work (Requirements)

### Requirement: Select a document and open it in a modal viewer

Users should see a document list and open the selected PDF in a dialog with correct View/Edit configuration.

#### Scenario: View a document
- **GIVEN** the user clicks the “View” action for a specific row
- **WHEN** `commandClick({ mode: 'View', Document, FileName })` executes
- **THEN** the dialog header becomes the selected file name
- **AND** the viewer field settings are configured with `isReadOnly: true`
- **AND** `viewer.contextMenuOption` is set to `"None"`
- **AND** `viewer.annotationSettings = { isLock: true , author: 'Guest' }`
- **AND** `viewer.enableStickyNotesAnnotation = false`
- **AND** `viewer.isFormDesignerToolbarVisible = false` and `viewer.isAnnotationToolbarVisible = false`
- **AND** the dialog is shown via `dialogObj.show()`.

#### Scenario: Edit a document
- **GIVEN** the user clicks the “Edit” action for a specific row
- **WHEN** `commandClick({ mode: 'Edit', Document, FileName })` executes
- **THEN** the viewer field settings are configured with `isReadOnly: false`
- **AND** `viewer.contextMenuOption` is set to `"Block"`
- **AND** `viewer.annotationSettings = { isLock: false , author: 'Guest' }`
- **AND** sticky notes are enabled and toolbars are configured for edit (including annotation and form designer toolbars)
- **AND** the dialog is shown via `dialogObj.show()`.

#### Scenario: Page organizer visibility follows mode
- **GIVEN** the dialog’s PDF viewer has loaded a document
- **WHEN** `documentLoaded()` runs
- **THEN** `pdfViewer.enablePageOrganizer` is set to `false` when `mode == "View"`
- **AND** `pdfViewer.enablePageOrganizer` is set to `true` otherwise.

---

## 4. How It Actually Works (Data Flows)

### Flow 1: Dialog open and viewer configuration (View/Edit)

```
User clicks View/Edit button → commandClick(args)
  → set Grid hidden via document.getElementById('Grid').style.display = 'none'
  → mode = "View" or "Edit"
  → viewer.<fieldSettings>.isReadOnly = true/false (text/radio/dropdown/checkbox/signature/listbox/password/initial)
  → viewer.contextMenuOption = "None" or "Block"
  → viewer.annotationSettings = { isLock: true/false, author: 'Guest' }
  → viewer.enableStickyNotesAnnotation = false/true
  → viewer.isFormDesignerToolbarVisible / viewer.isAnnotationToolbarVisible set based on mode
  → viewer.toolbarSettings set based on mode (toolbarItems and annotationToolbarItems/formDesignerToolbarItems in Edit)
  → dialogObj.show() → viewer.dataBind() → viewer.documentPath = filePath
```

- **Entry point:** `commandClick(args)` in Views/PdfViewer/DocumentList.cshtml
- **Important flags:** `mode` and `args.mode`
- **Special notes:** The code sets `viewer.documentPath = filePath` after `viewer.dataBind()` and does not explicitly call `viewer.load(...)`.

---

### Flow 2: Enforce page organizer based on loaded document

```
PdfViewer inside Dialog triggers DocumentLoad("documentLoaded") → documentLoaded()
  → pdfViewer = document.getElementById('pdfviewer').ej2_instances[0]
  → if (mode == "View") pdfViewer.enablePageOrganizer = false
  → else pdfViewer.enablePageOrganizer = true
```

- **Entry point:** `documentLoaded()` in Views/PdfViewer/DocumentList.cshtml
- **Important flags:** `mode`
- **Special notes:** `mode` is expected to be set by `commandClick(args)` before the dialog viewer loads.

---

### Flow 3: Dialog visibility state management

```
Dialog lifecycle events → created() → dialogObj.hide()
Open event: dialogOpen() → Grid hidden
Close event: dialogClose() → Grid shown
Button click: dlgButtonClick() → dialogObj.hide() → Grid shown
```

- **Entry point:** `created()`, `dialogOpen()`, `dialogClose()`, `dlgButtonClick()` in Views/PdfViewer/DocumentList.cshtml
- **Important flags:** none
- **Special notes:** Grid visibility toggles are direct DOM style updates.

---

## 5. Where to Start Debugging (Entry Points)

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `commandClick(args)` | Views/PdfViewer/DocumentList.cshtml | Viewer opens in wrong mode or fields aren’t read-only as expected | `args.mode`, `args.Document`, `args.FileName` | Applies View/Edit configuration, shows the dialog, calls `viewer.dataBind()`, and updates `viewer.documentPath`. |
| `documentLoaded()` | Views/PdfViewer/DocumentList.cshtml | Page organizer is enabled/disabled incorrectly after load | global `mode` | Sets `pdfViewer.enablePageOrganizer` based on `mode`. |
| `change(args)` | Views/PdfViewer/DocumentList.cshtml | serviceUrl toggle doesn’t affect viewer operations | `args.checked` | Sets `viewer.serviceUrl` to `''` or `@serviceUrl`. |
| `dialogOpen()` | Views/PdfViewer/DocumentList.cshtml | Grid visibility doesn’t change on dialog open | dialog open event | Hides the Grid by setting `Grid` style display to `'none'`. |
| `dialogClose()` | Views/PdfViewer/DocumentList.cshtml | Grid visibility doesn’t change on dialog close | dialog close event | Shows the Grid by setting `Grid` style display to `'block'`. |

---

## 6. Public Settings / API

| Property | Type | Default | What it controls |
|---|---|---|---|
| Dialog `Open("dialogOpen")` / `Close("dialogClose")` / `Created("created")` | `callback` | `dialogOpen/dialogClose/created` | Controls when the Grid is shown/hidden and captures the dialog instance. |
| PDF Viewer `DocumentLoad("documentLoaded")` | `callback` | `documentLoaded` | Enforces `enablePageOrganizer` based on `mode`. |
| PDF Viewer `ResourceUrl(...)` | `string` | https://cdn.syncfusion.com/ej2/23.2.6/dist/ej2-pdfviewer-lib | Loads PDF viewer library resources. |
| `viewer.serviceUrl` | `string` | (runtime-dependent) | Toggle for service integration in `change(args)`. |

---

## 7. Testing Checklist

- [ ] View flow — Manual test: click “View”; verify dialog opens, fields are read-only, context menu is disabled, and `pdfViewer.enablePageOrganizer` is `false` after document load.
- [ ] Edit flow — Manual test: click “Edit”; verify dialog opens with editable field settings, context menu enabled, and `pdfViewer.enablePageOrganizer` is `true` after load.
- [ ] Dialog lifecycle — Manual test: close dialog; verify Grid becomes visible.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §2, §3, §4, §5, §6 | Views/PdfViewer/DocumentList.cshtml | Created spec for Document List sample. |

---

## 9. Technical Details

### Main files:
- Views/PdfViewer/DocumentList.cshtml

### Depends on:
- ViewData dataSource for the document list rows
- EJ2 Dialog and EJ2 PdfViewer client resources loaded via `ResourceUrl`

### Known issues:
- The `commandClick(args)` flow assigns `viewer.documentPath` after `viewer.dataBind()` and does not call `viewer.load(...)` explicitly; behavior depends on PdfViewer property change handling.

### Environment notes:
- Standalone behavior uses CDN viewer resources and does not require `serviceUrl` unless a UI element triggers `change(args)`.
