using EquipForge.Abstractions.Alarms;
using EquipForge.Abstractions.Equipment;
using EquipForge.Abstractions.Recipes;
using EquipForge.Runtime.Alarms;
using EquipForge.Runtime.Equipment;
using EquipForge.Runtime.Recipes;

var status = new EquipmentStatusStore("VIRTUAL-ETCH-001");
var alarms = new InMemoryAlarmService();
var recipes = new InMemoryRecipeRepository<ProcessRecipe>(new ProcessRecipeValidator());

status.Changed += (_, args) =>
{
    Console.WriteLine($"[STATUS] Equipment={args.Snapshot.State}; " +
                      $"Modules={string.Join(", ", args.Snapshot.Modules.Select(m => $"{m.Id}:{m.State}"))}");
};

alarms.Changed += (_, args) =>
{
    Console.WriteLine($"[ALARM] {args.Kind}: {args.Alarm.Definition.Code} " +
                      $"from {args.Alarm.Source} - {args.Alarm.Message}");
};

var recipe = await recipes.SaveAsync(
    "DemoProduction",
    new ProcessRecipe(ProcessSeconds: 3, ChamberTemperatureCelsius: 180),
    createdBy: "sample-engineer",
    description: "Virtual single-chamber process recipe");

Console.WriteLine($"Loaded recipe {recipe.Metadata.Name} revision {recipe.Metadata.Revision}.");

status.SetModuleState("LP1", "Load Port 1", ModuleState.Initializing);
status.SetModuleState("ROBOT", "Wafer Robot", ModuleState.Initializing);
status.SetModuleState("PM1", "Process Module 1", ModuleState.Initializing);
status.SetEquipmentState(EquipmentState.Initializing);
await Task.Delay(200);

status.SetModuleState("LP1", "Load Port 1", ModuleState.Ready);
status.SetModuleState("ROBOT", "Wafer Robot", ModuleState.Ready);
status.SetModuleState("PM1", "Process Module 1", ModuleState.Ready);
status.SetEquipmentState(EquipmentState.Idle);
await Task.Delay(200);

status.SetEquipmentState(EquipmentState.Running, "Processing a virtual wafer");
status.SetModuleState("ROBOT", "Wafer Robot", ModuleState.Busy, "Transferring wafer to PM1");
await Task.Delay(200);
status.SetModuleState("ROBOT", "Wafer Robot", ModuleState.Ready);
status.SetModuleState("PM1", "Process Module 1", ModuleState.Busy, "Executing recipe");
await Task.Delay(recipe.Payload.ProcessSeconds * 100);

var alarm = alarms.Raise(
    new AlarmDefinition(
        "PM1-TEMP-001",
        "Chamber temperature deviation",
        AlarmSeverity.Warning,
        Description: "Virtual alarm used to demonstrate the common alarm lifecycle."),
    source: "PM1",
    message: "Temperature briefly exceeded the demonstration tolerance.");

alarms.Acknowledge(alarm.Id, "sample-operator");
alarms.Clear(alarm.Id);
status.SetModuleState("PM1", "Process Module 1", ModuleState.Ready);
status.SetEquipmentState(EquipmentState.Idle, "Virtual wafer completed");

Console.WriteLine();
Console.WriteLine($"Recipe count: {(await recipes.ListAsync()).Count}");
Console.WriteLine($"Alarm history count: {alarms.History.Count}");
Console.WriteLine("Virtual equipment sample completed.");

internal sealed record ProcessRecipe(int ProcessSeconds, double ChamberTemperatureCelsius);

internal sealed class ProcessRecipeValidator : IRecipeValidator<ProcessRecipe>
{
    public RecipeValidationResult Validate(ProcessRecipe recipe)
    {
        var errors = new List<RecipeValidationError>();

        if (recipe.ProcessSeconds is < 1 or > 3600)
        {
            errors.Add(new RecipeValidationError(
                nameof(recipe.ProcessSeconds),
                "Process duration must be between 1 and 3600 seconds."));
        }

        if (recipe.ChamberTemperatureCelsius is < 0 or > 500)
        {
            errors.Add(new RecipeValidationError(
                nameof(recipe.ChamberTemperatureCelsius),
                "Temperature must be between 0 and 500 °C."));
        }

        return new RecipeValidationResult(errors);
    }
}
