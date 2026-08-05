using EquipForge.Abstractions.Equipment;

namespace EquipForge.Runtime.Equipment;

/// <summary>
/// Provides a thread-safe status store suitable for simulators and early HMI integration.
/// A future control runtime can replace it without changing HMI consumers.
/// </summary>
public sealed class EquipmentStatusStore : IEquipmentStatusSource, IEquipmentStatusSink
{
    private readonly object _gate = new();
    private readonly TimeProvider _timeProvider;
    private readonly Dictionary<string, ModuleStatus> _modules = new(StringComparer.OrdinalIgnoreCase);
    private EquipmentState _state = EquipmentState.Unknown;
    private string? _detail;
    private DateTimeOffset _updatedAt;

    /// <summary>Initializes a new instance of the <see cref="EquipmentStatusStore"/> class.</summary>
    /// <param name="equipmentId">The stable equipment identifier.</param>
    /// <param name="timeProvider">
    /// The time provider used to timestamp status changes, or <see langword="null"/> to use system time.
    /// </param>
    public EquipmentStatusStore(string equipmentId, TimeProvider? timeProvider = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(equipmentId);
        EquipmentId = equipmentId;
        _timeProvider = timeProvider ?? TimeProvider.System;
        _updatedAt = _timeProvider.GetUtcNow();
    }

    /// <summary>Gets the stable equipment identifier.</summary>
    public string EquipmentId { get; }

    /// <summary>Gets an immutable snapshot of the current equipment and module status.</summary>
    public EquipmentStatusSnapshot Current
    {
        get
        {
            lock (_gate)
            {
                return CreateSnapshot();
            }
        }
    }

    /// <summary>Occurs after the equipment or a module changes state.</summary>
    public event EventHandler<EquipmentStatusChangedEventArgs>? Changed;

    /// <summary>Updates the high-level equipment state.</summary>
    /// <param name="state">The new equipment state.</param>
    /// <param name="detail">Optional state-specific detail.</param>
    public void SetEquipmentState(EquipmentState state, string? detail = null)
    {
        EquipmentStatusSnapshot snapshot;

        lock (_gate)
        {
            _state = state;
            _detail = detail;
            _updatedAt = _timeProvider.GetUtcNow();
            snapshot = CreateSnapshot();
        }

        Changed?.Invoke(this, new EquipmentStatusChangedEventArgs(snapshot));
    }

    /// <summary>Adds or updates the high-level state of a module.</summary>
    /// <param name="moduleId">The stable module identifier.</param>
    /// <param name="displayName">The human-readable module name.</param>
    /// <param name="state">The new module state.</param>
    /// <param name="detail">Optional state-specific detail.</param>
    public void SetModuleState(
        string moduleId,
        string displayName,
        ModuleState state,
        string? detail = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(moduleId);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        EquipmentStatusSnapshot snapshot;

        lock (_gate)
        {
            var now = _timeProvider.GetUtcNow();
            _modules[moduleId] = new ModuleStatus(moduleId, displayName, state, now, detail);
            _updatedAt = now;
            snapshot = CreateSnapshot();
        }

        Changed?.Invoke(this, new EquipmentStatusChangedEventArgs(snapshot));
    }

    private EquipmentStatusSnapshot CreateSnapshot() => new(
        EquipmentId,
        _state,
        _updatedAt,
        _modules.Values.OrderBy(module => module.Id, StringComparer.OrdinalIgnoreCase).ToArray(),
        _detail);
}
