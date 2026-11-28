# Visible Digital Signature — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/VisibleDigitalSignature.cshtml

---

## 1. Purpose

This sample demonstrates adding visible digital signatures to a PDF using the EJ2 PDF Viewer. It supports:
- Creating a new signature at specified bounds (x, y, width, height)
- Choosing an existing signature field from a dropdown
- Customizing signer details, reason, location, date
- Optional signature image insertion (uploaded as base64)
- Server-side add and validate flows using endpoints
- Enabling/disabling download based on validation response

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `viewer` | PdfViewer instance | DOMContentLoaded, documentLoaded() | — | Main viewer reference for load/download/blob export. |
| `toolbarObj` | Toolbar instance | DOMContentLoaded | — | Caches the toolbar to enable/disable items. |
| `documentData` | string | documentLoaded(), signDocument() | — | Stores base64 PDF content or server response to validate and reload. |
| `fileName` | string | documentLoaded(), readFile() | — | Used to set viewer `fileName` and `downloadFileName`. |
| `activeTab` | number | setActiveTab(index) | — | 0 = Create new, 1 = Existing Field. |
| `url` | string | Razor: AddVisibleSignature endpoint | — | Server endpoint for adding visible signature. |
| `apiUrl` | string | Razor: ValidateSignature endpoint | — | Server endpoint for validating signatures. |
| `hasDigitalSignature` | boolean | init (false) | — | Used to gate enabling “Sign Document”. |
| `showSignatureImageGroup` | boolean | handleSignImagesVisibility(isChecked) | — | Controls whether signature image is included. |
| `signatureType`, `displayMode`, `digestAlgorithm` | string | dropdown change handlers | — | Sent to server in request body. |
| `imageUrls`, `selectedImageIndex` | array/string | uploaderObj.success(), onFileSuccess(), handleImageClick() | — | Stores uploaded signature images and the current selection. |

---

## 3. How It Should Work (Requirements)

### Requirement: Create new vs existing field selection drives request payload
- **GIVEN** the user toggles the signature header tabs
- **WHEN** `activeTab` changes via setActiveTab(index)
- **THEN** `getRequestBody(pdfData)`:
  - sets `isSignatureField` to false for create-new and includes `signatureBounds: JSON.stringify({ x, y, height, width })`
  - sets `isSignatureField` to true for existing-field

### Requirement: Signing sends correct JSON to the server and reloads
- **GIVEN** the user clicks “Sign Document”
- **WHEN** `signDocument()` calls `viewer.saveAsBlob()` and converts it into a dataURL (`pdfData`)
- **THEN** it builds `jsonObject` using `getRequestBody(pdfData)`
- **AND THEN** it POSTs JSON to `url` via XMLHttpRequest
- **AND WHEN** `request.status === 200`
- **THEN** it sets `documentData = request.responseText`, reloads with `viewer.load(...)`, sets `viewer.fileName` / `viewer.downloadFileName`, and disables the sign button

### Requirement: Validate signature state after load
- **GIVEN** the PDF viewer fires `documentLoaded(args)`
- **WHEN** documentData is not already stored as base64 PDF content
- **THEN** it calls `viewer.saveAsBlob()` and converts it using blobToBase64()
- **THEN** it invokes validateSign(pdfData)
- **AND THEN** validateSign POSTs to `apiUrl` with `{ documentData: pdfData }`
- **AND THEN** based on response flags:
  - disables the “Sign Document” button on success/warning/error
  - enables download when `!body.downloadVisibility`
  - shows success/warning/error messages

### Requirement: AddSignature enables signing once all signature fields are filled
- **GIVEN** the viewer fires `AddSignature` (wired to addSignature)
- **WHEN** `addSignature(args)` detects that all fields of type `SignatureField` have non-empty values
- **THEN** it enables the “Sign Document” button if `!hasDigitalSignature`

---

## 4. How It Actually Works (Data Flows)

### Flow 1: DOM ready → initialize viewer bindings and UI controls
`document.addEventListener('DOMContentLoaded', ...)`
→ `viewer = document.getElementById('visibleSign_pdfViewer').ej2_instances[0]`
→ assigns `viewer.documentLoad = documentLoaded`
→ `toolbarObj = document.getElementById('visibleSign_pdfViewer_toolbar').ej2_instances[0]`
→ disables `toolbarObj.items[0]`
→ caches message instances for success/warning/error
→ initializes uploaded images UI default image and click handler if default container exists
→ caches description checkbox and textbox components into `descriptionCheckboxes` and `descriptionTextboxes`
→ caches dropdown instances:
- `existingFieldDropdown`
- `displayModeDropdown`
- `signatureTypeDropdown`
- `digestAlgorithmDropdown`
→ sets default description textbox values and date picker values
→ sets tab click handlers to call setActiveTab(0) / setActiveTab(1)

- **Entry point:** Views/PdfViewer/VisibleDigitalSignature.cshtml → DOMContentLoaded

### Flow 2: Upload signature image → store base64 and rerender
Uploader setup (`uploaderObj = new ej.inputs.Uploader(...)`)
→ save/remove URL are hardcoded in Razor script for document.syncfusion.com
→ on upload success (`uploaderObj.success`) and onFileSuccess:
- extracts uploaded Blob
- converts Blob to base64 using blobToBase64()
- clears uploader state
- pushes base64 into imageUrls
- sets selectedImageIndex and re-renders image selection list

- **Entry point:** onFileSuccess() and uploaderObj.success()

