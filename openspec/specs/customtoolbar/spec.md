# Custom Toolbar — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/CustomToolbar.cshtml

---

## 1. Purpose

This module implements a highly customized toolbar experience for the EJ2 PDF Viewer, including navigation controls, annotation tools, form field insertion tools, stamp/signature menus, text search UI, and zoom/magnification controls. It is not responsible for server-side document persistence; it focuses on applying viewer configuration and invoking viewer APIs in response to toolbar/menu actions.

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `currentPageBox` | `DOM element` | `created()` | none | Input used to navigate to a specific page number. |
| `matchCase` / `prevMatchCase` | `boolean` | `checkBoxChanged(...)` and search init | search updates | Controls text search case sensitivity. |
| `isInkEnabled` | `boolean` | `ink()` / `disableInkAnnotation()` | `disableInkAnnotation()` | Tracks whether the Ink tool is currently active. |
| `searchActive` | `boolean` | `initiateTextSearch()` / `inputChange()` | `inputChange()` | Helps decide whether to clear search occurrences. |
| `filename` / `searchText` | `string` | `readFile(...)` / search init | none | Current file name and current search string. |
| `viewer.serviceUrl` | `string` | `change(args)` | `change(args)` | Toggles service endpoint (`@serviceUrl`) or disables it (`''`). |
| `pdfViewer.designerMode` | `boolean` | `textSelection()` / `panMode()` / `openEditAnnotation()` / `addEditFormFields()` | these functions | Controls whether the viewer is in designer mode for form field editing. |

---

## 3. How It Should Work (Requirements)

### Requirement: Toolbar actions correctly switch viewer modes and execute commands

Users should click toolbar buttons and see the corresponding viewer behavior (navigation, annotations, form fields, search, zoom, print, and save).

#### Scenario: Load document and initialize UI hooks
- **GIVEN** the page is opened
- **WHEN** the PDF viewer fires `Created("created")`
- **THEN** the sample captures `currentPageBox`, wires `fileUpload` change to `readFile`, and wires click/document events for search state.

#### Scenario: Click Text Selection tool
- **GIVEN** the viewer is displayed
- **WHEN** the user triggers `textSelection()`
- **THEN** the code calls `pdfViewer.interactionMode = 'TextSelection'` and enables `pdfViewer.enableTextSelection = true`, hiding edit toolbars and setting `pdfViewer.designerMode = false`.

#### Scenario: Perform text search
- **GIVEN** the user enters text and triggers search via UI
- **WHEN** `initiateTextSearch()` runs
- **THEN** it toggles prev/next buttons and calls `pdfViewer.textSearch.searchText(searchText, matchCase)`.

---

## 4. How It Actually Works (Data Flows)

### Flow 1: Initialize viewer and toolbar event wiring

```
Page renders → PdfViewer Created("created") → created()
  → currentPageBox = document.getElementById('currentPage')
  → fileUpload change → readFile
  → document.addEventListener('click', checkSearchActive)
  → currentPageBox.addEventListener('keypress', handler)
```

---

### Flow 2: Toggle service integration and reload document

```
UI triggers change(args) → viewer from ej2_instances[0]
  → viewer.serviceUrl = '' or '@serviceUrl'
  → viewer.dataBind() → viewer.load(viewer.documentPath, null)
```

---

### Flow 3: Annotation and mode switching from toolbar/menu

```
Toolbar/menu click → corresponding handler (e.g., textSelection(), panMode(), openEditAnnotation(), highlight(), ink(), addEditFormFields())
  → disableInkAnnotation()
  → pdfViewer.annotation.setAnnotationMode(...)
  → pdfViewer.interactionMode = 'TextSelection' or 'Pan'
  → pdfViewer.enableTextSelection = true / pdfViewer.enablePanMode = true
  → pdfViewer.designerMode = false/true
  → optionally show/hide editAnnotationToolbar / formFieldToolbar / textSearchToolbar
```

- **Entry point:** Handlers in Views/PdfViewer/CustomToolbar.cshtml
- **Important flags:** `isInkEnabled`, `pdfViewer.designerMode`

---

### Flow 4: Text search UI execution

