# eSigning Form Designer — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/ESigningFormDesigner.cshtml

---

## 1. Purpose

This module implements the eSigning Form Designer workflow by embedding a PDF Viewer instance in designer mode, allowing the user to drag field widgets onto the page and manage field properties based on the selected signer (Andrew vs Anne). It is not responsible for server-side signing or certificate storage; it only updates the viewer’s in-memory form field state and field appearance. It works with the PDF Viewer’s `formDesignerModule` and `formDesigner` APIs.

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `currentUser` | `string` | `userChange(args)` | — | Active signer email used to choose author metadata and field colors. |
| `userColor` | `string` | `addFormField(args)` | — | Background color applied when a newly created form field is finalized. |
| `currentFieldType` | `string` | `initializeDraggable(...).dragStart` | — | Which field type the drag/drop operation will create (e.g., `SignatureField`, `Textbox`). |
| `isDropped` | `boolean` | `initializeDraggable(...).dragStart` | `initializeDraggable(...).dragStop` and consumed by `pageClick(args)` | Controls whether `pageClick(args)` should add a form field. |
| `defaultZoomFactor` | `boolean` | `DOMContentLoaded` | `DOMContentLoaded` | Determines whether the cursor mapping uses zoom factor `1` or the viewer zoom factor. |
| `isMobile` | `boolean` | `var isMobile = ej.base.Browser.isDevice` | — | Switches layout and viewer height in `toolbarCreated()` and `documentLoad()`. |

---

## 3. How It Should Work (Requirements)

### Requirement: Add eSigning form fields via drag + click

Users should be able to drag a field button (Signature/Initial/Textbox/etc.) onto a target position and then click the page to place the corresponding form field.

#### Scenario: Place a signature field for the currently selected user
- **GIVEN** the user selected an employee in the dropdown (`currentUser` is set)
- **WHEN** the user drags the “Signature” button (sets `currentFieldType = 'SignatureField'` and `isDropped = true`)
- **AND WHEN** the user clicks inside the PDF (triggers `pageClick(args)`)
- **THEN** `pageClick(args)` calls `pdfViewer.formDesignerModule.addFormField(currentFieldType, ...)`
- **AND THEN** the PDF Viewer fires `FormFieldAdd('addFormField')`
- **THEN** `addFormField(args)` updates the created field via `pdfViewer.formDesigner.updateFormField(...)` with `backgroundColor: userColor` and `customData.author`.

#### Scenario: Switch users affects future field colors and author metadata
- **GIVEN** the dropdown is used to switch signer (`userChange(args)`)
- **WHEN** the user adds a new field
- **THEN** `addFormField(args)` uses `currentUser` to set `customData.author` and `backgroundColor`.

---

## 4. How It Actually Works (Data Flows)

### Flow 1: Initialize draggable field placement

`DOMContentLoaded` → `initializeDraggable(element, fieldType)`
→ set draggable `dragStart` handler (`currentFieldType`, `isDropped = true`)
→ set draggable `dragStop` handler (`isDropped = false`)

- **Entry point:** `initializeDraggable(element, fieldType)` in Views/PdfViewer/ESigningFormDesigner.cshtml
- **Important flags:** `currentFieldType`, `isDropped`
- **Special notes:** `getCursorAtPosition(fieldType)` and `zoomFactor` determine cursor position mapping.

---

### Flow 2: Place the field at clicked coordinates

`User clicks PDF page → pageClick(args)`
→ `pdfViewer = ...ej2_instances[0]`
→ if `isDropped`:
- set field default dimensions based on `currentFieldType`
- call `pdfViewer.formDesignerModule.addFormField(currentFieldType, { bounds: { X: args.x, Y: args.y, Width: width, Height: height }})`

- **Entry point:** `pageClick(args)` in Views/PdfViewer/ESigningFormDesigner.cshtml
- **Important flags:** `isDropped`, `currentFieldType`

---

### Flow 3: Finalize newly added form field properties

`PDF Viewer triggers FormFieldAdd(addFormField) → addFormField(args)`
→ set `userColor = currentUser === 'andrew@mycompany.com' ? '#ffefef' : '#eff7ef'`
→ find the last created field and update it:
- `pdfViewer.formDesigner.updateFormField(pdfViewer.retrieveFormFields()[...], { backgroundColor: userColor, customData: { author: 'andrew'|'anne' } })`
→ update per-user field tracking:
- `currentUserDetails = userDetails.filter(...)[0]`
- `currentFormField = pdfViewer.formFieldCollections.filter(...)[0]`
- `currentUserDetails.fieldIds.push(currentFormField)`

