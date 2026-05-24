// Fil-Eco Mod — fork independiente.
// Basado en Eco Gnome (https://github.com/Eco-Gnome/eco-gnome-mod), MIT License.
// Copyright (c) Strange Loop Games (StoreObject base partial classes).

namespace Eco.Mods.TechTree
{
    using Eco.Core.Controller;
    using Eco.Core.Utils;
    using Eco.Gameplay.Civics.GameValues;
    using Eco.Gameplay.Interactions.Interactors;
    using Eco.Gameplay.Objects;
    using Eco.Gameplay.Players;
    using Eco.Gameplay.Skills;
    using Eco.Shared.Items;
    using Eco.Shared.Localization;
    using Eco.Shared.Logging;
    using Eco.Shared.Networking;
    using Eco.Shared.Serialization;
    using Eco.Shared.SharedTypes;
    using System.ComponentModel;
    using System.Linq;
    using System;
    using System.Threading.Tasks;

    [Serialized, Eco, Localized]
    public enum FilEcoGroupBy
    {
        None,
        Margin,
        Skill,
    }

    [Serialized, Eco, Localized]
    public enum FilEcoOfferType
    {
        All,
        Buy,
        Sell,
    }

    [Serialized, Eco, Localized]
    public enum FilEcoYesNo
    {
        Yes,
        No,
    }

    public interface IFilEcoChatCommand
    {
        Task SyncShop(User user, INetObject target, string dataContext, FilEcoOfferType scope, bool syncTags);
        Task CreateShop(User user, INetObject target, string filterSkill, FilEcoGroupBy groupBy, string dataContext, FilEcoOfferType scope, bool syncTags);
        Task SyncArea(User user, int radius, string dataContext);
    }

    public static class FilEcoChatCommandRegistry
    {
        public static IFilEcoChatCommand Obj;
    }

    [Serialized, CreateComponentTabLoc("Fil-Eco", true), HasIcon("StoreComponent"), Priority(1001)]
    public class FilEcoComponent : WorldObjectComponent
    {
        public override WorldObjectComponentClientAvailability Availability => WorldObjectComponentClientAvailability.Always;
        [SyncToView] public override string IconName => "StoreComponent";

        [SyncToView, Autogen, Sort(0), UITypeName("GeneralHeader")]
        public string Title => "Fil-Eco — VILLA TEDA";

        [Eco(AccessType.FullAccess), Sort(1), Description("Name of the context in Fil-Eco. Leave empty for default context.")]
        public string ContextName { get; set; } = "";

        [Eco(AccessType.FullAccess), Sort(2), Description("Scope applied by the sync buttons below: All syncs both buys and sells, Buy only touches buy categories, Sell only touches sell categories.")]
        public FilEcoOfferType Scope { get; set; } = FilEcoOfferType.All;

        [Eco(AccessType.FullAccess), Sort(3), Description("When set to Yes, tag-based offers are included when syncing prices and offers with Fil-Eco. Set to No to leave existing tag offers untouched.")]
        public FilEcoYesNo SyncTags { get; set; } = FilEcoYesNo.Yes;

        [Autogen, RPC, Sort(4), UITypeName("BigButton"), Description("Update prices of offers already present in this store from your Fil-Eco prices. Does not add or remove offers. Honors the Scope and Sync Tags settings above.")]
        public void SyncPrices(Player player) => this.SyncShop(player, default, default);

        [Eco(AccessType.FullAccess), Sort(5), Description("How offers are grouped into categories when new ones are created by Sync Offers.")]
        public FilEcoGroupBy GroupBy { get; set; } = FilEcoGroupBy.None;

        [Eco(AccessType.FullAccess), Sort(6), AllowEmpty, Description("Restrict Sync Offers to items tied to these skills. Leave empty to include every skill.")]
        public GamePickerList FilterSkills { get; set; } = GamePickerListFactory.Create(typeof(Skill));

        [Autogen, RPC, Sort(7), UITypeName("BigButton"), Description("Sync offers with Fil-Eco: adds missing items/tags, updates prices of existing ones, and removes offers that are no longer tracked. Honors the Scope and Sync Tags settings above.")]
        public void SyncOffers(Player player) => this.SyncOffersInternal(player);

        [Eco(AccessType.FullAccess), Sort(8), Description("Radius used by the Sync For Sale button to find for-sale world objects around this store.")]
        public int ForSaleSyncRadius { get; set; } = 10;

        [Autogen, RPC, Sort(9), UITypeName("BigButton"), Description("Update prices of all for-sale world objects around this store (within the configured radius) from your Fil-Eco prices.")]
        public void SyncForSaleArea(Player player) => FilEcoChatCommandRegistry.Obj!.SyncArea(player.User, this.ForSaleSyncRadius, this.ContextName);

        [Interaction(InteractionTrigger.RightClick, "Sync Prices with Fil-Eco", InteractionModifier.Shift, authRequired: AccessType.FullAccess)]
        public void SyncShop(Player player, InteractionTriggerInfo triggerInfo, InteractionTarget target)
        {
            Log.WriteLine(Localizer.DoStr($"[Fil-Eco] SyncShop interaction: SyncTags={this.SyncTags}, Scope={this.Scope}"));
            FilEcoChatCommandRegistry.Obj!.SyncShop(player.User, this.Parent, this.ContextName, this.Scope, this.SyncTags == FilEcoYesNo.Yes);
        }

        private void SyncOffersInternal(Player player)
        {
            Log.WriteLine(Localizer.DoStr($"[Fil-Eco] SyncOffers button: SyncTags={this.SyncTags}, Scope={this.Scope}"));
            FilEcoChatCommandRegistry.Obj!.CreateShop(
                player.User,
                this.Parent,
                string.Join(",", this.FilterSkills.Entries.OfType<Skill>().Select(e => e.Name)),
                this.GroupBy,
                this.ContextName,
                this.Scope,
                this.SyncTags == FilEcoYesNo.Yes
            );
        }
    }

    [RequireComponent(typeof(FilEcoComponent))]
    public partial class StoreObject {}

    [RequireComponent(typeof(FilEcoComponent))]
    public partial class WoodShopCartObject {}
}