```
Search UI action → searchClickHandler() / initiateTextSearch() / nextTextSearch() / previousTextSearch() / inputChange()
  → pdfViewer.textSearch.cancelTextSearch()
  → pdfViewer.textSearch.searchText(searchText, matchCase)
  → pdfViewer.textSearchModule.searchNext() / searchPrevious()
  → pdfViewer.viewerBase.clearAllTextSearchOccurrences()
```

---

### Flow 5: Navigation and viewing actions

```
Toolbar click → previousClicked() / nextClicked() / pageFitClicked() / zoomInClicked() / zoomOutClicked() / pageChanged()
  → pdfViewer.navigation.goToPreviousPage()
  → pdfViewer.navigation.goToNextPage()
  → pdfViewer.magnification.fitToPage()
  → pdfViewer.magnification.zoomIn()
  → pdfViewer.magnification.zoomOut()
  → pdfViewer.currentPageNumber used to update UI via updatePageNavigation()
```

---

### Flow 6: Save and print

```
Toolbar click → saveClicked() / printClicked()
  → pdfViewer.download()
  → pdfViewer.print.print()
```

---

## 5. Where to Start Debugging (Entry Points)

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `created()` | Views/PdfViewer/CustomToolbar.cshtml | Toolbar UI doesn’t initialize or buttons don’t respond | page load | Sets current page input, wires file and search events. |
| `change(args)` | Views/PdfViewer/CustomToolbar.cshtml | ServiceUrl toggle doesn’t reload | checkbox state | Switches `viewer.serviceUrl`, calls `viewer.dataBind()`, then `viewer.load(...)`. |
| `textSelection()` / `panMode()` | Views/PdfViewer/CustomToolbar.cshtml | Interaction mode doesn’t switch correctly | tool click | Sets `pdfViewer.interactionMode` and enables relevant flags; hides toolbars. |
| `initiateTextSearch()` | Views/PdfViewer/CustomToolbar.cshtml | Search results don’t show or wrong match case used | search input | Calls `pdfViewer.textSearch.searchText(searchText, matchCase)` and toggles buttons. |
| `saveClicked()` / `printClicked()` | Views/PdfViewer/CustomToolbar.cshtml | Save/print doesn’t work | button click | Calls `pdfViewer.download()` and `pdfViewer.print.print()`. |

---

## 6. Public Settings / API

| Property | Type | Default | What it controls |
|---|---|---|---|
| `PdfViewer("pdfviewer").DocumentPath(...)` | `string` | https://cdn.syncfusion.com/content/pdf/hive-succinctly.pdf | Source of the document to view. |
| `PdfViewer(...).ResourceUrl(...)` | `string` | https://cdn.syncfusion.com/ej2/23.2.6/dist/ej2-pdfviewer-lib | Loads viewer resources. |
| `Created("created")` / `DocumentLoad("documentLoaded")` / `PageChange("pageChanged")` | `callback` | corresponding functions | Hooks for UI updates and viewer state. |
| `viewer.serviceUrl` | `string` | runtime-dependent | Service integration toggle in `change(args)`. |

---

## 7. Testing Checklist

- [ ] Initial load — verify toolbars and search UI are in expected initial state.
- [ ] Navigation controls — verify previous/next/page navigation works.
- [ ] Text selection mode — verify interaction mode and toolbars match expected behavior.
- [ ] Text search — verify `searchText` and `matchCase` interactions.
- [ ] Save/Print — verify `pdfViewer.download()` and `pdfViewer.print.print()`.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §2, §3, §4, §5, §6 | Views/PdfViewer/CustomToolbar.cshtml | Created spec for Custom Toolbar sample. |

---

## 9. Technical Details

### Main files:
- Views/PdfViewer/CustomToolbar.cshtml

### Depends on:
- EJ2 PdfViewer client resources via `ResourceUrl`
- EJ2 PDF viewer modules referenced in code: `annotation`, `annotationModule`, `viewerBase`, `navigation`, `textSearchModule`, `magnification`, `print`, and `formDesignerModule`.

### Known issues:
- `updateZoomButtons()` contains a reference to `viewer.zoomPercentage` (variable name may mismatch viewer instance naming).

### Environment notes:
- Standalone behavior uses CDN document via `DocumentPath`. Service behavior can be toggled at runtime by `change(args)`.
