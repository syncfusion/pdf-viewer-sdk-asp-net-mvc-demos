# Multi-Format Viewer — Spec & Debugging Map

> **Status:** complete
> **Last updated:** 2026-04-10
> **Analyzed files:** Views/PdfViewer/MultiFormatViewer.cshtml

---

## 1. Purpose

This module loads non-PDF file formats (Word/Excel/PowerPoint/Image/PDF) by uploading or selecting a file, posting it to the server for conversion (`~/api/PdfViewer/LoadFile`), and then feeding the converted PDF back into the PDF Viewer by setting `viewer.documentPath`. It also provides upload/download progress visualization and supports optional `viewer.serviceUrl` toggling with reload.

---

## 2. Key Flags & State

| Flag / State | Type | Set by | Cleared by | What it means |
|---|---|---|---|---|
| `uploadProgressValue` | `number` | progress event handler in `readURL(...)` | reset to `0` in `documentLoaded()` | Tracks upload progress percentage. |
| `pdfViewerProgressValue` | `number` | `ajaxRequestSuccess(...)` and `documentLoaded()` | reset to `0` in `documentLoaded()` | Tracks progress stage for PDF Viewer loading. |
| `filesData` | `array` | `onSelect(...)` and concatenation | — | Tracks queued files for conversion/loading. |

---

## 3. How It Should Work (Requirements)

### Requirement: Upload/select a supported file and load converted PDF

Users should be able to browse or drop a file and see it rendered in the PDF Viewer.

#### Scenario: Select a supported non-PDF file
- **GIVEN** the selected file has an allowed extension and size
- **WHEN** `onSelect(args)` runs
- **THEN** it validates extension and size
- **AND THEN** it calls `formSelectedData(validFiles[0], uploadObj)`
- **THEN** `formSelectedData(...)` and `readURL(...)` post the file content to the server
- **AND THEN** on XHR success it sets `viewer.documentPath = this.responseText`
- **AND THEN** shows the `#pdfviewer-container`.

---

### Requirement: Progress bar updates across upload + load

#### Scenario: Progress updates during conversion and viewer load
- **GIVEN** a file is uploaded
- **WHEN** XHR upload emits `progress`
- **THEN** update `uploadProgressValue` and call `updateProgressBar(totalProgress)`
- **AND WHEN** the viewer fires `AjaxRequestSuccess('ajaxRequestSuccess')` with `action === 'Load'`
- **THEN** set `pdfViewerProgressValue = 50` and update progress
- **AND WHEN** `DocumentLoad(documentLoaded)` runs
- **THEN** set `pdfViewerProgressValue = 100`, update the bar, and then hide the linear progress UI and reset the progress values.

---

### Requirement: serviceUrl toggle reloads viewer

#### Scenario: Toggle args.checked updates viewer.serviceUrl
- **GIVEN** `change(args)` receives `args.checked`
- **WHEN** it runs
- **THEN** set `viewer.serviceUrl = ''` (checked) or `@serviceUrl` (unchecked)
- **AND THEN** call `viewer.dataBind()` and `viewer.load(viewer.documentPath, null)`.

---

## 4. How It Actually Works (Data Flows)

### Flow 1: Browse button triggers file selection

`browseClick(args)`
→ programmatically click the hidden uploader button via DOM
→ `return false`

- **Entry point:** `browseClick(args)` in Views/PdfViewer/MultiFormatViewer.cshtml

---

### Flow 2: Validate selection, set viewer filenames, and start upload conversion

`Uploader.Selected(onSelect) → onSelect(args)`
→ reset progressbar via `progressBarValue.value = 0` and `refresh()`
→ display/hide UI blocks
→ `validFiles = args.filesData`
→ validate `extensions.includes(validFiles[0].type)` and size for non-pdfs
→ set filename into DOM and viewer:
- `document.getElementById("fileName").innerHTML = args.filesData[0].name`
- `viewer.downloadFileName = args.filesData[0].name`
- `viewer.exportAnnotationFileName = args.filesData[0].name`
→ call `formSelectedData(validFiles[0], uploadObj)`
→ accumulate `filesData` and compute `totalProgress`
→ `updateProgressBar(totalProgress)` and update `#progress-status`

- **Entry point:** `onSelect(args)`
- **Important state:** `uploadProgressValue`, `pdfViewerProgressValue`

---

### Flow 3: Upload conversion to server and set viewer documentPath

`formSelectedData(file, proxy)`
→ `liEle = ej.base.createElement('li', ...)`
→ `proxy.fileList.push(liEle)`
→ `readURL(liEle, file)`

