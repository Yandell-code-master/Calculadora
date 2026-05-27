# AGENTS.md — DesktopApp

## Project Overview

.NET 8 Windows Forms (WinExe) calculator app in C#. Target framework: `net8.0-windows`. Uses `<ImplicitUsings>enable</ImplicitUsings>` and `<Nullable>enable</Nullable>`.

## Build & Run

```bash
# Build the project
dotnet build

# Build in Release mode
dotnet build -c Release

# Run the app
dotnet run --project DesktopApp/DesktopApp.csproj

# Clean build artifacts
dotnet clean
```

## No Tests Exist

This project has **no test project**, no test framework, and no test files. If adding tests:

```bash
# Create a test project (example for xUnit)
dotnet new xunit -n DesktopApp.Tests
dotnet add DesktopApp.Tests/DesktopApp.Tests.csproj reference DesktopApp/DesktopApp.csproj

# Run all tests
dotnet test

# Run a single test class
dotnet test --filter "FullyQualifiedName=Namespace.ClassName"

# Run a single test method
dotnet test --filter "FullyQualifiedName=Namespace.ClassName.MethodName"
```

## Code Style Guidelines

### Namespaces & Imports

- Use **file-scoped namespace declarations** (`namespace DesktopApp;` — though current code uses block-scoped `namespace DesktopApp { }`; prefer file-scoped for new files).
- Implicit usings are enabled (System, System.Collections.Generic, System.Linq, System.Threading.Tasks, System.Windows.Forms, etc. are auto-imported).
- Do not add `using` statements for types already covered by implicit usings.

### Formatting & Conventions

- Use **4-space indentation** (no tabs).
- Braces on new line (Allman style).
- `_` prefix for **private fields** (e.g., `private TextBox _txtPantalla;`). The existing code does NOT follow this (uses no prefix), but new code SHOULD follow `_camelCase` convention.
- Use `readonly` where applicable for fields initialized in constructor and never reassigned.
- Prefer `var` only when the type is obvious from the right-hand side.

### Naming

| Item | Convention | Example |
|------|-----------|---------|
| Classes | PascalCase | `Form1`, `Program` |
| Methods | PascalCase | `Boton_Click`, `ActualizarPantalla` |
| Fields (private) | `_camelCase` | `_primero`, `_segundo` |
| Local variables | camelCase | `valorTemporal`, `textoBoton` |
| Method parameters | camelCase | `sender`, `texto` |
| Event handlers | `ObjectName_EventName` | `btnIgual_Click`, `Form1_Load` |
| WinForms controls | `_` prefix + camelCase | `_txtPantalla`, `_btnIgual` |
| Constants | PascalCase | `const double Pi = 3.14;` |
| Public properties | PascalCase | `public string Resultado { get; set; }` |

### Types

- Use `double` for floating-point arithmetic (as existing code does).
- Use `string` (not `String`) for strings.
- Prefer `int` for whole numbers, `bool` for flags.
- Enable nullable reference types (already set in csproj). Use `string?` for nullable strings.

### Error Handling

- Use `double.TryParse()` instead of `double.Parse()` with try-catch (pattern already established).
- Use `if` guard clauses at the top of methods to fail fast.
- Display user-facing errors as `"Error"` strings on screen (calculator pattern), do not show raw exceptions.
- Avoid throwing exceptions in UI event handlers — handle gracefully.
- Division-by-zero must be explicitly checked (already done: `if (segundo != 0)`).

### Project Structure

```
DesktopApp.slnx
DesktopApp/
  DesktopApp.csproj
  Program.cs                 — Entry point, Application.Run
  Form1.cs                   — Main form logic (partial class)
  Form1.Designer.cs          — Auto-generated designer code (do NOT edit manually)
  Form1.resx                 — Resource file (do NOT edit manually)
  Sounds/                    — 6 WAVs from Naruto Storm 4 (embedded)
    numero.wav
    operador.wav
    funcion.wav
    clear.wav
    retroceso.wav
    jutsu.wav
  Fonts/                     — Ninja Naruto font (embedded)
    njnaruto.ttf
```

- Never manually edit `.Designer.cs` or `.resx` files — they are managed by the Windows Forms designer.
- If adding new forms (e.g., `Form2.cs`), create matching `Form2.Designer.cs` and `Form2.resx`.

### Event Handlers

- Wire events in the Designer file (`.Designer.cs`) using the `+=` syntax, e.g. `button.Click += Boton_Click;`.
- Use the shared event handler pattern for similar controls (e.g., `Boton_Click` handles multiple buttons).
- Event handler signature: `(object sender, EventArgs e)`.

### Documentation Comments

- Use `/// <summary>` XML doc comments only on public API surface and method-override pairs.
- Avoid inline comments for obvious code. The existing code has some Spanish TODO comments which are acceptable but prefer to remove before committing.

### WinForms-Specific Rules

- Set `Dock = DockStyle.Fill` for controls that should fill their parent container.
- Use `TableLayoutPanel` for grid-based button layouts.
- Call `ApplicationConfiguration.Initialize()` in `Main()` before creating forms.
- Decouple business logic from UI: consider extracting calculator logic into a separate class for testability.

### Publish as Standalone Exe

The app is configured to embed `Sounds/` and `Fonts/` as `EmbeddedResource` — they extract to `%TEMP%\KonohaCalculator\` on first run.

```bash
# Single-file self-contained (no .NET needed, ~155MB)
dotnet publish -c Release -r win-x64 --self-contained true ^
  -p:PublishSingleFile=true ^
  -p:IncludeNativeLibrariesForSelfExtract=true ^
  -p:DebugType=None -p:DebugSymbols=false ^
  -o ./publish

# Framework-dependent (needs .NET 8 runtime, ~500KB)
dotnet publish -c Release -r win-x64 --self-contained false ^
  -p:PublishSingleFile=true ^
  -o ./publish-fd
```

The published `.exe` is at `./publish/KonohaCalculator.exe`.

### GitHub Quick Start

```bash
# Create repo on github.com first (no README, no .gitignore)
git remote add origin https://github.com/TU-USUARIO/KonohaCalculator.git
git branch -M main
git commit -m "Initial commit: Konoha-themed calculator with Naruto sounds"
git push -u origin main
```

### Project Structure

```
DesktopApp/
  DesktopApp.csproj
  Program.cs                 — Entry point
  Form1.cs                   — Main form + Konoha theme + sounds
  Form1.Designer.cs          — Auto-generated (do NOT edit)
  Form1.resx                 — Resource file (do NOT edit)
  Sounds/                    — 6 WAVs from Naruto Storm 4 (embedded)
    numero.wav
    operador.wav
    funcion.wav
    clear.wav
    retroceso.wav
    jutsu.wav
  Fonts/                     — Ninja Naruto font (embedded)
    njnaruto.ttf
```

### IDE / Tooling

- Solution file: `DesktopApp.slnx` (new XML-based `.slnx` format).
- Project uses .NET SDK-style `.csproj`.
- Recommended VSCode extensions: `ms-dotnettools.csharp`, `ms-dotnettools.csdevkit`.
- To quickly check for compilation errors:
  ```bash
  dotnet build --no-restore
  ```
