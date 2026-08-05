# Architecture boundary

## Why a common framework is possible

Semiconductor equipment is usually non-standard at the mechanism and process level. That does not mean every software concern is unique. The framework standardizes the lifecycle and extension points of common concepts while leaving equipment-specific definitions to adopters.

The framework owns **how** alarms and recipes behave. An equipment project owns **which** alarms and recipe fields exist.

## Dependency direction

```text
Equipment-specific HMI / application
              |
              v
        Abstractions <--- optional adapters (WPF, Prism, storage, protocols)
              ^
              |
       Default Runtime
              ^
              |
 Simulator today / Equipment-control runtime later
```

Rules:

1. `Abstractions` has no dependency on UI, database, PLC, or protocol packages.
2. HMI consumes read-side contracts such as `IEquipmentStatusSource`.
3. Simulators or a future control runtime own write-side contracts such as `IEquipmentStatusSink`.
4. Alarm persistence and SECS/GEM forwarding observe the alarm domain; they do not define it.
5. Recipe payloads belong to the equipment project and stay strongly typed.
6. Safety interlocks and hard real-time protection remain in suitable controllers and hardware.

## Planned package seams

Possible future packages, only when their contracts are proven:

- `EquipForge.Hmi.Wpf`
- `EquipForge.Hmi.Prism`
- `EquipForge.Persistence.Json`
- `EquipForge.Persistence.Sqlite`
- `EquipForge.Communication.SecsGem`
- `EquipForge.Control.Abstractions`
- vendor-specific PLC adapters

The core must not require any of these packages.