`readURL(li, args)`
→ create `FileReader()` and `reader.readAsDataURL(file)`
→ on reader load:
- build JSON payload: `{ data: reader.result, type: type }`
- `xhr.open('Post', url, true)` and `xhr.setRequestHeader('Content-type', 'application/json; charset=UTF-8')`
- upload `progress` event updates `uploadProgressValue` and calls `updateProgressBar(totalProgress)`
- on `xhr.onload`:
  - `viewer = document.getElementById("pdfviewer").ej2_instances[0]`
  - `viewer.documentPath = this.responseText`
  - set `pdfViewerProgressValue = 20`
  - update progress and show viewer container

- **Entry point:** `readURL(li, args)`
- **Server:** `const url = '@Url'` where `Url = ~/api/PdfViewer/LoadFile`

---

### Flow 4: Progress stage during viewer load

`AjaxRequestSuccess(ajaxRequestSuccess) → ajaxRequestSuccess(args)`
→ if `args.action === "Load"` set `pdfViewerProgressValue = 50`
→ update progress bar and status

---

### Flow 5: DocumentLoad completes progress and hides linear progress UI

`DocumentLoad(documentLoaded) → documentLoaded()`
→ set `pdfViewerProgressValue = 100`
→ update progress and `#progress-status`
→ after 1s:
- `linearProgressBar.style.display = 'none'`
- `uploadedMessage.style.display = 'block'`
- reset `uploadProgressValue = 0`, `pdfViewerProgressValue = 0`
- reset progressBarValue to `0`

---

### Flow 6: serviceUrl toggle reload

`change(args)`
→ if `args.checked` set `viewer.serviceUrl = ''` else `viewer.serviceUrl = '@serviceUrl'`
→ `viewer.dataBind()`
→ `viewer.load(viewer.documentPath, null)`

---

## 5. Where to Start Debugging (Entry Points)

| Method | File | Start here when… | What it takes | What it does |
|---|---|---|---|---|
| `onSelect(args)` | Views/PdfViewer/MultiFormatViewer.cshtml | Wrong file rejected or upload UI doesn’t start | `args.filesData` | Validates extension/size, sets viewer names, and calls `formSelectedData(...)`. |
| `readURL(li, args)` | Views/PdfViewer/MultiFormatViewer.cshtml | Conversion request fails or viewer never renders | file reader output and server response | Posts to `~/api/PdfViewer/LoadFile` and sets `viewer.documentPath` from response. |
| `ajaxRequestSuccess(args)` | Views/PdfViewer/MultiFormatViewer.cshtml | Progress doesn’t update during viewer load | `args.action` | Updates `pdfViewerProgressValue` for action `Load`. |
| `documentLoaded()` | Views/PdfViewer/MultiFormatViewer.cshtml | Linear progress never hides / progress values not reset | DocumentLoad event | Completes progress and hides linear progress UI. |
| `change(args)` | Views/PdfViewer/MultiFormatViewer.cshtml | serviceUrl toggle doesn’t reload | `args.checked` | Updates `viewer.serviceUrl`, binds, reloads. |

---

## 6. Public Settings / API

| Property | Type | Default | What it controls |
|---|---|---|---|
| `viewer.documentPath` | `string` | — | Points PDF Viewer at the converted document returned by the server. |
| `viewer.serviceUrl` | `string` | — | Backend base for viewer service operations. |
| `ProgressBar.value` and `ProgressBar.refresh()` | `number` / `function` | — | Upload progress visualization. |

---

## 7. Testing Checklist

- [ ] Load a Word file — Manual test: select .doc/.docx; confirm viewer renders converted PDF.
- [ ] Reject unsupported file — Manual test: choose unsupported extension; confirm “FailedMessage”.
- [ ] Size validation for non-PDF — Manual test: select >4MB non-pdf; confirm `fileSizeValidation` message.
- [ ] Progress updates — Manual test: confirm progress increments during upload and reaches 100% on `DocumentLoad`.
- [ ] serviceUrl toggle reload — Manual test: toggle UI and confirm viewer reloads the currently converted document.

---

## 8. Change History

| Date | Type | Sections Updated | Files Changed | What changed |
|---|---|---|---|---|
| 2026-04-10 | initial-spec | §2, §3, §4, §5, §6 | Views/PdfViewer/MultiFormatViewer.cshtml | Created spec for Multi-Format Viewer sample. |

---

## 9. Technical Details

### Main files:
- Views/PdfViewer/MultiFormatViewer.cshtml

### Server endpoint:
- `~/api/PdfViewer/LoadFile` receives JSON `{ data: base64, type: extensionType }` and returns a value that is assigned directly to `viewer.documentPath`.

### Notable EJ2 callbacks:
- `DocumentLoad(documentLoaded)`
- `AjaxRequestSuccess(ajaxRequestSuccess)`
