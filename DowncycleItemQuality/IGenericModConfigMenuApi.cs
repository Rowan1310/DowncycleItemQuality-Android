using StardewModdingAPI;

namespace DowncycleItemQuality;

public interface IGenericModConfigMenuApi
{
    void Register(
        IManifest mod,
        Action reset,
        Action save,
        bool titleScreenOnly = false
    );

    void AddNumberOption(
        IManifest mod,
        Func<int> getValue,
        Action<int> setValue,
        Func<string> name,
        Func<string>? tooltip = null,
        int min = int.MinValue,
        int max = int.MaxValue,
        int interval = 1,
        Func<int, string>? formatValue = null,
        string? fieldId = null
    );
}