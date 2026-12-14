
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley.GameData.Machines;

namespace DowncycleItemQuality;

public sealed class ModEntry : Mod
{
    internal static ModConfig Config { get; private set; } = new();

    public override void Entry(IModHelper helper)
    {
        Config = helper.ReadConfig<ModConfig>();
        Config.Normalize();

        MachineOutput.Monitor = Monitor;

        helper.Events.Content.AssetRequested += OnAssetRequested;

        // Wait until all mods have finished initializing.
        helper.Events.GameLoop.GameLaunched += OnGameLaunched;

        Monitor.Log(
            $"Downcycle Item Quality initialized. Item quantity: {Config.ItemQuantity}.",
            LogLevel.Info
        );
    }

    private void OnGameLaunched(
        object? sender,
        GameLaunchedEventArgs e
    )
    {
        // GMCM API is safe to access after all mods are initialized.
        RegisterConfigMenu(Helper);

        // This event only needs to run once.
        Helper.Events.GameLoop.GameLaunched -= OnGameLaunched;
    }

    private void OnAssetRequested(
        object? sender,
        AssetRequestedEventArgs e
    )
    {
        if (!e.NameWithoutLocale.IsEquivalentTo("Data/Machines"))
            return;

        e.Edit(asset =>
        {
            var data = asset
                .AsDictionary<string, MachineData>()
                .Data;

            if (!MachineRules.Apply(data, Config.ItemQuantity))
            {
                Monitor.Log(
                    "The Recycling Machine is missing from Data/Machines. Downcycling couldn't be enabled.",
                    LogLevel.Warn
                );
            }
        }, AssetEditPriority.Late);
    }

    private void RegisterConfigMenu(IModHelper helper)
    {
        IGenericModConfigMenuApi? api =
            helper.ModRegistry.GetApi<IGenericModConfigMenuApi>(
                "spacechase0.GenericModConfigMenu"
            );

        if (api is null)
        {
            Monitor.Log(
                $"GMCM not found. Using configured item quantity: {Config.ItemQuantity}.",
                LogLevel.Info
            );

            return;
        }

        api.Register(
            mod: ModManifest,
            reset: ResetConfig,
            save: SaveConfig
        );

        api.AddNumberOption(
            mod: ModManifest,
            getValue: () => Config.ItemQuantity,
            setValue: value =>
            {
                Config.ItemQuantity = Math.Clamp(value, 1, 999);
            },
            name: () => "Item Quantity",
            tooltip: () =>
                "Number of items required and produced by each recycling process.",
            min: 1,
            max: 999,
            interval: 1,
            formatValue: value => value.ToString(),
            fieldId: "ItemQuantity"
        );

        Monitor.Log(
            "Generic Mod Config Menu integration registered.",
            LogLevel.Info
        );
    }

    private void ResetConfig()
    {
        Config = new ModConfig();
        Config.Normalize();
    }

    private void SaveConfig()
    {
        Config.Normalize();

        Helper.WriteConfig(Config);

        Helper.GameContent.InvalidateCache("Data/Machines");

        Monitor.Log(
            $"Configuration saved. Item quantity: {Config.ItemQuantity}.",
            LogLevel.Info
        );
    }
}
