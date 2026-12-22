---
id: public-api-stability
kind: policy
version: 1
appliesTo: [all]
severity: blocking
enforcedBy: [bugfix, reviewer]
---

# Policy: Public API Stability

Protects consumers of `@syncfusion/ej2-pdfviewer` from silent surface breakage.

---

## 1. What is public

- Exports from package entry (`src/index.ts` and documented re-exports).
- Public members on `PdfViewer` and shipped modules as documented for customers.
- Documented events, properties, methods, enums used by samples and wrappers (`blazor/`, framework demos).
- CSS class contracts the product documents for theming/customization.

Internal helpers under `Views/PdfViewer/` that are not exported are **not** public — still avoid casual renames across large surfaces without need ([`change-scope.md`](change-scope.md)).

---

## 2. Default rule

| Change | Allowed in a bug fix? |
|---|---|
| Bugfix preserving signatures and documented behaviour | Yes |
| New **optional** behaviour behind existing flags when requirement says so | Prefer `feature` with explicit API note |
| New exported type/method/property or required parameter | **No** — outside this harness (no API-change workflow); stop and ask the user |
| Remove/rename export, change enum values, change event args shape | **No** — park/breakage path |
| “Cleanup” unused public members | **No** without human + deprecation story |

Preserve public API stability is also a non-negotiable in product instructions.

---

## 3. Compatibility

- Additive optional parameters at the end only when safe and required.
- Prefer overload / optional fields over breaking required shape.
- Document any intentional break in task notes and CHANGELOG when the product process requires it.
- Wrappers (Blazor/React samples in-repo) are canaries — update only when API intentionally changes.

---

## 4. Verification

- Typecheck and compile must pass after surface edits.
- Specs covering the public method must encode old + new contracts when expanding.
- Do not use `any` to hide a broken public signature.
