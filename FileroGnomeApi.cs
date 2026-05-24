using Newtonsoft.Json;
using Eco.Gameplay.Items;
using Eco.Mods.TechTree;

namespace FileroGnomeMod;

public static class FileroGnomeApi
{
    private static void EnsureBackendConfigured()
    {
        if (string.IsNullOrEmpty(FileroGnomePlugin.Obj.Config.FileroGnomeUrl))
        {
            throw new FileroApiException(
                "Filero Gnome backend no configurado. " +
                "Edita Configs/FileroGnome.eco y rellena FileroGnomeUrl con la URL de tu instancia. " +
                "Mientras tanto, los comandos de sync están desactivados (DataExporter sigue funcionando)."
            );
        }
    }

    public static async Task RegisterServerAsync(string joinCode, string ecoServerId)
    {
        EnsureBackendConfigured();
        using var httpClient = new HttpClient();
        var requestUrl = $"{FileroGnomePlugin.Obj.Config.FileroGnomeUrl}/api/eco/register-server?joinCode={Uri.EscapeDataString(joinCode)}&ecoServerId={Uri.EscapeDataString(ecoServerId)}";
        var response = await httpClient.GetAsync(requestUrl);

        switch (response.StatusCode)
        {
            case System.Net.HttpStatusCode.BadRequest:
                throw new FileroApiException(await response.Content.ReadAsStringAsync());
            case System.Net.HttpStatusCode.OK:
                return;
            default:
                throw new Exception(await response.Content.ReadAsStringAsync());
        }
    }

    public static async Task RegisterUserAsync(string ecoServerId, string userSecretId, string ecoUserId, string serverPseudo)
    {
        EnsureBackendConfigured();
        using var httpClient = new HttpClient();
        var requestUrl = $"{FileroGnomePlugin.Obj.Config.FileroGnomeUrl}/api/eco/register-user" +
                         $"?ecoServerId={Uri.EscapeDataString(ecoServerId)}" +
                         $"&userSecretId={Uri.EscapeDataString(userSecretId)}" +
                         $"&ecoUserId={Uri.EscapeDataString(ecoUserId)}" +
                         $"&serverPseudo={Uri.EscapeDataString(serverPseudo)}";
        var response = await httpClient.GetAsync(requestUrl);

        switch (response.StatusCode)
        {
            case System.Net.HttpStatusCode.BadRequest:
                throw new FileroApiException(await response.Content.ReadAsStringAsync());
            case System.Net.HttpStatusCode.OK:
                return;
            default:
                throw new Exception(await response.Content.ReadAsStringAsync());
        }
    }

    public static async Task<List<FileroGnomeItem>> GetUserPricesAsync(string ecoServerId, string ecoUserId, string dataContext)
    {
        EnsureBackendConfigured();
        using var httpClient = new HttpClient();
        var requestUrl = $"{FileroGnomePlugin.Obj.Config.FileroGnomeUrl}/api/eco/user-prices" +
                         $"?ecoServerId={Uri.EscapeDataString(ecoServerId)}" +
                         $"&ecoUserId={Uri.EscapeDataString(ecoUserId)}" +
                         $"&context={Uri.EscapeDataString(dataContext)}";
        var response = await httpClient.GetAsync(requestUrl);

        switch (response.StatusCode)
        {
            case System.Net.HttpStatusCode.BadRequest:
                throw new FileroApiException(await response.Content.ReadAsStringAsync());
            case System.Net.HttpStatusCode.OK:
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var prices = JsonConvert.DeserializeObject<List<FileroGnomeItem>>(jsonResponse);
                return prices ?? [];
            default:
                throw new Exception(await response.Content.ReadAsStringAsync());
        }
    }

    public static async Task<List<FileroGnomeCategory>> GetItemsToBuyAndSellAsync(string ecoServerId, string ecoUserId, string filterSkill, FileroGroupBy groupBy, string dataContext)
    {
        EnsureBackendConfigured();
        using var httpClient = new HttpClient();
        var requestUrl = $"{FileroGnomePlugin.Obj.Config.FileroGnomeUrl}/api/eco/categories-items-v2" +
                         $"?ecoServerId={Uri.EscapeDataString(ecoServerId)}" +
                         $"&ecoUserId={Uri.EscapeDataString(ecoUserId)}" +
                         $"&filterSkill={Uri.EscapeDataString(filterSkill)}" +
                         $"&groupBy={Uri.EscapeDataString(groupBy.ToString())}" +
                         $"&context={Uri.EscapeDataString(dataContext)}";
        var response = await httpClient.GetAsync(requestUrl);

        switch (response.StatusCode)
        {
            case System.Net.HttpStatusCode.BadRequest:
                throw new FileroApiException(await response.Content.ReadAsStringAsync());
            case System.Net.HttpStatusCode.OK:
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var prices = JsonConvert.DeserializeObject<List<FileroGnomeCategory>>(jsonResponse);
                return prices ?? [];
            default:
                throw new Exception(await response.Content.ReadAsStringAsync());
        }
    }
}

public class FileroGnomeCategory(string name, FileroOfferType offerType, List<FileroGnomeItem> items)
{
    [JsonProperty(nameof(Name))]
    public string Name { get; set; } = name;

    [JsonProperty(nameof(OfferType))]
    public FileroOfferType OfferType { get; set; } = offerType;

    [JsonProperty(nameof(Items))]
    public List<FileroGnomeItem> Items { get; set; } = items;
}

public class FileroGnomeItem(string name, decimal price, int minDurability = -1, int maxDurability = -1, int minIntegrity = -1, int maxIntegrity = -1)
{
    [JsonProperty(nameof(Name))]
    public string Name { get; set; } = name;

    [JsonProperty(nameof(Price))]
    public decimal Price { get; set; } = price;

    [JsonProperty(nameof(MinDurability))]
    public int MinDurability { get; set; } = minDurability;

    [JsonProperty(nameof(MaxDurability))]
    public int MaxDurability { get; set; } = maxDurability;

    [JsonProperty(nameof(MinIntegrity))]
    public int MinIntegrity { get; set; } = minIntegrity;

    [JsonProperty(nameof(MaxIntegrity))]
    public int MaxIntegrity { get; set; } = maxIntegrity;

    [JsonIgnore] public bool IsTag => Item.GetType(this.Name) is null && TagManager.Tag(this.Name) is not null;
}

public class FileroApiException(string message) : Exception(message);
