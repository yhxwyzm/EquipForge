using EquipForge.Abstractions.Alarms;
using EquipForge.Runtime.Alarms;

namespace EquipForge.Runtime.Tests;

public sealed class InMemoryAlarmServiceTests
{
    [Fact]
    public void RaiseDeduplicatesActiveAlarmByCodeAndSource()
    {
        var service = new InMemoryAlarmService();
        var definition = new AlarmDefinition("VAC-001", "Vacuum timeout", AlarmSeverity.Error);

        var first = service.Raise(definition, "PM1");
        var second = service.Raise(definition, "PM1");

        Assert.Equal(first.Id, second.Id);
        Assert.Single(service.Active);
        Assert.Single(service.History);
    }

    [Fact]
    public void AlarmCanBeAcknowledgedAndCleared()
    {
        var service = new InMemoryAlarmService();
        var alarm = service.Raise(
            new AlarmDefinition("DOOR-001", "Door is open", AlarmSeverity.Warning),
            "LOADPORT-1");

        Assert.True(service.Acknowledge(alarm.Id, "operator-a"));
        Assert.True(service.Clear(alarm.Id));

        var stored = Assert.Single(service.History);
        Assert.True(stored.IsAcknowledged);
        Assert.False(stored.IsActive);
        Assert.Empty(service.Active);
    }
}
