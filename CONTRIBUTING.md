# Contributing to EquipForge

Thank you for considering a contribution. EquipForge aims to become a small, dependable foundation rather than a collection of vendor-specific shortcuts.

## Before contributing

For bugs, documentation corrections, and small internal improvements, open a focused pull request.

For new public contracts, package boundaries, hardware abstractions, workflow engines, or protocol integrations, open an issue first. Public APIs are expensive to change once equipment projects depend on them.

## Development setup

Requirements:

- .NET 8 SDK or newer;
- Git.

Verify a change with:

```powershell
dotnet format EquipForge.sln --verify-no-changes
dotnet test EquipForge.sln --configuration Release
dotnet pack EquipForge.sln --configuration Release --output artifacts/packages
```

## Architectural rules

Contributions must preserve these boundaries:

1. `EquipForge.Abstractions` must not depend on UI frameworks, databases, PLC SDKs, or factory protocols.
2. Equipment-specific alarm catalogs and recipe payloads belong in adopter applications or optional packages.
3. HMI code must not become the owner of authoritative equipment state.
4. Vendor-specific integrations must sit behind explicit contracts and remain optional.
5. PC-side code must not claim to replace safety PLCs, hardwired interlocks, or hard real-time control.
6. A proposed abstraction should be supported by more than one realistic equipment use case.

## Pull requests

Please keep pull requests small and include:

- the problem being solved;
- why it belongs in a general-purpose framework;
- tests for behavioral changes;
- documentation for public API or architectural changes;
- compatibility considerations where relevant.

All builds treat compiler and analyzer warnings as errors.

## Commit style

Use concise imperative commit messages, for example:

```text
Add alarm acknowledgement policy
Document recipe storage boundary
Fix duplicate active alarm handling
```

## License

By contributing, you agree that your contributions will be licensed under the Apache License 2.0.
