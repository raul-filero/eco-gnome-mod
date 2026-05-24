using Eco.Core.Plugins;
using Eco.Shared.Utils;
using Eco.Core.Plugins.Interfaces;
using Eco.Core.Utils;
using Eco.Gameplay.Players;
using Eco.Mods.TechTree;
using Eco.Shared.Localization;
using Eco.Shared.Networking;

namespace FileroGnomeMod;

public class FileroGnomeMod: IModInit
{
    public static ModRegistration Register() => new()
    {
        ModName = "FileroGnome",
        ModDescription = "Filero Gnome — calculadora de precios profit-optimized para VILLA TEDA. Mod propio inspirado en Eco Gnome (Zangdar & Joridan, MIT).",
        ModDisplayName = "Filero Gnome (VILLA TEDA)"
    };
}

public class FileroGnomeConfig: Singleton<FileroGnomeConfig>
{
    public string FileroGnomeUrl { get; set; } = "";
    public string FileroGnomeUrlReverseProxy { get; set; } = "";
}

public class FileroGnomeChatCommandHandler: IFileroGnomeChatCommand
{
    public async Task CreateShop(User user, INetObject target, string filterSkill, FileroGroupBy groupBy, string dataContext, FileroOfferType scope, bool syncTags)
    {
        await FileroGnomeChatCommand.CreateShop(user, target, filterSkill, (int)groupBy, dataContext, scope, syncTags);
    }

    public async Task SyncShop(User user, INetObject target, string dataContext, FileroOfferType scope, bool syncTags)
    {
        await FileroGnomeChatCommand.SyncShop(user, target, dataContext, scope, syncTags);
    }

    public async Task SyncArea(User user, int radius, string dataContext)
    {
        await FileroGnomeChatCommand.SyncArea(user, radius, dataContext);
    }
}

public class FileroGnomePlugin: Singleton<FileroGnomePlugin>, IModKitPlugin, IInitializablePlugin, IConfigurablePlugin
{
    public static ThreadSafeAction OnSettingsChanged = new();
    public IPluginConfig PluginConfig => this.config;
    private readonly PluginConfig<FileroGnomeConfig> config;
    public FileroGnomeConfig Config => this.config.Config;
    public ThreadSafeAction<object, string> ParamChanged { get; set; } = new();

    public FileroGnomePlugin()
    {
        this.config = new PluginConfig<FileroGnomeConfig>("FileroGnome");
        FileroGnomeChatCommandRegistry.Obj = new FileroGnomeChatCommandHandler();
        this.SaveConfig();
    }

    public string GetStatus()
    {
        return string.IsNullOrEmpty(this.Config.FileroGnomeUrl) ? "OK (sin backend)" : "OK";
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
