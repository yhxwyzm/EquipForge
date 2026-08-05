## Summary

Describe what changed and why it belongs in a general-purpose equipment framework.

## Validation

- [ ] `dotnet format EquipForge.sln --verify-no-changes`
- [ ] `dotnet test EquipForge.sln --configuration Release`
- [ ] `dotnet pack EquipForge.sln --configuration Release --output artifacts/packages`

## API and architecture

- [ ] No public API change
- [ ] Public API change is documented and justified
- [ ] Core abstractions remain independent of UI, databases, PLC SDKs, and protocols
- [ ] Safety implications have been considered
