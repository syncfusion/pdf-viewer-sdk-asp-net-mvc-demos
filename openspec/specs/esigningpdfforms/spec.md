# eSigning PDF Forms — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/ESigningPdfForms.cshtml

---

## 1. Purpose

This module loads an eSigning fill-ready PDF into the PDF Viewer and enforces required field validation per signer (Andrew vs Anne). It allows switching the active signer and updates which form fields are editable/hidden/read-only. It also “finishes signing” by saving the designed/filled PDF, converting it to base64, sending it to the server for flatten/download, and reloading the flattened document back into the viewer.

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `currentUser` | `string` | `userChange(args)` | — | Active signer email used to set editability and validation rules. |
| `preventChange` | `boolean` | `validation(...)` | — | When validation fails, prevents subsequent property/user changes by cancelling the user action. |
| `state` | `boolean` | `validation(...)` | `validation(...)` | Indicates whether validation failed and a dialog message is shown. |
| `formFieldCollections` | `object[]` | `updateUserFormField()` | — | Snapshot of `pdfViewer.formFieldCollections` used to find and update fields. |
| `otherFormFieldDetails` | `object[]` | `updateUserFormField()` | — | Form fields whose `customData.author === 'anne'`. |
| `currentFormFieldDetails` | `object[]` | `updateUserFormField()` | — | Form fields whose `customData.author === 'andrew'`. |
| `dialogObj` | `Dialog` | `modalCreated()` | — | Modal dialog instance used to show validation errors. |
| `fileName` | `string` | initial var assignment | — | File name used for generated download naming. |

---

## 3. How It Should Work (Requirements)

### Requirement: Switch signer updates editable/visible fields

Users should be able to switch the signer using the dropdown and see fields update so only the active signer’s required fields are editable, while other signer fields become read-only or hidden.

#### Scenario: Switching to Andrew enables Andrew fields and hides/locks Anne fields
- **GIVEN** the dropdown is on a signer
- **WHEN** `userChange(args)` updates `currentUser`
- **THEN** `updateUserFormField()` applies:
  - `pdfViewer.formDesigner.updateFormField(...)` and `pdfViewer.formDesignerModule.updateFormField(...)` calls
  - field visibility adjustments via `pdfViewer.formDesignerModule.updateFormField(..., { visibility: 'hidden' })`

---

### Requirement: Required field validation enables Finish Signing only when valid

Users should only be able to click “Finish Signing” when all required form fields are valid.

#### Scenario: Required validation fails disables Finish Signing
- **GIVEN** the viewer is loaded and `documentLoad()` runs
- **WHEN** fields change and `fieldChange(args)` runs
- **THEN** `fieldChange(args)` sets `document.getElementById('e-pv-e-sign-finishSigning').disabled` based on `allFieldsValid`.

#### Scenario: Validation failure shows dialog and cancels further changes
- **GIVEN** user is switching and some required fields are invalid
- **WHEN** `updateUserFormField()` calls `validation(currentFormFieldDetails)`
- **THEN** if errors exist it sets `state=true`, `preventChange=true`, updates `dialogObj.content`, and `dialogObj.show()`
- **AND THEN** `userChange(args)` sets `args.cancel = true` when `preventChange` is `true`.

---

### Requirement: Finish Signing flattens and reloads the PDF

Users should be able to finish signing, which saves the PDF as a blob, converts it to base64, posts to the flatten endpoint, downloads the flattened PDF, and reloads it into the viewer.

#### Scenario: Click Finish Signing after validation
- **GIVEN** the Finish Signing button is enabled
- **WHEN** `finishSigning()` runs
- **THEN** it calls `pdfViewer.saveAsBlob()` → converts the blob to base64
- **AND THEN** it POSTs `{ base64String }` to the server `url`
- **THEN** on HTTP 200 it:
  - parses returned base64 (`xhr.responseText.split('base64,')[1]`)
  - builds a PDF blob using `createBlobFromBase64(...)`
  - downloads it via `downloadDocument(blobUrl)`
  - reloads `pdfViewer.load(xhr.responseText, null)`

---

## 4. How It Actually Works (Data Flows)

### Flow 1: Load document and initialize editable/read-only state

`DocumentLoad(documentLoad) → documentLoad()`
→ disable finish signing button
→ `pdfViewer = document.getElementById('pdfviewer').ej2_instances[0]`
→ set `pdfViewer.designerMode = false`
→ `updateUserFormField()`

- **Entry point:** `documentLoad()` in Views/PdfViewer/ESigningPdfForms.cshtml

---

### Flow 2: Switch signer and update form field editability/visibility

`Dropdown change → userChange(args)`
→ set `currentUser = args.itemData.Mail`
→ adjust dropdown image border color
→ call `updateUserFormField()`
→ if `preventChange` is true:
- set border color and set `args.cancel = true`

- **Entry point:** `userChange(args)`
- **Important flags:** `preventChange`

---

### Flow 3: Apply per-user field state (read-only/visibility/background)

