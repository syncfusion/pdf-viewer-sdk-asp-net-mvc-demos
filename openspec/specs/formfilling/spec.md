# Form Filling — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/FormFilling.cshtml

---

## 1. Purpose

This module demonstrates the PDF Viewer’s Form Filling validation workflow by loading a form-filling document from the CDN and enabling required-field validation. It also supports an optional `viewer.serviceUrl` toggle reload mechanism. It is not responsible for server-side persistence of edited form data.

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `viewer.serviceUrl` | `string` | `change(args)` | `change(args)` | Switches viewer behavior between standalone (`''`) and server mode (`@serviceUrl`). |

---

## 3. How It Should Work (Requirements)

### Requirement: Validate required fields and show popup

Users should receive feedback when required form fields are empty or invalid.

#### Scenario: Missing required fields
- **GIVEN** one or more fields marked required are invalid
- **WHEN** the viewer invokes `ValidateFormFields('validateFormFields')`
- **THEN** `validateFormFields(args)` builds a message listing missing fields
- **AND THEN** it calls `viewer.showNotificationPopup(errorMessage)`.

---

### Requirement: Toggle serviceUrl reloads viewer

When the UI triggers `change(args)`, the viewer reloads and applies the updated `serviceUrl`.

#### Scenario: args.checked toggles standalone/server
- **GIVEN** the UI sends `args.checked`
- **WHEN** `change(args)` runs
- **THEN** set `viewer.serviceUrl = ''` (checked) or `@serviceUrl` (unchecked)
- **AND THEN** call `viewer.dataBind()` and `viewer.load(viewer.documentPath, null)`.

---

## 4. How It Actually Works (Data Flows)

### Flow 1: ValidateFormFields scans formFieldCollections

`ValidateFormFields(validateFormFields) → validateFormFields(args)`
→ `viewer = document.getElementById('pdfviewer').ej2_instances[0]`
→ `forms = viewer.formFieldCollections`
→ for each `forms[i]` where `forms[i].isRequired == true`:
- detect invalid state for Checkbox (`isChecked == false`)
- detect invalid state for RadioButton (first selected logic)
- detect invalid state for text-like fields (`forms[i].value == ''`)
→ if `errorMessage != 'Required Field(s): '`: `viewer.showNotificationPopup(errorMessage)`

- **Entry point:** `validateFormFields(args)` in Views/PdfViewer/FormFilling.cshtml
- **EJ2 API call:** `viewer.showNotificationPopup(...)`

---

### Flow 2: serviceUrl toggle reload

`UI triggers change(args) → change(args)`
→ `viewer = document.getElementById('pdfviewer').ej2_instances[0]`
→ if `args.checked`:
- `viewer.serviceUrl = ''`
- else `viewer.serviceUrl = '@serviceUrl'`
→ `viewer.dataBind()`
→ `viewer.load(viewer.documentPath, null)`

- **Entry point:** `change(args)` in Views/PdfViewer/FormFilling.cshtml

---

## 5. Where to Start Debugging (Entry Points)

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `validateFormFields(args)` | Views/PdfViewer/FormFilling.cshtml | Validation popup is missing or wrong | `viewer.formFieldCollections` values | Iterates required fields and calls `viewer.showNotificationPopup(...)`. |
| `change(args)` | Views/PdfViewer/FormFilling.cshtml | serviceUrl toggle doesn’t reload | `args.checked` | Updates `viewer.serviceUrl`, binds, reloads document. |

---

## 6. Public Settings / API

| Property | Type | Default | What it controls |
|---|---|---|---|
| `viewer.formFieldCollections` | `collection` | — | Form state model used by validation. |
| `viewer.showNotificationPopup(message)` | `function` | — | Displays validation error. |
| `viewer.serviceUrl` | `string` | — | Backend base used when not in standalone. |

---

## 7. Testing Checklist

- [ ] Validation popup shows correct missing fields — Manual test: clear a required field; trigger validation; verify message lists its name.
- [ ] serviceUrl toggle reload — Manual test: toggle UI and ensure the PDF reloads with the same form state model.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §2, §3, §4, §5, §6 | Views/PdfViewer/FormFilling.cshtml | Created spec for Form Filling sample. |

---

## 9. Technical Details

### Main files:
- Views/PdfViewer/FormFilling.cshtml

### Dependencies:
- PDF Viewer configuration uses `DocumentPath('https://cdn.syncfusion.com/content/pdf/form-filling-document.pdf')`
- Client resources loaded via `ResourceUrl('https://cdn.syncfusion.com/ej2/23.2.6/dist/ej2-pdfviewer-lib')`