### Flow 3: AddSignature event → enable Sign button when ready
`addSignature(args)`
→ `field = viewer.retrieveFormFields()`
→ counts SignatureField occurrences and those with Value != ''
→ if all signature fields are already signed and `!hasDigitalSignature`:
- enables `toolbarObj.items[1]` (wired sign button item index 1)

- **Entry point:** Views/PdfViewer/VisibleDigitalSignature.cshtml → addSignature(args)

### Flow 4: Sign Document → save blob → POST → reload
`signDocument()`
→ `signDocumentButton = document.getElementById('visibleSign_button_signDocument').ej2_instances[0]`
→ `viewer.saveAsBlob()`
→ FileReader readAsDataURL(blob) → pdfData
→ `jsonObject = getRequestBody(pdfData)`
→ XMLHttpRequest POST to `url`
- headers: `Content-type: application/json; charset=UTF-8`
- body: JSON.stringify(jsonObject)
→ on 200:
- `documentData = request.responseText`
- `viewer.load(request.responseText, null)`
- set `viewer.fileName` / `viewer.downloadFileName` to fileName
- `signDocumentButton.disabled = true`

- **Entry point:** Views/PdfViewer/VisibleDigitalSignature.cshtml → signDocument()
- **Server endpoint:** ~/api/PdfViewer/AddVisibleSignature

### Flow 5: documentLoaded → validate sign status and messages
`documentLoaded(args)`
→ sets `fileName = args.documentName`
→ defines `validateSign(pdfData)`
→ validateSign POSTs to `apiUrl` with `{ documentData: pdfData }`
- parses body: `body = JSON.parse(body)`
→ toggles UI:
- if any `body.successVisible || body.warningVisible || body.errorVisible`:
  - disables sign button
- if `!body.downloadVisibility`:
  - enables `pdfViewerToolbar.items[0]`
- if successVisible:
  - sets successMessageObj.content, shows, hides after 5 seconds
- if warningVisible: sets warningMessageObj.content and visible
- if errorVisible: sets errorMessageObj.content and visible

documentLoaded also ensures `documentData` is set as base64:
- if documentData is null or not starting with `data:application/pdf;base64,`:
  - `viewer.saveAsBlob()` → blobToBase64() → store documentData → validateSign(base64string)
- else validateSign(documentData)

- **Entry point:** Views/PdfViewer/VisibleDigitalSignature.cshtml → documentLoaded(args)
- **Server endpoint:** ~/api/PdfViewer/ValidateSignature

### Flow 6: Download
`downloadClicked(args)`
→ `viewer.download()`

### Flow 7: Upload PDF and reload viewer
`readFile(args)`
→ on FileReader load:
- disables `toolbarObj.items[2]`
- sets `documentData = uploadedFileUrl`
- `viewer.load(uploadedFileUrl, null)`
- sets `viewer.fileName` / `viewer.downloadFileName`

---

## 5. Where to Start Debugging (Entry Points)

| Handler | Start here when… | What to check |
|---|---|---|
| getRequestBody(pdfData) | server receives wrong bounds or isSignatureField | activeTab value; showSignatureImageGroup; signatureBounds JSON stringify; description checkbox fields |
| signDocument() | signing never reloads or server returns non-200 | XMLHttpRequest status; request JSON structure; viewer.load responseText validity |
| documentLoaded(args) | validation messages not showing or download enabled wrong | validateSign body flags; downloadVisibility meaning; success/warning/error content assignments |
| validateSign(pdfData) | sign button disabled too early or too late | parsing of body: JSON.parse(body); checks for successVisible/warningVisible/errorVisible |
| addSignature(args) | “Sign Document” never enables for existing signature field | viewer.retrieveFormFields() return; signatureFieldCount vs signaturesCount |
| uploaderObj.success() / onFileSuccess | signature image is missing from request | blobToBase64 output; imageUrls push; selectedImageIndex; getRequestBody imagedata usage |

---

## 6. Public Settings / API

| Setting | Type | Where it is wired |
|---|---|---|
| Viewer callbacks | functions | DocumentLoad: documentLoaded; AddSignature: addSignature |
| Add visible signature endpoint | POST | ~/api/PdfViewer/AddVisibleSignature |
| Validate signature endpoint | POST | ~/api/PdfViewer/ValidateSignature |

---

## 7. Testing Checklist

- [ ] Toggle tabs: create new vs existing field; confirm request payload changes (signatureBounds vs isSignatureField).
- [ ] Image flow: upload at least one signature image, select it, and verify it is included when displayMode requires it.
- [ ] Sign flow: click Sign Document and verify viewer reloads with download enabled.
- [ ] Validation: after reload, confirm success/warning/error messages appear correctly and sign button state matches server flags.
- [ ] Download: click toolbar download after validation indicates it is allowed.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §1-§7 | Views/PdfViewer/VisibleDigitalSignature.cshtml | Added full spec map and debugging entry points |

---

## 9. Technical Details

### EJ2 Viewer instantiation (Razor)
- PdfViewer id: visibleSign_pdfViewer
- ResourceUrl and DocumentPath are set in Razor
- Document load callback is wired via `viewer.documentLoad = documentLoaded`

### Client/server contracts used by the sample
- AddVisibleSignature (url): expects JSON body created by getRequestBody(pdfData); responseText is passed directly to `viewer.load(responseText, null)`.
- ValidateSignature (apiUrl): expects JSON `{ documentData: pdfData }` and returns a JSON body that is parsed with `JSON.parse(body)`.
