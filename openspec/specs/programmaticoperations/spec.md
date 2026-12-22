# Programmatic Operations — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/ProgrammaticOperations.cshtml

---

## 1. Purpose

This module demonstrates programmatic annotation operations inside the EJ2 PDF Viewer. On load, it adds multiple annotation types via API calls, then provides a UI to select, inspect, and update annotation properties (including moving/resizing). It is not responsible for server-side persistence of annotations; any server integration is only used indirectly through `viewer.serviceUrl` and optional file/image operations configured in the view.

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `viewer.serviceUrl` | `string` | `change(args)` | `change(args)` | Toggles whether viewer operations use a server endpoint (`@serviceUrl`) or run without service integration (`''`). |
| `totalPageCount` | `number` | `documentLoaded(e)` | — | Total pages computed from the loaded viewer (`viewer.pageCount`). |
| `selectedAnnotation.annotationSelected` | `boolean` | `AnnotationSelectedEvent(...)` | `AnnotationUnSelectedEvent(...)` | Whether an annotation is currently selected and the properties panel should reflect it. |
| `selectedAnnotation.annotationUnSelected` | `boolean` | `AnnotationSelectedEvent(...)` | `AnnotationUnSelectedEvent(...)` | Whether selection is inactive; used to decide when UI resets/properties refresh. |
| `isElementLoaded` | `boolean` | `resourcesLoaded(e)` | — | Indicates DOM element bindings are complete; used to avoid resetting properties too early. |
| `CurrentUpdateAnnotationID` | `string` | `AnnotationSelectedEvent(AnnotationSelectEventArgs)` | `AnnotationUnSelectedEvent(...)` | Current annotation identifier used by update and property flows. |
| `selectedAnnotationId` | `string` | `UpdateAnnotationPropertiesToPanel(args)` | — | Annotation id extracted from move/resize events to map to `viewer.annotationCollection`. |
| `selectedAnnotation.isLocked` | `boolean` | `onLockCheckedChange(args)` | `onLockCheckedChange(args)` | Controls locked state and allowed interactions for the selected annotation. |
| `selectedAnnotation.isReply` | `boolean` | `onReplyCheckedChange(args)` | `onReplyCheckedChange(args)` | Controls visibility of reply UI for comment threads. |

---

## 3. How It Should Work (Requirements)

### Requirement: Programmatically add annotations when the document loads
- **GIVEN** the PDF document finishes loading and the viewer fires `documentLoaded(e)`
- **WHEN** `e.documentName === 'annotations-v3.pdf'`
- **THEN** the code calls `viewer.annotation.addAnnotation(...)` repeatedly to insert highlights, marks, shapes, stamps, ink, and sticky notes.

### Requirement: Selecting an annotation updates the properties panel
- **GIVEN** the user selects an existing annotation in the viewer
- **WHEN** the viewer triggers `AnnotationSelectedEvent(AnnotationSelectEventArgs)`
- **THEN** the viewer enables the comment panel (`viewer.enableCommentPanel = true`)
- **AND THEN** the code finds the selected annotation in `viewer.annotationCollection`
- **AND THEN** `updatePropertiesToPanel(...)` updates all UI controls and `viewControl()` adjusts which actions are enabled.

### Requirement: Moving/resizing updates the properties panel to match
- **GIVEN** the user moves or resizes a selected annotation
- **WHEN** the viewer triggers `UpdateAnnotationPropertiesToPanel(args)`
- **THEN** the code maps `args.annotationId` back to a matching entry in `viewer.annotationCollection`
- **AND THEN** calls `updatePropertiesToPanel(viewer.annotationCollection[index])` so the panel shows the new coordinates/dimensions.

### Requirement: The Update button edits the selected annotation
- **GIVEN** an annotation is selected and `CurrentUpdateAnnotationID` is set
- **WHEN** the user clicks the Update button (`updateAnnotation()`).
- **THEN** the code uses `viewer.annotation.editAnnotation(updatedAnnotation)` with a modified object produced by `updateAnnotationSettings(...)`.

### Requirement: ServiceUrl checkbox reloads the viewer
- **GIVEN** a UI element toggles `change(args)` with `args.checked`
- **WHEN** `args.checked === true`
- **THEN** the code sets `viewer.serviceUrl = ''`, performs `viewer.dataBind()`, and reloads with `viewer.load(viewer.documentPath, null)`.
- **AND WHEN** `args.checked === false`
- **THEN** the code sets `viewer.serviceUrl = '@serviceUrl'`, performs `viewer.dataBind()`, and reloads the same document.

---

## 4. How It Actually Works (Data Flows)

### Flow 1: Initial document load → add predefined annotations

