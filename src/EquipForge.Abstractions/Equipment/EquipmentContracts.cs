namespace EquipForge.Abstractions.Equipment;

/// <summary>Describes the high-level operational state exposed by an equipment application.</summary>
public enum EquipmentState
{
    /// <summary>The state has not yet been established.</summary>
    Unknown = 0,

    /// <summary>The equipment is unavailable for normal operation.</summary>
    Offline,

    /// <summary>The equipment is performing initialization.</summary>
    Initializing,

    /// <summary>The equipment is initialized and not processing.</summary>
    Idle,

    /// <summary>The equipment is performing production or another automatic operation.</summary>
    Running,

    /// <summary>The active operation is temporarily suspended.</summary>
    Paused,

    /// <summary>The equipment cannot continue normal operation because of a fault.</summary>
    Faulted,

    /// <summary>The equipment is in a maintenance-oriented operating mode.</summary>
    Maintenance
}

/// <summary>Describes the high-level state of an independently observable equipment module.</summary>
public enum ModuleState
{
    /// <summary>The module state has not yet been established.</summary>
    Unknown = 0,

    /// <summary>The module is unavailable for normal operation.</summary>
    Offline,

    /// <summary>The module is performing initialization.</summary>
    Initializing,

    /// <summary>The module is initialized and available.</summary>
    Ready,

    /// <summary>The module is performing an operation.</summary>
    Busy,

    /// <summary>The module operation is temporarily suspended.</summary>
    Paused,

    /// <summary>The module cannot continue normal operation because of a fault.</summary>
    Faulted,

    /// <summary>The module is in a maintenance-oriented operating mode.</summary>
    Maintenance
}

/// <summary>Represents the observable status of one equipment module.</summary>
/// <param name="Id">The stable module identifier.</param>
/// <param name="DisplayName">The human-readable module name.</param>
/// <param name="State">The current high-level module state.</param>
/// <param name="UpdatedAt">The time at which the status was last updated.</param>
/// <param name="Detail">Optional state-specific detail.</param>
public sealed record ModuleStatus(
    string Id,
    string DisplayName,
    ModuleState State,
    DateTimeOffset UpdatedAt,
    string? Detail = null);

/// <summary>Represents an immutable snapshot of equipment and module status.</summary>
/// <param name="EquipmentId">The stable equipment identifier.</param>
/// <param name="State">The current high-level equipment state.</param>
/// <param name="UpdatedAt">The time at which the snapshot was last updated.</param>
/// <param name="Modules">The module statuses included in the snapshot.</param>
/// <param name="Detail">Optional equipment-state detail.</param>
public sealed record EquipmentStatusSnapshot(
    string EquipmentId,
    EquipmentState State,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<ModuleStatus> Modules,
    string? Detail = null);

/// <summary>Provides data for an equipment status change.</summary>
/// <param name="snapshot">The status snapshot after the change.</param>
public sealed class EquipmentStatusChangedEventArgs(EquipmentStatusSnapshot snapshot) : EventArgs
{
    /// <summary>Gets the status snapshot after the change.</summary>
    public EquipmentStatusSnapshot Snapshot { get; } = snapshot;
}

/// <summary>Defines a read-only equipment status source intended for HMI and integrations.</summary>
public interface IEquipmentStatusSource
{
    /// <summary>Gets the latest status snapshot.</summary>
    EquipmentStatusSnapshot Current { get; }

    /// <summary>Occurs after equipment or module status changes.</summary>
    event EventHandler<EquipmentStatusChangedEventArgs>? Changed;
}

/// <summary>
/// Defines the write side of equipment status. Simulators can implement it today, while a future
/// control runtime can own it later. HMI code should depend on <see cref="IEquipmentStatusSource"/>.
/// </summary>
public interface IEquipmentStatusSink
{
    /// <summary>Updates the high-level equipment state.</summary>
    /// <param name="state">The new state.</param>
    /// <param name="detail">Optional state-specific detail.</param>
    void SetEquipmentState(EquipmentState state, string? detail = null);

    /// <summary>Adds or updates the high-level state of a module.</summary>
    /// <param name="moduleId">The stable module identifier.</param>
    /// <param name="displayName">The human-readable module name.</param>
    /// <param name="state">The new module state.</param>
    /// <param name="detail">Optional state-specific detail.</param>
    void SetModuleState(
        string moduleId,
        string displayName,
        ModuleState state,
        string? detail = null);
}
