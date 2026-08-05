using EquipForge.Abstractions.Equipment;
using EquipForge.Runtime.Equipment;

namespace EquipForge.Runtime.Tests;

public sealed class EquipmentStatusStoreTests
{
    [Fact]
    public void StatusChangesAreExposedAsImmutableSnapshots()
    {
        var store = new EquipmentStatusStore("DEMO-001");
        EquipmentStatusSnapshot? observed = null;
        store.Changed += (_, args) => observed = args.Snapshot;

        store.SetModuleState("LP1", "Load Port 1", ModuleState.Ready);
        store.SetEquipmentState(EquipmentState.Idle);

        Assert.NotNull(observed);
        Assert.Equal(EquipmentState.Idle, observed.State);
        Assert.Equal(ModuleState.Ready, Assert.Single(observed.Modules).State);
        Assert.Equal("DEMO-001", store.Current.EquipmentId);
    }
}
