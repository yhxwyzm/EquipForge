namespace EquipForge.Abstractions.Alarms;

/// <summary>Describes the operational impact of an alarm.</summary>
public enum AlarmSeverity
{
    /// <summary>Provides information without indicating abnormal equipment behavior.</summary>
    Information = 0,

    /// <summary>Indicates an abnormal condition that may require operator attention.</summary>
    Warning,

    /// <summary>Indicates a condition that prevents or degrades normal operation.</summary>
    Error,

    /// <summary>Indicates a severe condition requiring immediate attention.</summary>
    Critical
}

/// <summary>Defines static alarm metadata supplied by an equipment-specific application.</summary>
/// <param name="Code">The stable, equipment-specific alarm code.</param>
/// <param name="Name">The human-readable alarm name.</param>
/// <param name="Severity">The operational severity.</param>
/// <param name="RequiresAcknowledgement">Whether an operator acknowledgement is required.</param>
/// <param name="Description">An optional detailed description or recommended response.</param>
public sealed record AlarmDefinition(
    string Code,
    string Name,
    AlarmSeverity Severity,
    bool RequiresAcknowledgement = true,
    string? Description = null);

/// <summary>Represents one occurrence of an alarm during its lifecycle.</summary>
/// <param name="Id">The unique occurrence identifier.</param>
/// <param name="Definition">The static alarm definition.</param>
/// <param name="Source">The module or subsystem that raised the alarm.</param>
/// <param name="RaisedAt">The time at which the occurrence was raised.</param>
/// <param name="Message">Optional occurrence-specific diagnostic information.</param>
/// <param name="AcknowledgedAt">The time at which an operator acknowledged the occurrence.</param>
/// <param name="AcknowledgedBy">The identity of the acknowledging operator.</param>
/// <param name="ClearedAt">The time at which the abnormal condition ended.</param>
public sealed record AlarmOccurrence(
    Guid Id,
    AlarmDefinition Definition,
    string Source,
    DateTimeOffset RaisedAt,
    string? Message = null,
    DateTimeOffset? AcknowledgedAt = null,
    string? AcknowledgedBy = null,
    DateTimeOffset? ClearedAt = null)
{
    /// <summary>Gets a value indicating whether the occurrence has not been cleared.</summary>
    public bool IsActive => ClearedAt is null;

    /// <summary>Gets a value indicating whether the acknowledgement requirement is satisfied.</summary>
    public bool IsAcknowledged => !Definition.RequiresAcknowledgement || AcknowledgedAt is not null;
}

/// <summary>Identifies the lifecycle change represented by an alarm notification.</summary>
public enum AlarmChangeKind
{
    /// <summary>A new alarm occurrence was raised.</summary>
    Raised = 0,

    /// <summary>An active alarm occurrence was acknowledged.</summary>
    Acknowledged,

    /// <summary>An active alarm occurrence was cleared.</summary>
    Cleared
}

/// <summary>Provides data for an alarm lifecycle change.</summary>
/// <param name="kind">The kind of lifecycle change.</param>
/// <param name="alarm">The alarm occurrence after the change.</param>
public sealed class AlarmChangedEventArgs(AlarmChangeKind kind, AlarmOccurrence alarm) : EventArgs
{
    /// <summary>Gets the kind of lifecycle change.</summary>
    public AlarmChangeKind Kind { get; } = kind;

    /// <summary>Gets the alarm occurrence after the change.</summary>
    public AlarmOccurrence Alarm { get; } = alarm;
}

/// <summary>Defines domain-level alarm operations without prescribing UI, persistence, hardware, or factory protocols.</summary>
public interface IAlarmService
{
    /// <summary>Gets a snapshot of the currently active alarm occurrences.</summary>
    IReadOnlyList<AlarmOccurrence> Active { get; }

    /// <summary>Gets a snapshot of all recorded alarm occurrences.</summary>
    IReadOnlyList<AlarmOccurrence> History { get; }

    /// <summary>Occurs after an alarm lifecycle change.</summary>
    event EventHandler<AlarmChangedEventArgs>? Changed;

    /// <summary>Raises an alarm occurrence, or returns the existing active occurrence for the same code and source.</summary>
    /// <param name="definition">The alarm definition.</param>
    /// <param name="source">The module or subsystem reporting the alarm.</param>
    /// <param name="message">Optional occurrence-specific diagnostic information.</param>
    /// <returns>The new or existing active occurrence.</returns>
    AlarmOccurrence Raise(AlarmDefinition definition, string source, string? message = null);

    /// <summary>Acknowledges an active alarm occurrence.</summary>
    /// <param name="occurrenceId">The occurrence identifier.</param>
    /// <param name="operatorId">The identity of the acknowledging operator.</param>
    /// <returns><see langword="true"/> when the occurrence was acknowledged; otherwise <see langword="false"/>.</returns>
    bool Acknowledge(Guid occurrenceId, string operatorId);

    /// <summary>Clears an active alarm occurrence.</summary>
    /// <param name="occurrenceId">The occurrence identifier.</param>
    /// <returns><see langword="true"/> when the occurrence was cleared; otherwise <see langword="false"/>.</returns>
    bool Clear(Guid occurrenceId);
}
