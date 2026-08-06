# EquipForge

English | [简体中文](README.md)

**EquipForge** is an open-source, modular .NET foundation for building semiconductor equipment HMI applications.

Semiconductor equipment is often non-standard at the mechanism and process level, but equipment software repeatedly needs the same foundations: equipment status, module status, alarms, recipes, auditability, simulation, and integration seams. EquipForge standardizes those common concepts without prescribing a specific machine, PLC vendor, UI framework, database, or factory protocol.

> **Project status:** early architectural preview. The public API may change before the first stable release and the project is not yet intended for production equipment.

## Current scope

The first milestone provides:

- equipment and module status snapshots;
- alarm lifecycle management: raise, acknowledge, clear, and history;
- typed, validated, and versioned recipes;
- replaceable in-memory implementations for simulation and prototyping;
- a virtual single-chamber equipment sample;
- unit tests covering the initial runtime behavior.

## Design principles

1. **Equipment-independent core** — adopters define their own modules, alarms, recipes, and UI.
2. **UI-independent contracts** — the core does not depend on WPF, Prism, Avalonia, or any other UI stack.
3. **Replaceable infrastructure** — storage, HMI, protocols, and hardware integrations are optional adapters.
4. **Simulation first** — applications can be developed and tested without physical equipment.
5. **No direct PLC access from HMI** — UI code observes state and sends user intent instead of writing PLC addresses.
6. **Safety stays outside the PC framework** — hard real-time and personnel-safety interlocks belong in appropriate controllers and hardware.

## Repository structure

```text
src/
  EquipForge.Abstractions/       UI- and infrastructure-independent public contracts
  EquipForge.Runtime/            Replaceable default runtime implementations
samples/
  EquipForge.VirtualEquipment/   Simulated single-chamber equipment
tests/
  EquipForge.Runtime.Tests/      Runtime behavior tests
docs/
  architecture.md                Scope and dependency rules
```

## Requirements

- .NET 8 SDK or newer

## Build and run

```powershell
dotnet restore EquipForge.sln
dotnet test EquipForge.sln --configuration Release
dotnet run --project samples/EquipForge.VirtualEquipment --configuration Release
```

## Packages

The source projects are prepared as NuGet packages, but packages have not been published yet:

- `EquipForge.Abstractions`
- `EquipForge.Runtime`

Local package verification:

```powershell
dotnet pack EquipForge.sln --configuration Release --output artifacts/packages
```

## What EquipForge does not do yet

- PLC, robot, motion-controller, or vision SDK integration;
- automatic process/workflow execution and fault recovery;
- hard real-time control or safety interlocks;
- SECS/GEM, GEM300, or EDA integration;
- production persistence, identity, authorization, or audit storage;
- a WPF/Prism HMI shell.

These are expected to become optional packages after the core contracts are proven.

## Roadmap

Near-term priorities:

1. stabilize equipment status, alarms, and recipe contracts;
2. add persistence abstractions and a JSON/SQLite reference implementation;
3. build a minimal WPF HMI sample without coupling the core to WPF;
4. add user intent/command contracts and audit events;
5. define control-runtime boundaries before adding PLC adapters.

See [the architecture notes](docs/architecture.md) for the current dependency rules.

## Contributing

EquipForge is at an early stage, so design discussions and small, focused pull requests are especially valuable. Read [CONTRIBUTING.md](CONTRIBUTING.md) before proposing public API changes.

## License

Licensed under the [Apache License 2.0](LICENSE).
