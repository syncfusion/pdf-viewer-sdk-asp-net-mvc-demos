# PROJECT-STATE

Measured. NOT RUN is not PASS.

| Check | Result | Evidence |
|---|---|---|
| `dotnet build EJ2MVCSampleBrowser.csproj` | FAIL then SKIPPED (user-approved) | MSB4019: `Microsoft.WebApplication.targets` missing on the .NET 10 SDK in the sandbox. User said skip. |
| Lint | NOT RUN | no lint script in `package.json` |
| Typecheck | NOT RUN | no `tsconfig.json` |
| Tests | NOT RUN | no test suite. Never claim tests pass. |
| Harness validate / verify / doctor | NOT RUN until this session records them | see later commits |

## Repo facts

- Framework: ASP.NET MVC 5, `EJ2MVCSampleBrowser.csproj`, net47.
- Samples: `Views/PdfViewer/*.cshtml` + `Controllers/PdfViewer/*Controller.cs`.
- npm build script exists (`gulp generate-searchlist && ...`) but the confirmed build gate is `dotnet build EJ2MVCSampleBrowser.csproj`.
- `package-lock.json` is gitignored and not in the tree.
- Tier: L0. No coverage or mutation gates. No TDD.