- **Entry point:** `addFormField(args)` in Views/PdfViewer/ESigningFormDesigner.cshtml
- **EJ2 API calls:** `pdfViewer.formDesigner.updateFormField(...)`, `pdfViewer.retrieveFormFields()`, `pdfViewer.formFieldCollections.filter(...)`

---

### Flow 4: Configure viewer mode and layout

`DocumentLoad(documentLoad)`
→ `pdfViewer = ...ej2_instances[0]`
→ set `pdfViewer.height` based on `isMobile`
→ set `pdfViewer.designerMode = true`
→ call `pdfViewer.magnification.fitToPage()`

- **Entry point:** `documentLoad()` in Views/PdfViewer/ESigningFormDesigner.cshtml

---

### Flow 5: Adjust toolbar/sidebar layout for mobile vs desktop

`Toolbar.Created(toolbarCreated) → toolbarCreated()`
→ if `isMobile` adjust DOM (`#e-pv-e-sign-layout`, dropdown visibility, sidebar hidden)
→ else revert to desktop layout

- **Entry point:** `toolbarCreated()` in Views/PdfViewer/ESigningFormDesigner.cshtml

---

## 5. Where to Start Debugging (Entry Points)

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `initializeDraggable(...)` | Views/PdfViewer/ESigningFormDesigner.cshtml | Dragging fields doesn’t set the correct field mode | `element`, `fieldType` | Creates draggable helper and sets `currentFieldType` / `isDropped`. |
| `pageClick(args)` | Views/PdfViewer/ESigningFormDesigner.cshtml | Clicking the PDF doesn’t add a form field | `args.x`, `args.y`, `isDropped=true` | Calls `pdfViewer.formDesignerModule.addFormField(...)` for the current field type. |
| `addFormField(args)` | Views/PdfViewer/ESigningFormDesigner.cshtml | Added fields don’t get correct background color or author metadata | `args.field` / `args.field.id` | Calls `pdfViewer.formDesigner.updateFormField(...)` and updates `userDetails.fieldIds`. |
| `documentLoad()` | Views/PdfViewer/ESigningFormDesigner.cshtml | Viewer height/layout or designer mode is wrong | `isMobile` | Sets `pdfViewer.designerMode` and `pdfViewer.height`.
| `toolbarCreated()` | Views/PdfViewer/ESigningFormDesigner.cshtml | Mobile toolbar/sidebar DOM is incorrect | `isMobile` | Toggles sidebar and toolbar/mobile dropdown layout. |

---

## 6. Public Settings / API

| Property | Type | Default | What it controls |
|---|---|---|---|
| `pdfViewer.designerMode` | `boolean` | `false` | Enables Form Designer behavior so the viewer can add fields. |
| `pdfViewer.formDesignerModule.addFormField(type, bounds)` | `function` | — | Adds a new form field at the clicked bounds. |
| `pdfViewer.formDesigner.updateFormField(field, updates)` | `function` | — | Applies final style and `customData` to the newly created field. |
| `pdfViewer.magnification.fitToPage()` | `function` | — | Fits magnification after entering designer mode. |

---

## 7. Testing Checklist

- [ ] Add SignatureField for Andrew — Manual test: select Andrew in dropdown, drag Signature, click page; confirm a signature field appears with Andrew background and `customData.author = 'andrew'`.
- [ ] Add Checkbox for Anne — Manual test: select Anne, drag Checkbox, click page; confirm field background and author metadata are updated for Anne.
- [ ] Switch user mid-session — Manual test: add a field, switch dropdown, add another; confirm newly added field uses the new user color.
- [ ] Mobile layout — Manual test: on a mobile device, confirm toolbar/sidebar layout toggles correctly and viewer height is `500px`.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §2, §3, §4, §5, §6 | Views/PdfViewer/ESigningFormDesigner.cshtml | Spec created for eSigning Form Designer sample. |

---

## 9. Technical Details

### Main files:
- Views/PdfViewer/ESigningFormDesigner.cshtml

### Key dependencies:
- `ej.base.Draggable` for field drag
- PDF Viewer Form Designer APIs:
  - `formDesignerModule.addFormField(...)`
  - `formDesigner.updateFormField(...)`
  - `formFieldCollections` and `retrieveFormFields()`

### Known issues / edge cases:
- `pageClick(args)` only adds a field when `isDropped` is `true`.
- Cursor mapping depends on `defaultZoomFactor` and `pdfViewer.viewerBase.getZoomFactor()`.
