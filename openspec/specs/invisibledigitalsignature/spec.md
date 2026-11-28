# Invisible Digital Signature — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/InvisibleDigitalSignature.cshtml

---

## 1. Purpose

This sample demonstrates how to digitally sign a PDF document from code-behind logic by wiring the PDF Viewer to server endpoints. It supports:
- Loading a PDF into the viewer (either via the default DocumentPath or via upload)
- Detecting whether all signature fields are present and filled
- Submitting a signature using `viewer.saveAsBlob()` and a server API
- Validating the signed document and updating toolbar/message visibility

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `viewer` | PdfViewer instance | resourcesLoaded() | — | Main viewer reference used for form retrieval, blob export, and document reload. |
| `toolbarObj` | Toolbar instance | resourcesLoaded() | — | Caches top toolbar to enable/disable action items. |
| `documentData` | string | readFile(), signDocument() | — | Base64-like string payload used by ValidateSignature(). |
| `fileName` | string | documentLoaded(), readFile() | — | Current document name; used for `viewer.fileName` and `viewer.downloadFileName`. |
| `hasDigitalSignature` | boolean | initialized (false) | — | Used to gate enabling “Finish Signing”. |
| `url` | string | Razor: AddSignature endpoint | — | Endpoint for applying the invisible signature. |
| `apiUrl` | string | Razor: ValidateSignature endpoint | — | Endpoint for validating signed document state. |

---

## 3. How It Should Work (Requirements)

### Requirement: Finish Signing becomes enabled only when all signature fields are filled
- **GIVEN** the PDF viewer fires `AddSignature` (wired to `addSignature`)
- **WHEN** `addSignature(args)` counts how many signature fields exist and how many have non-empty values
- **THEN** it enables the toolbar item for “Complete Signing” when `signatureFieldCount == signaturesCount` and `hasDigitalSignature` is false

### Requirement: Clicking Finish Signing creates server-side signature and reloads the signed document
- **GIVEN** the user clicks “Complete Signing” (wired to `signDocument`)
- **WHEN** `signDocument()` calls `viewer.saveAsBlob()` and converts the resulting Blob to a base64 string
- **THEN** it POSTs `{ base64String: <base64> }` to `url` using XMLHttpRequest
- **AND WHEN** `xhr.status === 200`
- **THEN** it sets `documentData = xhr.responseText`, reloads with `viewer.load(xhr.responseText, null)`, disables “Complete Signing”, enables “Download”, and updates `viewer.fileName` and `viewer.downloadFileName`

### Requirement: After each load, ValidateSignature determines message/toolbar visibility
- **GIVEN** the viewer fires `documentLoaded(args)`
- **WHEN** `documentLoaded(args)` sets `fileName = args.documentName` and POSTs `{ documentData: documentData }` to `apiUrl`
- **THEN** it disables “Complete Signing” if any of `successVisible`, `warningVisible`, or `errorVisible` are true
- **AND THEN** it enables/disables “Download” based on `downloadVisibility`
- **AND THEN** it populates `msgSuccess`, `msgWarning`, and `msgError` content/visibility based on server flags

---

## 4. How It Actually Works (Data Flows)

### Flow 1: Viewer resources ready → cache UI components
`resourcesLoaded()`
→ `viewer = document.getElementById('pdfviewer').ej2_instances[0]`
→ `toolbarObj = document.getElementById('topToolbar').ej2_instances[0]`
→ `toolbarObj.items[2].disabled = true` (Download starts disabled)
→ caches `msgSuccess`, `msgWarning`, `msgError`
→ attaches file upload change handler: `#fileUpload` change → `readFile`

- **Entry point:** Views/PdfViewer/InvisibleDigitalSignature.cshtml → resourcesLoaded()

### Flow 2: Upload a PDF → load and enable signing validation
`readFile(args)`
→ determines uploaded `fileName`
→ reads uploaded file with `FileReader.readAsDataURL`
→ on load:
- disables toolbar item index 2 (Download)
- sets `documentData = uploadedFileUrl`
- calls `viewer.load(uploadedFileUrl, null)`
- sets `viewer.fileName` and `viewer.downloadFileName`

- **Entry point:** Views/PdfViewer/InvisibleDigitalSignature.cshtml → readFile()

### Flow 3: Detect signature fields completeness → enable Complete Signing
`addSignature(args)`
→ `field = viewer.retrieveFormFields()`
→ iterates through fields:
- increments `signatureFieldCount` when `Type.ToString() == 'SignatureField'`
- increments `signaturesCount` when field has non-empty `Value` and is a SignatureField
→ if all signature fields are already filled, enables toolbar item index 1 (Finish/Complete Signing) when `!hasDigitalSignature`

