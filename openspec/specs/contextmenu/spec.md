# Context Menu — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/ContextMenu.cshtml

---

## 1. Purpose

This module customizes the EJ2 PDF Viewer context menu by adding custom menu items, conditionally showing/hiding them based on the current selection (text, annotations, or form fields), and handling selection actions such as locking/unlocking annotations and toggling form field read-only state. It does not implement persistence; changes are applied only to the currently loaded viewer state.

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `menuItems` | `Array` | module init | none | Defines the custom context menu items rendered by `addCustomMenu(...)`. |
| `isInitialRender` | `boolean` | module init / `documentLoad(arg)` | none | Ensures `pdfviewer.addCustomMenu(menuItems, false, false)` is called only once. |
| `viewer.serviceUrl` | `string` | `change(args)` | `change(args)` | Toggles service integration endpoint (`@serviceUrl`) or disables it (`''`). |
| `pdfviewer.annotationSettings.isLock` | `boolean` | `lockAnnotations(args)`, `unlockAnnotations(args)` | same | Locks/unlocks selected annotations.
| `pdfviewer.annotationCollection[i].isCommentLock` | `boolean` | `lockAnnotations(args)`, `unlockAnnotations(args)` | same | Controls comment lock behavior for selected annotation items. |
| `formDesignerModule.updateFormField(...).isReadOnly` | `boolean` | `setReadOnlyTrue(args)`, `setReadOnlyFalse(args)` | same | Updates selected form fields to be read-only or editable. |

---

## 3. How It Should Work (Requirements)

### Requirement: Show custom context menu for text/annotations/form fields

Users should right-click/select content and see only relevant custom menu options.

#### Scenario: Custom menu is added once on initial document load
- **GIVEN** the page is opened and the PDF viewer loads
- **WHEN** the viewer invokes `documentLoad(arg)` the first time
- **THEN** the sample calls `pdfviewer.addCustomMenu(menuItems, false, false)`
- **AND** sets `isInitialRender = false`.

#### Scenario: Selecting text shows Google search option
- **GIVEN** the selection includes non-whitespace text and `pdfviewer.textSelectionModule.isTextSelection` is true
- **WHEN** the user selects the menu item `search_in_google`
- **THEN** the sample iterates `pdfviewer.textSelectionModule.selectionRangeArray` and calls `window.open('http://google.com/search?q=' + content)` for each valid selection.

#### Scenario: Lock/unlock annotations updates annotation state
- **GIVEN** the selection contains annotations and the user chooses `lock_annotation` or `unlock_annotation`
- **WHEN** `customContextMenuSelect(args)` dispatches to `lockAnnotations(args)` or `unlockAnnotations(args)`
- **THEN** the sample sets `annotationSettings.isLock` and `isCommentLock` accordingly and calls `pdfviewer.annotation.editAnnotation(...)`.

#### Scenario: Toggle form field read-only
- **GIVEN** the selection includes form fields
- **WHEN** the user selects `read_only_true` or `read_only_false`
- **THEN** the sample calls `pdfviewer.formDesignerModule.updateFormField(selectedFormField, { isReadOnly: true/false })` for each selected form field.

---

## 4. How It Actually Works (Data Flows)

### Flow 1: Initial document load adds custom menu

```
PdfViewer .DocumentLoad("documentLoad") → documentLoad(arg)
  → pdfviewer = document.getElementById('pdfviewer').ej2_instances[0]
  → if (isInitialRender) pdfviewer.addCustomMenu(menuItems, false, false)
  → isInitialRender = false
```

- **Entry point:** `documentLoad(arg)`
- **Important flags:** `isInitialRender`
- **Special notes:** This prevents duplicate menu registration.

---

### Flow 2: Before open conditionally hides/shows menu items

```
User opens context menu → PdfViewer triggers CustomContextMenuBeforeOpen("customContextMenuBeforeOpen")
  → for loop over args.ids
  → search = document.getElementById(args.ids[i])
  → pdfviewer = document.getElementById('pdfviewer').ej2_instances[0]
  → search.style.display = 'none' / 'block' based on selection:
      - text menu only if pdfviewer.textSelectionModule.isTextSelection
      - lock/unlock menu based on selected annotation.annotationSettings.isLock
      - read-only menu based on selectedFormFields[j].isReadonly
      - formfield properties menu always visible when formFields exist
```

- **Entry point:** `customContextMenuBeforeOpen(args)`
- **Important flags:** `args.ids`, `pdfviewer.textSelectionModule.isTextSelection`, `pdfviewer.selectedItems.*`

---

### Flow 3: Select a custom menu item

```
User selects custom item → CustomContextMenuSelect("customContextMenuSelect")
  → switch(args.id)
  → search_in_google: read pdfviewer.textSelectionModule.selectionRangeArray and window.open(...)
  → lock_annotation: lockAnnotations(args)
  → unlock_annotation: unlockAnnotations(args)
  → read_only_true: setReadOnlyTrue(args)
  → read_only_false: setReadOnlyFalse(args)
```

- **Entry point:** `customContextMenuSelect(args)`
- **Important flags:** `args.id`

---

### Flow 4: Lock/unlock annotations

