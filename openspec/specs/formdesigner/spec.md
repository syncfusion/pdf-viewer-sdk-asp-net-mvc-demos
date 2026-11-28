# Form Designer — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/FormDesigner.cshtml

---

## 1. Purpose

This module demonstrates the PDF Viewer’s Form Designer mode by loading a PDF from the CDN and programmatically adding a set of predefined form fields when the document is loaded. It also validates required fields and can optionally enable server-backed behavior via `viewer.serviceUrl` toggling. It is not responsible for persisting filled documents server-side; it only adds form fields and performs client-side validation.

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `viewer.serviceUrl` | `string` | `change(args)` | `change(args)` | Switches between standalone mode (`''`) and server mode (`@serviceUrl`). |

---

## 3. How It Should Work (Requirements)

### Requirement: Add predefined form fields when the target document loads

Users should see a PDF with predefined Textbox/RadioButton/Initial/CheckBox/Signature/Password-like form fields placed at fixed bounds.

#### Scenario: Load form-designer.pdf from CDN
- **GIVEN** the page is loaded
- **WHEN** the PDF Viewer fires `DocumentLoad(documentLoad)`
- **THEN** `documentLoad(arg)` checks `arg.documentName === 'form-designer.pdf'`
- **AND THEN** it calls `viewer.formDesignerModule.addFormField(...)` multiple times to populate the form.

---

### Requirement: Validate required fields

When the PDF Viewer requests validation, the sample should detect missing required fields and show a notification.

#### Scenario: Required checkbox/radio/text fields are empty
- **GIVEN** at least one field marked required has invalid state
- **WHEN** `ValidateFormFields('validateFormFields')` triggers
- **THEN** `validateFormFields(args)` builds an error message and calls `viewer.showNotificationPopup(errorMessage)`.

---

### Requirement: Optional server integration toggle reloads

When the UI triggers `change(args)`, the viewer should reload and use the configured `serviceUrl`.

#### Scenario: Toggle checked enables standalone
- **GIVEN** `args.checked` is `true`
- **WHEN** `change(args)` runs
- **THEN** set `viewer.serviceUrl = ''`, call `viewer.dataBind()`, then `viewer.load(viewer.documentPath, null)`.

---

## 4. How It Actually Works (Data Flows)

### Flow 1: DocumentLoad adds all predefined fields

`DocumentLoad(documentLoad) → documentLoad(arg)`
→ `viewer = document.getElementById('pdfviewer').ej2_instances[0]`
→ if `arg.documentName === 'form-designer.pdf'`:
- `viewer.formDesignerModule.addFormField('Textbox', { name: 'First Name', bounds: { X, Y, Width, Height } })`
- `viewer.formDesignerModule.addFormField('RadioButton', { bounds: { ... }, name: 'Gender', isSelected: false })`
- `viewer.formDesignerModule.addFormField('CheckBox', { name: 'Text Message', bounds: { ... }, isChecked: false })`
- `viewer.formDesignerModule.addFormField('InitialField', { name: 'Agree', bounds: { ... } })`
- `viewer.formDesignerModule.addFormField('SignatureField', { name: 'Sign', bounds: { ... } })`

- **Entry point:** `documentLoad(arg)` in Views/PdfViewer/FormDesigner.cshtml

---

### Flow 2: ValidateFormFields shows a notification popup

`ValidateFormFields(validateFormFields) → validateFormFields(args)`
→ `viewer = document.getElementById('pdfviewer').ej2_instances[0]`
→ `forms = viewer.formFieldCollections`
→ scan `forms` for `isRequired == true` and invalid state
→ build `errorMessage`
→ if `errorMessage != 'Required Field(s): '`: `viewer.showNotificationPopup(errorMessage)`

- **Entry point:** `validateFormFields(args)` in Views/PdfViewer/FormDesigner.cshtml
- **EJ2 API call:** `viewer.showNotificationPopup(...)`

---

### Flow 3: serviceUrl toggle reloads viewer

`UI triggers change(args) → change(args)`
→ if `args.checked` set `viewer.serviceUrl = ''` else `viewer.serviceUrl = '@serviceUrl'`
→ `viewer.dataBind()`
→ `viewer.load(viewer.documentPath, null)`

- **Entry point:** `change(args)` in Views/PdfViewer/FormDesigner.cshtml

---

## 5. Where to Start Debugging (Entry Points)

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `documentLoad(arg)` | Views/PdfViewer/FormDesigner.cshtml | Fields aren’t appearing after load | `arg.documentName` | Adds all predefined fields via `viewer.formDesignerModule.addFormField`. |
| `validateFormFields(args)` | Views/PdfViewer/FormDesigner.cshtml | Validation message is missing/incorrect | Required field state | Computes `errorMessage` and calls `viewer.showNotificationPopup(...)`. |
| `change(args)` | Views/PdfViewer/FormDesigner.cshtml | serviceUrl toggle doesn’t reload properly | `args.checked` | Updates `viewer.serviceUrl`, calls `viewer.dataBind()` and `viewer.load(...)`. |

---

## 6. Public Settings / API

| Property | Type | Default | What it controls |
|---|---|---|---|
| `viewer.formDesignerModule.addFormField(...)` | `function` | — | Creates form fields in designer mode. |
| `viewer.formFieldCollections` | `collection` | — | The current form field model used for validation. |
| `viewer.showNotificationPopup(message)` | `function` | — | Displays validation errors to the user. |
| `viewer.serviceUrl` | `string` | (runtime) | Backend endpoint base used by viewer service operations. |

---

## 7. Testing Checklist

- [ ] Predefined fields load — Manual test: open page; verify Textbox/RadioButton/CheckBox/Signature fields are visible.
- [ ] Required validation — Manual test: leave a required field empty and trigger validation; confirm notification popup shows field names.
- [ ] serviceUrl toggle reload — Manual test: toggle UI and confirm viewer reloads and still shows the form.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §2, §3, §4, §5, §6 | Views/PdfViewer/FormDesigner.cshtml | Created spec for Form Designer sample. |

---

## 9. Technical Details

### Main files:
- Views/PdfViewer/FormDesigner.cshtml

### Dependencies:
- PDF loaded via `DocumentPath('https://cdn.syncfusion.com/content/pdf/form-designer.pdf')`
- PDF Viewer client library loaded via `ResourceUrl('https://cdn.syncfusion.com/ej2/23.2.6/dist/ej2-pdfviewer-lib')`

### Known issues / edge cases:
- `documentLoad(arg)` only adds fields when `arg.documentName === 'form-designer.pdf'`.