- **Entry point:** Views/PdfViewer/InvisibleDigitalSignature.cshtml → addSignature(args)

### Flow 4: Finish Signing → save as blob → POST → reload
`signDocument(args)`
→ `viewer.saveAsBlob()`
→ converts Blob to base64 via `FileReader` (`readAsDataURL`)
→ sends XMLHttpRequest POST to `url`
- headers: `Content-type: application/json; charset=UTF-8`
- body: `JSON.stringify({ base64String: base64String })`
→ on 200:
- `documentData = xhr.responseText`
- `viewer.load(xhr.responseText, null)`
- disables toolbar item index 1
- enables toolbar item index 2 (Download)
- assigns `viewer.fileName = fileName` and `viewer.downloadFileName = fileName`

- **Entry point:** Views/PdfViewer/InvisibleDigitalSignature.cshtml → signDocument()
- **Server endpoints:**
  - AddSignature: ~/api/PdfViewer/AddSignature
  - ValidateSignature: ~/api/PdfViewer/ValidateSignature

### Flow 5: Load → validate signature → show messages
`documentLoaded(args)`
→ `fileName = args.documentName`
→ POSTs to `apiUrl` with `{ documentData: documentData }`
→ parses response JSON and then `body = JSON.parse(body)`
→ uses body flags:
- if any of `body.successVisible || body.warningVisible || body.errorVisible`:
  - disables Complete Signing (`toolbarObj.items[1].disabled = true`)
- if `!body.downloadVisibility`:
  - enables Download (`toolbarObj.items[2].disabled = false`)
- if `body.successVisible`:
  - sets `msgSuccess.content = body.message`, shows for 1s then hides after 5s
- if `body.warningVisible` / `body.errorVisible`:
  - sets content and toggles message visibility immediately

- **Entry point:** Views/PdfViewer/InvisibleDigitalSignature.cshtml → documentLoaded(args)

### Flow 6: Download clicked
`downloadClicked(args)`
→ `viewer.download()`

- **Entry point:** Views/PdfViewer/InvisibleDigitalSignature.cshtml → downloadClicked()

---

## 5. Where to Start Debugging (Entry Points)

| Handler | Start here when… | What to check |
|---|---|---|
| resourcesLoaded() | viewer or toolbar is undefined | viewer instance id pdfviewer; topToolbar element id topToolbar; message instances existence |
| addSignature(args) | Finish Signing never enables | signature field count vs filled signature count; `hasDigitalSignature` gating; correct AddSignature wiring |
| signDocument() | signing POST fails or reload never happens | XHR status handling; `base64String` correctness; `xhr.responseText` being valid for viewer.load |
| documentLoaded(args) | messages don’t show / download disabled wrong | ValidateSignature response flags; toolbar item indexes 1 and 2; `documentData` is set before fetch |
| readFile(args) | upload doesn’t reload viewer | file type; FileReader result; viewer.load receiving correct string |

---

## 6. Public Settings / API

| Setting | Type | Where it is wired |
|---|---|---|
| Viewer callbacks | function names | DocumentLoad: documentLoaded, ResourcesLoaded: resourcesLoaded, AddSignature: addSignature |
| AddSignature endpoint | POST | ~/api/PdfViewer/AddSignature |
| ValidateSignature endpoint | POST | ~/api/PdfViewer/ValidateSignature |

---

## 7. Testing Checklist

- [ ] Default load: verify signature fields exist and “Complete Signing” starts disabled.
- [ ] Upload path: upload a PDF; verify viewer reloads and messages update after documentLoaded.
- [ ] Field completeness: fill signature fields until all are signed; verify addSignature enables “Complete Signing”.
- [ ] Finish Signing: click “Complete Signing”; verify viewer reloads and “Download” becomes enabled.
- [ ] Validate messages: observe success/warning/error message visibility after reload.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §1-§7 | Views/PdfViewer/InvisibleDigitalSignature.cshtml | Added full spec map and debugging entry points |

---

## 9. Technical Details

### EJ2 Viewer instantiation (Razor)
- PdfViewer id: pdfviewer
- ResourceUrl and DocumentPath are set in Razor
- Toolbar is a separate EJS Toolbar with click handlers:
  - openDocument
  - signDocument
  - downloadClicked

### Signature field interaction
- The sample relies on `viewer.retrieveFormFields()` and the presence of fields where `Type.ToString() == 'SignatureField'`.

### Server contract shape (as used by JS)
- AddSignature: expects client to POST `{ base64String: <string> }` and returns a `responseText` passed to `viewer.load(responseText, null)`.
- ValidateSignature: expects client to POST `{ documentData: documentData }` and returns JSON that contains:
  - `successVisible`, `warningVisible`, `errorVisible`, `downloadVisibility`, and `message`.
