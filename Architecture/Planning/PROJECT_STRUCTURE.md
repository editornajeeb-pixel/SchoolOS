# Initial Project Structure

This is a framework-neutral Phase 0 skeleton. It deliberately contains no production source files because the architecture does not yet select a Windows desktop technology stack.

```text
Source/
  Application/       application shell and composition root
  Modules/           independently owned feature modules
  Shared/
    Components/      reusable presentation components
    Models/          shared contracts and value objects
    Repositories/    persistence abstractions
    Services/        shared application services
    Utilities/       cross-cutting utilities
  Infrastructure/    database, storage, licensing, logging adapters
  Assets/            runtime assets bundled with the application
  Localization/      localization resources
  Printing/          print abstractions and layouts
  Reports/           report abstractions and templates
Tests/
  Unit/
  Integration/
  UI/
Config/              environment-independent configuration templates
Build/               reproducible build and packaging definitions
Deployment/          installer, update, and rollback material
Architecture/Planning/ validation and roadmap artifacts
Scripts/             non-production build, validation, and tooling scripts
```

Each future module must follow the documented module layout (`Presentation`, `Business`, `Data`, `Models`, `Repositories`, `Services`, `Widgets`, `Dialogs`, `Reports`, `Print`, `Assets`, `Tests`, `Documentation`) once the selected technology makes those directories concrete.
