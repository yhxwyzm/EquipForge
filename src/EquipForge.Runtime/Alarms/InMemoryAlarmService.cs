using EquipForge.Abstractions.Alarms;

namespace EquipForge.Runtime.Alarms;

/// <summary>
/// Provides an in-memory alarm service with one active occurrence per alarm code and source.
/// Persistence and protocol forwarding are intentionally separate extensions.
/// </summary>
public sealed class InMemoryAlarmService : IAlarmService
{
    private readonly object _gate = new();
    private readonly TimeProvider _timeProvider;
    private readonly List<AlarmOccurrence> _history = [];

    /// <summary>Initializes a new instance of the <see cref="InMemoryAlarmService"/> class.</summary>
    /// <param name="timeProvider">
    /// The time provider used to timestamp lifecycle changes, or <see langword="null"/> to use system time.
    /// </param>
    public InMemoryAlarmService(TimeProvider? timeProvider = null)
    {
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    /// <summary>Gets a snapshot of the currently active alarm occurrences.</summary>
    public IReadOnlyList<AlarmOccurrence> Active
    {
        get
        {
            lock (_gate)
            {
                return _history.Where(alarm => alarm.IsActive).ToArray();
            }
        }
    }

    /// <summary>Gets a snapshot of all recorded alarm occurrences.</summary>
    public IReadOnlyList<AlarmOccurrence> History
    {
        get
        {
            lock (_gate)
            {
                return _history.ToArray();
            }
        }
    }

    /// <summary>Occurs after an alarm lifecycle change.</summary>
    public event EventHandler<AlarmChangedEventArgs>? Changed;

    /// <summary>
    /// Raises an alarm occurrence, or returns the existing active occurrence for the same code and source.
    /// </summary>
    /// <param name="definition">The alarm definition.</param>
    /// <param name="source">The module or subsystem reporting the alarm.</param>
    /// <param name="message">Optional occurrence-specific diagnostic information.</param>
    /// <returns>The new or existing active occurrence.</returns>
    public AlarmOccurrence Raise(AlarmDefinition definition, string source, string? message = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.Code);
        ArgumentException.ThrowIfNullOrWhiteSpace(definition.Name);
        ArgumentException.ThrowIfNullOrWhiteSpace(source);

        AlarmOccurrence alarm;

        lock (_gate)
        {
            var existing = _history.LastOrDefault(candidate =>
                candidate.IsActive &&
                string.Equals(candidate.Definition.Code, definition.Code, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(candidate.Source, source, StringComparison.OrdinalIgnoreCase));

            if (existing is not null)
            {
                return existing;
            }

            alarm = new AlarmOccurrence(
                Guid.NewGuid(),
                definition,
                source,
                _timeProvider.GetUtcNow(),
                message);
            _history.Add(alarm);
        }

        Changed?.Invoke(this, new AlarmChangedEventArgs(AlarmChangeKind.Raised, alarm));
        return alarm;
    }

    /// <summary>Acknowledges an active alarm occurrence.</summary>
    /// <param name="occurrenceId">The occurrence identifier.</param>
    /// <param name="operatorId">The identity of the acknowledging operator.</param>
    /// <returns><see langword="true"/> when the occurrence was acknowledged; otherwise <see langword="false"/>.</returns>
    public bool Acknowledge(Guid occurrenceId, string operatorId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(operatorId);
        return Update(
            occurrenceId,
            alarm => alarm.IsActive && !alarm.IsAcknowledged,
            alarm => alarm with
            {
                AcknowledgedAt = _timeProvider.GetUtcNow(),
                AcknowledgedBy = operatorId
            },
            AlarmChangeKind.Acknowledged);
    }

    /// <summary>Clears an active alarm occurrence.</summary>
    /// <param name="occurrenceId">The occurrence identifier.</param>
    /// <returns><see langword="true"/> when the occurrence was cleared; otherwise <see langword="false"/>.</returns>
    public bool Clear(Guid occurrenceId) => Update(
        occurrenceId,
        alarm => alarm.IsActive,
        alarm => alarm with { ClearedAt = _timeProvider.GetUtcNow() },
        AlarmChangeKind.Cleared);

    private bool Update(
        Guid occurrenceId,
        Func<AlarmOccurrence, bool> predicate,
        Func<AlarmOccurrence, AlarmOccurrence> update,
        AlarmChangeKind changeKind)
    {
        AlarmOccurrence changed;

        lock (_gate)
        {
            var index = _history.FindIndex(alarm => alarm.Id == occurrenceId);
            if (index < 0 || !predicate(_history[index]))
            {
                return false;
            }

            changed = update(_history[index]);
            _history[index] = changed;
        }

        Changed?.Invoke(this, new AlarmChangedEventArgs(changeKind, changed));
        return true;
    }
}
