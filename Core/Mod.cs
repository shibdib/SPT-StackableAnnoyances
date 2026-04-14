using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Services;

namespace _StackableAnnoyances;

public record ModMetadata : AbstractModMetadata
{
    public override string ModGuid { get; init; } = "com.shibdib.stackableannoyances";
    public override string Name { get; init; } = "stackableannoyances";
    public override string Author { get; init; } = "Shibdib";
    public override List<string>? Contributors { get; init; }
    public override SemanticVersioning.Version Version { get; init; } = new("1.0.0");
    public override SemanticVersioning.Range SptVersion { get; init; } = new("~4.0.0");
    public override List<string>? Incompatibilities { get; init; }
    public override Dictionary<string, SemanticVersioning.Range>? ModDependencies { get; init; }
    public override string? Url { get; init; }
    public override bool? IsBundleMod { get; init; } = false;
    public override string License { get; init; } = "MIT";
}

[Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 1)]
public class EditDatabaseValues(
    ISptLogger<EditDatabaseValues> logger,
    DatabaseService databaseService)
    : IOnLoad
{
    public Task OnLoad()
    {
        EditItems();

        logger.Success("Finished Editing Database!");
        
        return Task.CompletedTask;
    }
    
    private void EditItems()
    {
        var items = databaseService.GetItems();

        // Bitcoin
        items["59faff1d86f7746c51718c9c"].Properties.StackMaxSize = 1000;
        // Lega
        items["6656560053eaaa7a23349c86"].Properties.StackMaxSize = 1000;
        // GP
        items["5d235b4d86f7742e017bc88a"].Properties.StackMaxSize = 1000;
        
    }
}

[Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 1)]
public class EditConfigs(
    ConfigServer configServer,
    ISptLogger<EditConfigs> logger
) : IOnLoad // Implement the IOnLoad interface so that this mod can do something
{
    private readonly InsuranceConfig _insuranceConfig = configServer.GetConfig<InsuranceConfig>();

    /// <summary>
    /// This is called when this class is loaded, the order in which its loaded is set according to the type priority
    /// on the [Injectable] attribute on this class. Each class can then be used as an entry point to do
    /// things at varying times according to type priority
    /// </summary>
    public Task OnLoad()
    {
        _insuranceConfig.ReturnChancePercent["54cb50c76803fa8b248b4571"] = 45;
        _insuranceConfig.ReturnChancePercent["54cb57776803fa99248b456e"] = 65;

        logger.Success("Finished Editing Configs");

        // Return a completed task
        return Task.CompletedTask;
    }
}