`PDF load completed → documentLoaded(e)`
→ `viewer = document.getElementById('pdfviewer').ej2_instances[0]`
→ `totalPageCount = viewer.pageCount`
→ page UI max is updated
→ if document name matches `annotations-v3.pdf`
→ multiple calls:
- `viewer.annotation.addAnnotation("Highlight", { bounds: ..., pageNumber: 1 })`
- `viewer.annotation.addAnnotation("Underline", { ... })`
- `viewer.annotation.addAnnotation("Strikethrough", { ... })`
- `viewer.annotation.addAnnotation("Squiggly", { ... })`
- `viewer.annotation.addAnnotation("Line", { offset/vertexPoints, pageNumber: 2 })`
- `viewer.annotation.addAnnotation("Arrow", { ... })`
- `viewer.annotation.addAnnotation("Rectangle", { offset/width/height, pageNumber: 2 })`
- `viewer.annotation.addAnnotation("Circle", { ... })`
- `viewer.annotation.addAnnotation("Polygon", { ... vertexPoints, pageNumber: 2 })`
- `viewer.annotation.addAnnotation("Distance" / "Perimeter" / "Area" / "Radius" / "Volume", { vertexPoints/offset/... })`
- `viewer.annotation.addAnnotation("FreeText", { offset, fontSize, fontFamily, defaultText, ... })`
- `viewer.annotation.addAnnotation("Stamp", { offset, pageNumber }, 'Approved'|'SignHere'|'Confidential')`
- `viewer.annotation.addAnnotation("Stamp", { offset, pageNumber, customStamps: [...] })`
- `viewer.annotation.addAnnotation("Ink", { offset, pageNumber, path: ... })`
- `viewer.annotation.addAnnotation("StickyNotes", { offset, pageNumber, isLock })`
→ `AnnotationUnSelectedEvent()` is invoked at the end to initialize panel state.

- **Entry point:** Views/PdfViewer/ProgrammaticOperations.cshtml → `documentLoaded(e)`
- **Important flags:** `totalPageCount`.
- **Special notes:** Annotation placement includes both shape bounds and vertex point arrays.

---

### Flow 2: Resources loaded → bind DOM controls to JS variables

`PDF viewer resources ready → resourcesLoaded(e)`
→ fetches each editor control instance via `document.getElementById(...).ej2_instances[0]`
→ sets `viewer = document.getElementById('pdfviewer').ej2_instances[0]`
→ sets `isElementLoaded = true`

- **Entry point:** Views/PdfViewer/ProgrammaticOperations.cshtml → `resourcesLoaded(e)`
- **Important flags:** `isElementLoaded`.
- **Special notes:** Multiple UI controls (numeric/text/checkbox/dropdown) are cached into variables used later by `updatePropertiesToPanel(...)` and edit flows.

---

### Flow 3: Annotation selection → panel refresh

`User selects annotation → AnnotationSelectedEvent(AnnotationSelectEventArgs)`
→ `viewer.enableCommentPanel = true`
→ `CurrentUpdateAnnotationID = AnnotationSelectEventArgs.annotationId`
→ finds the matching object inside `viewer.annotationCollection`
→ calls `updatePropertiesToPanel(viewer.annotationCollection[index])`
→ sets selection flags: `selectedAnnotation.annotationSelected = true`, `selectedAnnotation.annotationUnSelected = false`
→ calls `viewControl()` to enable/disable UI controls.

- **Entry point:** Views/PdfViewer/ProgrammaticOperations.cshtml → `AnnotationSelectedEvent(...)`
- **Important flags:** `CurrentUpdateAnnotationID`, `selectedAnnotation.annotationSelected`.

---

### Flow 4: Annotation move/resize → panel stays in sync

`Annotation moved/resized → UpdateAnnotationPropertiesToPanel(args)`
→ `selectedAnnotationId = args.annotationId`
→ scans `viewer.annotationCollection` for `annotationId === selectedAnnotationId`
→ calls `updatePropertiesToPanel(viewer.annotationCollection[index])`

- **Entry point:** Views/PdfViewer/ProgrammaticOperations.cshtml → `UpdateAnnotationPropertiesToPanel(args)`
- **Important flags:** `selectedAnnotationId`.

---

### Flow 5: Update button → compute edited object and call edit API

`User clicks Update → updateAnnotation()`
→ locates annotation in `viewer.annotationCollection` by `CurrentUpdateAnnotationID`
→ computes modified object using `updateAnnotationSettings(viewer.annotationCollection[index])`
→ calls `viewer.annotation.editAnnotation(updatedAnnotation)`
→ disables button via `document.getElementById('updateAnnotation').disabled = true`

- **Entry point:** Views/PdfViewer/ProgrammaticOperations.cshtml → `updateAnnotation()`
- **Important flags:** `CurrentUpdateAnnotationID`, `selectedAnnotation.*` (values used to rewrite `bounds`, `vertexPoints`, colors, opacity, lock/print/reply settings).

---

### Flow 6: Add new annotation → choose type and add via API

`User triggers addNewAnnotation() (UI event)
→ viewer.annotation.addAnnotation(selectedAnnotation.annotationType, currentAnnotationSettings)`

`addNewAnnotation()` uses a type switch:
- highlight-like types call `viewer.annotation.addAnnotation(...)`
- shape and text types call `viewer.annotation.addAnnotation(...)`
- line/arrow types ensure `selectedAnnotation.vertexPoints` is populated, then calls `viewer.annotation.addAnnotation(...)`
- polygon/perimeter/area/volume types populate default `vertexPoints` when empty, then calls `viewer.annotation.addAnnotation(...)`

