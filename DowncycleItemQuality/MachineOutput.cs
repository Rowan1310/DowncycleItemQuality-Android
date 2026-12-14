using StardewModdingAPI;
using StardewValley;
using StardewValley.GameData.Machines;

using SObject = StardewValley.Object;

namespace DowncycleItemQuality;

public static class MachineOutput
{
    internal static IMonitor? Monitor;

    public static Item? Create(
        SObject machine,
        Item? inputItem,
        bool probe,
        MachineItemOutput outputData,
        Farmer player,
        out int? overrideMinutesUntilReady
    )
    {
        overrideMinutesUntilReady = null;

        int quantity = Math.Clamp(
            ModEntry.Config.ItemQuantity,
            1,
            999
        );

        if (machine?.QualifiedItemId != MachineRules.RecyclerId)
            return null;

        if (inputItem is not SObject)
            return null;

        if (!inputItem.QualifiedItemId.StartsWith(
            "(O)",
            StringComparison.Ordinal
        ))
        {
            return null;
        }

        if (inputItem.Stack < quantity)
            return null;

        int quality = MachineRules.LowerQuality(
            inputItem.Quality
        );

        if (quality < 0)
            return null;

        try
        {
            // Use the item's own clone behavior.
            // This preserves flavor, color and custom data.
            Item output = inputItem.getOne();

            if (output is not SObject)
                return null;

            if (ReferenceEquals(output, inputItem))
                return null;

            if (output.QualifiedItemId != inputItem.QualifiedItemId)
                return null;

            // Output quantity always matches configured input quantity.
            output.Stack = quantity;

            // Lower quality by exactly one tier.
            output.Quality = quality;

            output.MarkContextTagsDirty();

            return output;
        }
        catch (Exception ex)
        {
            Monitor?.LogOnce(
                $"Couldn't downcycle {inputItem.QualifiedItemId}: {ex}",
                LogLevel.Error
            );

            return null;
        }
    }
}