```
lock_annotation/unlock_annotation → lockAnnotations(args) or unlockAnnotations(args)
  → pdfviewer = document.getElementById('pdfviewer').ej2_instances[0]
  → for each pdfviewer.annotationCollection[i]
     → if uniqueKey matches pdfviewer.selectedItems.annotations[0].id
         → set annotationSettings.isLock and isCommentLock
         → pdfviewer.annotation.editAnnotation(pdfviewer.annotationCollection[i])
  → args.cancel = false
```

---

### Flow 5: Set form field read-only

```
read_only_true / read_only_false → setReadOnlyTrue(args) / setReadOnlyFalse(args)
  → selectedFormFields = pdfviewer.selectedItems.formFields
  → loop selectedFormFields
     → pdfviewer.formDesignerModule.updateFormField(selectedFormField, { isReadOnly: true/false })
     → args.cancel = false
```

---

### Flow 6: Toggle whether default context menu is hidden and menu position

```
Checkbox change → contextmenuHelper(args)
  → pdfviewer.addCustomMenu(menuItems, enable.checked, position.checked)
```

- **Entry point:** `contextmenuHelper(args)`

---

### Flow 7: Toggle serviceUrl and reload

```
UI triggers change(args) → viewer from ej2_instances
  → viewer.serviceUrl = '' or '@serviceUrl'
  → viewer.dataBind() → viewer.load(viewer.documentPath, null)
```

---

## 5. Where to Start Debugging (Entry Points)

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `documentLoad(arg)` | Views/PdfViewer/ContextMenu.cshtml | Custom menu items are missing or duplicated | initial load | Calls `pdfviewer.addCustomMenu(menuItems, false, false)` when `isInitialRender` is true. |
| `customContextMenuBeforeOpen(args)` | Views/PdfViewer/ContextMenu.cshtml | Menu items are shown/hidden incorrectly | `args.ids` and current selection | Hides/shows menu elements based on selection and annotation/form field state. |
| `customContextMenuSelect(args)` | Views/PdfViewer/ContextMenu.cshtml | Clicking a menu item doesn’t perform the expected action | `args.id` | Dispatches actions to lock/unlock or read-only handlers; runs Google search for text selection. |
| `lockAnnotations(args)` / `unlockAnnotations(args)` | Views/PdfViewer/ContextMenu.cshtml | Lock/unlock annotations doesn’t update the selected annotation | selection contains annotations | Sets `annotationSettings.isLock`, `isCommentLock`, and calls `pdfviewer.annotation.editAnnotation(...)`. |
| `setReadOnlyTrue(args)` / `setReadOnlyFalse(args)` | Views/PdfViewer/ContextMenu.cshtml | Form fields don’t become read-only/editable | selection contains form fields | Calls `pdfviewer.formDesignerModule.updateFormField(...)` with `{ isReadOnly: true/false }`. |
| `change(args)` | Views/PdfViewer/ContextMenu.cshtml | ServiceUrl toggle doesn’t take effect | `args.checked` | Switches `viewer.serviceUrl`, then calls `viewer.dataBind()` and `viewer.load(...)`. |

---

## 6. Public Settings / API

| Property | Type | Default | What it controls |
|---|---|---|---|
| `DocumentPath` | `string` | https://cdn.syncfusion.com/content/pdf/pdf-succinctly.pdf | Source PDF URL. |
| `ResourceUrl` | `string` | https://cdn.syncfusion.com/ej2/23.2.6/dist/ej2-pdfviewer-lib | Viewer library resources. |
| `CustomContextMenuSelect("customContextMenuSelect")` | `callback` | `customContextMenuSelect` | Handler for custom menu actions. |
| `CustomContextMenuBeforeOpen("customContextMenuBeforeOpen")` | `callback` | `customContextMenuBeforeOpen` | Handler to conditionally show custom menu items before opening. |
| `DocumentLoad("documentLoad")` | `callback` | `documentLoad` | Adds custom menu once. |
| `viewer.serviceUrl` | `string` | runtime-dependent | Service endpoint for viewer operations toggled by `change(args)`. |

---

## 7. Testing Checklist

- [ ] Initial load — verify custom menu items appear.
- [ ] Text selection — verify “Search In Google” appears and opens expected URL.
- [ ] Annotation selection — verify lock/unlock options appear and state changes apply.
- [ ] Form field selection — verify read-only options appear and state changes apply.
- [ ] Service toggle — verify change(args) reloads the viewer.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §2, §3, §4, §5, §6 | Views/PdfViewer/ContextMenu.cshtml | Created spec for Context Menu sample. |

---

## 9. Technical Details

### Main files:
- Views/PdfViewer/ContextMenu.cshtml

### Depends on:
- EJ2 PDF Viewer `CustomContextMenuSelect` and `CustomContextMenuBeforeOpen` callback support
- EJ2 viewer modules: `textSelectionModule`, `annotationCollection`, `formDesignerModule`

### Known issues:
- Google search opens via `window.open(...)` without validation beyond whitespace regex.

### Environment notes:
- Standalone viewing uses CDN `DocumentPath`. Optional service integration requires a UI that triggers `change(args)`.