- **Entry point:** Views/PdfViewer/ProgrammaticOperations.cshtml → `addNewAnnotation()`
- **Important flags:** `selectedAnnotation.annotationType`, `selectedAnnotation.vertexPoints`.

---

### Flow 7: serviceUrl toggle → rebind + reload

`UI checkbox toggles change(args)`
→ `viewer = document.getElementById('pdfviewer').ej2_instances[0]`
→ if checked: `viewer.serviceUrl = ''`
→ else: `viewer.serviceUrl = '@serviceUrl'`
→ `viewer.dataBind()`
→ `viewer.load(viewer.documentPath, null)`

- **Entry point:** Views/PdfViewer/ProgrammaticOperations.cshtml → `change(args)`
- **Important flags:** `args.checked`, `viewer.serviceUrl`.

---

## 5. Where to Start Debugging (Entry Points)

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `documentLoaded(e)` | Views/PdfViewer/ProgrammaticOperations.cshtml | annotations are missing after load | `e.documentName` | Adds predefined annotations using `viewer.annotation.addAnnotation(...)`. |
| `resourcesLoaded(e)` | Views/PdfViewer/ProgrammaticOperations.cshtml | property panel controls are blank or not updating | viewer resource lifecycle | Caches `ej2_instances` controls and sets `isElementLoaded = true`. |
| `AnnotationSelectedEvent(...)` | Views/PdfViewer/ProgrammaticOperations.cshtml | selecting an annotation doesn’t populate the panel | `AnnotationSelectEventArgs.annotationId` | Enables comment panel and calls `updatePropertiesToPanel(...)`. |
| `UpdateAnnotationPropertiesToPanel(args)` | Views/PdfViewer/ProgrammaticOperations.cshtml | moved/resized annotation doesn’t update panel coordinates | `args.annotationId` | Maps moved annotation id and refreshes UI using `updatePropertiesToPanel(...)`. |
| `updateAnnotation()` | Views/PdfViewer/ProgrammaticOperations.cshtml | Update button doesn’t change annotation | `CurrentUpdateAnnotationID` | Locates target annotation and calls `viewer.annotation.editAnnotation(updatedAnnotation)`. |
| `addNewAnnotation()` | Views/PdfViewer/ProgrammaticOperations.cshtml | “Add” creates wrong annotation type or wrong bounds | `selectedAnnotation.annotationType`, `selectedAnnotation.vertexPoints` | Calls `viewer.annotation.addAnnotation(type, settings)` with computed settings. |
| `change(args)` | Views/PdfViewer/ProgrammaticOperations.cshtml | serviceUrl toggle doesn’t reload or endpoints aren’t hit | `args.checked` | Updates `viewer.serviceUrl`, rebinding, then reloads document. |

---

## 6. Public Settings / API

| Property | Type | Default | What it controls |
|---|---|---|---|
| `viewer.serviceUrl` | `string` | (runtime) | Optional server endpoint base URL used for viewer operations when toggled. |
| `AnnotationSelect` / `AnnotationUnSelect` event handlers | `function` | wired in Razor helper | Selection-driven properties panel state. |
| `AnnotationResize` / `AnnotationMove` handlers | `function` | wired in Razor helper | Keeps property panel synchronized with annotation geometry. |
| `viewer.annotation.addAnnotation(type, settings)` | `api` | — | Creates annotations programmatically on load and via UI. |
| `viewer.annotation.editAnnotation(updatedAnnotation)` | `api` | — | Applies updates computed from UI state back into the viewer annotation model. |

---

## 7. Testing Checklist

- [ ] Initial annotation load — Manual test: open the sample; confirm multiple annotation types appear automatically after the PDF loads.
- [ ] Selection panel sync — Manual test: click an annotation; verify the properties UI and comment panel reflect the selected annotation.
- [ ] Move/resize sync — Manual test: drag/resize an annotation; verify coordinates/dimensions in the panel update.
- [ ] Update changes — Manual test: modify a property, click Update, and confirm the annotation is re-rendered with updated settings.
- [ ] Add annotation flow — Manual test: trigger the add action and confirm `viewer.annotation.addAnnotation(...)` creates the expected type.
- [ ] serviceUrl reload — Manual test: toggle the serviceUrl checkbox; confirm the viewer reloads and behavior changes align with the toggled integration.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §2, §3, §4, §5, §6, §7 | `Views/PdfViewer/ProgrammaticOperations.cshtml` | Created spec for Programmatic Operations sample and documented callback/data flows. |

---

## 9. Technical Details

### Main files
- Views/PdfViewer/ProgrammaticOperations.cshtml

### Dependencies
- EJ2 PDF Viewer client library via `ResourceUrl`
- Annotation modules enabled by toolbar/settings in the Razor helper

### Environment notes
- The view supports reloading with and without service integration by toggling `viewer.serviceUrl`.
- Client-side annotation updates are applied to in-memory viewer state through `viewer.annotation.editAnnotation(...)`.
