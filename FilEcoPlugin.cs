using Eco.Core.Plugins;
using Eco.Shared.Utils;
using Eco.Core.Plugins.Interfaces;
using Eco.Core.Utils;
using Eco.Gameplay.Players;
using Eco.Mods.TechTree;
using Eco.Shared.Localization;
using Eco.Shared.Networking;

namespace FilEcoMod;

public class FilEcoMod: IModInit
{
    public static ModRegistration Register() => new()
    {
        ModName = "FilEco",
        ModDescription = "Fil-Eco — calculadora de precios profit-optimized para VILLA TEDA. Mod propio inspirado en Eco Gnome (Zangdar & Joridan, MIT).",
        ModDisplayName = "Fil-Eco (VILLA TEDA)"
    };
}

public class FilEcoConfig: Singleton<FilEcoConfig>
{
    public string FilEcoUrl { get; set; } = "";
    public string FilEcoUrlReverseProxy { get; set; } = "";
}

public class FilEcoChatCommandHandler: IFilEcoChatCommand
{
    public async Task CreateShop(User user, INetObject target, string filterSkill, FilEcoGroupBy groupBy, string dataContext, FilEcoOfferType scope, bool syncTags)
    {
        await FilEcoChatCommand.CreateShop(user, target, filterSkill, (int)groupBy, dataContext, scope, syncTags);
    }

    public async Task SyncShop(User user, INetObject target, string dataContext, FilEcoOfferType scope, bool syncTags)
    {
        await FilEcoChatCommand.SyncShop(user, target, dataContext, scope, syncTags);
    }

    public async Task SyncArea(User user, int radius, string dataContext)
    {
        await FilEcoChatCommand.SyncArea(user, radius, dataContext);
    }
}

public class FilEcoPlugin: Singleton<FilEcoPlugin>, IModKitPlugin, IInitializablePlugin, IConfigurablePlugin
{
    public static ThreadSafeAction OnSettingsChanged = new();
    public IPluginConfig PluginConfig => this.config;
    private readonly PluginConfig<FilEcoConfig> config;
    public FilEcoConfig Config => this.config.Config;
    public ThreadSafeAction<object, string> ParamChanged { get; set; } = new();

    public FilEcoPlugin()
    {
        this.config = new PluginConfig<FilEcoConfig>("FilEco");
        FilEcoChatCommandRegistry.Obj = new FilEcoChatCommandHandler();
        this.SaveConfig();
    }

    public string GetStatus()
    {
        return string.IsNullOrEmpty(this.Config.FilEcoUrl) ? "OK (sin backend)" : "OK";
    }

    public string GetCategory()
    {
        return Localizer.DoStr("Mods");
    }

    public void Initialize(TimedTask timer)
    {
        DataExporter.ExportAll();
    }

    public object GetEditObject() => this.config.Config;
    public void OnEditObjectChanged(object o, string param) { this.SaveConfig(); }
}