`updateUserFormField()`
→ `formFieldCollections = pdfViewer.formFieldCollections`
→ `otherFormFieldDetails = formFieldCollections.filter(...author === 'anne')`
→ `currentFormFieldDetails = formFieldCollections.filter(...author === 'andrew')`
→ for each field in the active-user branch:
- `pdfViewer.formDesigner.updateFormField(field, { backgroundColor: ... })`
- `pdfViewer.formDesignerModule.updateFormField(field, { isReadOnly: true/false, backgroundColor: ..., visibility: 'hidden' })`
- optional element lookup: `document.getElementById(field.id + '_content_html_element')`
- visibility logic for dropdown fields uses `currentFormField.value.length` and `formField.type !== 'DropDown'`

---

### Flow 4: Validate required fields as the user edits

`FormFieldPropertiesChange(fieldChange) → fieldChange(args)`
→ iterate `pdfViewer.formFieldCollections` and compute `allFieldsValid`
→ set `document.getElementById('e-pv-e-sign-finishSigning').disabled = !allFieldsValid`

---

### Flow 5: Finish Signing converts and posts PDF

`Finish Signing button click → finishSigning()`
→ for each `formField` in `pdfViewer.formFieldCollections`:
- `pdfViewer?.formDesignerModule.updateFormField(formField, { backgroundColor: finishedBackground })`
→ `pdfViewer.saveAsBlob().then(blob => convertBlobToBase64(blob))`
→ create XHR:
- `xhr.open('POST', url, true)`
- `xhr.setRequestHeader('Content-Type', 'application/json; charset=UTF-8')`
- `xhr.send(JSON.stringify({ base64String }))`
→ on success:
- `const responseBase64 = xhr.responseText.split('base64,')[1]`
- `downloadDocument(blobUrl)`
- `pdfViewer.load(xhr.responseText, null)`
- disable Finish Signing and disable employee selector `document.getElementById('e-pv-e-sign-employees').ej2_instances[0].enabled = false`

---

### Flow 6: Modal dialog lifecycle

`Dialog.Created(modalCreated) → modalCreated()` stores `dialogObj = this`

`Dialog button click → dlgButtonClick()` hides dialog via `dialogObj.hide()`

---

## 5. Where to Start Debugging (Entry Points)

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `documentLoad()` | Views/PdfViewer/ESigningPdfForms.cshtml | Finish Signing not disabled/field state not correct on load | loaded document | Sets `pdfViewer.designerMode = false` and calls `updateUserFormField()`. |
| `userChange(args)` | Views/PdfViewer/ESigningPdfForms.cshtml | Switching signer cancels incorrectly or doesn’t apply | `args.itemData.Mail` | Updates `currentUser`, calls `updateUserFormField()`, may set `args.cancel`. |
| `updateUserFormField()` | Views/PdfViewer/ESigningPdfForms.cshtml | Fields aren’t read-only/hidden as expected | current `pdfViewer.formFieldCollections` | Applies designer/read-only/visibility/background updates. |
| `fieldChange(args)` | Views/PdfViewer/ESigningPdfForms.cshtml | Finish Signing stays enabled/disabled wrong | field edits | Validates required fields and toggles `disabled`. |
| `finishSigning()` | Views/PdfViewer/ESigningPdfForms.cshtml | Finish Signing fails or doesn’t reload/download | server response from flatten endpoint | Calls `pdfViewer.saveAsBlob()`, POSTs base64, reloads via `pdfViewer.load(...)`. |

---

## 6. Public Settings / API

| Property | Type | Default | What it controls |
|---|---|---|---|
| `pdfViewer.formDesigner.updateFormField(field, updates)` | `function` | — | Updates field styling (background color). |
| `pdfViewer.formDesignerModule.updateFormField(field, updates)` | `function` | — | Updates properties like `isReadOnly` and `visibility`. |
| `pdfViewer.saveAsBlob()` | `Promise<Blob>` | — | Captures a blob of the current PDF for flattening. |
| `pdfViewer.load(document, null)` | `function` | — | Reloads the flattened PDF response into the viewer. |

---

## 7. Testing Checklist

- [ ] Switch signer updates colors/read-only — Manual test: switch dropdown; confirm only current user’s fields are editable.
- [ ] Required validation disables Finish Signing — Manual test: clear required fields; confirm button disables.
- [ ] Finish Signing reloads flattened PDF — Manual test: click Finish Signing; confirm download occurs and viewer reloads.
- [ ] Modal dialog blocks invalid switch — Manual test: attempt to switch signer with invalid required fields; confirm dialog message shows and change is cancelled.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §2, §3, §4, §5, §6 | Views/PdfViewer/ESigningPdfForms.cshtml | Created spec for eSigning PDF Forms sample. |

---

## 9. Technical Details

### Main files:
- Views/PdfViewer/ESigningPdfForms.cshtml

### Server integration endpoints:
- Flatten endpoint (declared as `url = VirtualPathUtility.ToAbsolute("~/api/PdfViewer/FlattenDownload")`) receives `{ base64String }` and responds with a loadable PDF string.

### Known issues / edge cases:
- `finishSigning()` expects `xhr.responseText` to include a `base64,` substring.
- Visibility rules rely on DOM element presence: `document.getElementById(field.id + '_content_html_element')`.
