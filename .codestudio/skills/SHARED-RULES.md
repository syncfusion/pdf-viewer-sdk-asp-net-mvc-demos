# Shared Rules — Spec Skills

These rules apply to both spec-create and spec-update. They ensure specs are accurate, focused, and avoid wasted work.

---

## Core Reading Rules

### Search First, Read Focused
Always search for a symbol before reading it. Never open and scan a whole file.
1. Search to find the exact location (file + line range) of what you need.
2. Read only that specific block (method body, field declaration, etc.).
3. If that code calls another relevant method, add it to a "to-read" list and repeat.

### Reading Limits (2000 lines per block)
- Keep a running count of lines read.
- When the next read would exceed 2000 lines total, stop.
- Ask the user: "I've read 2000 lines. Continue? (yes/no)"
- Only resume if they say yes. Reset the counter to 0.

### Verify Before Writing (No-Prediction Rule)
Only write names, methods, and properties that you have actually read from source code in this session. For `spec-update`, you can also use names already in the existing spec if they haven't changed.
- If you don't have a source read, write `[TODO - not yet analyzed]` instead.
- Never guess or infer names from patterns or conventions.

### Read Once, Use Everywhere (Cache Rule)
After reading a method or field, extract all important details immediately:
- Which flags does it touch?
- What other methods does it call?
- What are its inputs, outputs, and side effects?
- Any code comments like `// TODO` or `// FIXME`?

Store this information and reuse it across all sections (Sec.2, Sec.4, Sec.5, Sec.6, Sec.9). Never re-read the same method twice.

For `spec-update`: if a method is already described in the existing spec and hasn't changed, use the existing description as your cache instead of re-reading.

---

## Flow Coverage Checklist

Before filling the Data Flows section (Sec.4), check that you've traced through these common behaviors. Mark each as covered or "N/A - doesn't apply."

| Behavior Type | Example |
|---|---|
| **User creates via UI** | Toolbar click → activation → mouse placement → object created |
| **Programmatic creation** | `addAnnotation()` API called → internal creation → render |
| **Edit existing object** | Double-click object → editor opens → changes applied |
| **Change properties** | User picks new color → method updates properties → render |
| **Drag or resize** | Mouse move on object → calculation → bounds update → render |
| **Undo/Redo** | Undo triggered → revert last action to previous state |
| **Load from server** | Import from external source → render on page |
| **Save/Export** | Export to JSON or file format |
| **Zoom adjustment** | Zoom changes → scale recalculation |
| **Cleanup** | Object deleted or module destroyed → remove listeners and data |

---

## How to Document Flows (Sec.4)

Every flow must tell a complete story from start to finish:
- **Start:** The user action or API call that kicks it off (e.g., "Toolbar button clicked" or "addAnnotation() called")
- **Middle:** Each method called, with file name in parentheses
- **End:** The final result (e.g., page updated, data saved, UI refreshed)

> important - flow chain must be in the single line 

Example: `User clicks color picker → updateColor() (toolbar.ts) → modifyAnnotation() (annotation.ts) → render() (render.ts)`

If a method is in a file you didn't analyze, write: `→ [TODO: continues in filename.ts]`

---

### Anti-Patterns to Avoid

These patterns lead to incomplete or incorrect documentation:

| Anti-Pattern | ❌ Don't Do This | ✅ Do This Instead |
|---|---|---|
| **Missing callers** | save<Module>Annotations → serializeBounds → serializeColor → JSON.stringify | [user clicks Download] → createRequestForDownload → saveDocument → constructJsonDownload → save<Module>Annotations → serializeBounds → getRotationValue → serializeColor → getPaddingValues → JSON.stringify → [jsonObject['<moduleKey>']] → saveDocument → getDocumentAsUint8Array → orderAnnotations → [case '<ShapeType>'] → annotationRenderer.add<Module>(details, page) (annotation-renderer.ts) |
| **Missing persistence leaf** | renderAnnotations → pdfViewer.add → renderDrawing | renderPageAnnotations (pdfviewer-base.ts) → render<Module>Annotations → [build annotation model] → pdfViewer.add → [text-alignment wrappers if applicable] → storeAnnotations → nodePropertyChange → renderDrawing |
| **Incomplete trace for user entry points** | Tracing stops at import helper or utility without reaching final state change | Complete trace must run all the way to rendering, file saving, DOM updates, or final state persistence |

**Rule:** Every flow originating from a user-provided entry point must start at the user/API trigger and end at the observable result (rendering, save, state change).

---

## Code Location Reference

Use these folder locations to find code in the ASP.NET MVC Samples:

| Component | Folder |
|---|---|
| Sample root | `Views/PdfViewer/` |
| Default samples | `Views/PdfViewer/Default.cshtml` |
| Annotations | `Views/PdfViewer/Annotations.cshtml` |
| Forms | `Views/PdfViewer/FormFilling.cshtml`, `Views/PdfViewer/FormDesigner.cshtml` |
| Signatures | `Views/PdfViewer/VisibleDigitalSignature.cshtml`, `Views/PdfViewer/InvisibleDigitalSignature.cshtml` |
| Organize pages | `Views/PdfViewer/OrganizePages.cshtml` |
| Custom toolbar | `Views/PdfViewer/CustomToolbar.cshtml` |
| Custom context menu | `Views/PdfViewer/ContextMenu.cshtml` |

---

## Quality Checklist (for all outputs)

Before finishing:
- ✓ Every method, flag, or property name came from reading actual source code (or exists in the current spec).
- ✓ No guessing or inferring names.
- ✓ Each method read only once; all sections reuse that cached information.
- ✓ No copy-pasting raw code; only summaries.
- ✓ Data flows start with the user action/API and end with the final result (no truncated chains).
- ✓ All flow families are checked (mark "N/A" if not applicable).
- ✓ Write `[TODO - not yet analyzed]` for anything not yet confirmed from source.
