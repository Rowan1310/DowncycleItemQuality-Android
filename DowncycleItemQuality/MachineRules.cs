using StardewValley.GameData.Machines;

namespace DowncycleItemQuality;

internal static class MachineRules
{
    internal const string RecyclerId = "(BC)20";

    internal const string RulePrefix =
        "cardiacman.DowncycleItemQuality/";

    internal const string OutputMethod =
        "DowncycleItemQuality.MachineOutput, DowncycleItemQuality: Create";

    internal const int Minutes = 10;

    internal static int LowerQuality(int quality)
    {
        return quality switch
        {
            4 => 2, // Iridium -> Gold
            2 => 1, // Gold -> Silver
            1 => 0, // Silver -> Normal
            _ => -1
        };
    }

    internal static bool Apply(
        IDictionary<string, MachineData> data,
        int itemQuantity
    )
    {
        if (!data.TryGetValue(RecyclerId, out var recycler)
            || recycler is null)
        {
            return false;
        }

        int quantity = Math.Clamp(itemQuantity, 1, 999);

        recycler.OutputRules ??= new();

        // Remove only our own rules to prevent duplicates.
        recycler.OutputRules.RemoveAll(
            rule => rule.Id?.StartsWith(
                RulePrefix,
                StringComparison.Ordinal
            ) == true
        );

        var rules = new List<MachineOutputRule>();

        foreach (string quality in new[]
        {
            "iridium",
            "gold",
            "silver"
        })
        {
            rules.Add(new MachineOutputRule
            {
                Id = RulePrefix + quality,

                Triggers = new()
                {
                    new MachineOutputTriggerRule
                    {
                        Id = "Input",

                        Trigger =
                            MachineOutputTrigger.ItemPlacedInMachine,

                        RequiredCount = quantity,

                        RequiredTags = new()
                        {
                            "quality_" + quality
                        },

                        Condition = "ITEM_TYPE Input (O)"
                    }
                },

                OutputItem = new()
                {
                    new MachineItemOutput
                    {
                        Id = "Output",
                        OutputMethod = OutputMethod
                    }
                },

                MinutesUntilReady = Minutes,

                RecalculateOnCollect = false
            });
        }

        // Keep vanilla Recycling Machine rules.
        // Our rules are inserted before the vanilla rules.
        recycler.OutputRules.InsertRange(0, rules);

        return true;
    }
}