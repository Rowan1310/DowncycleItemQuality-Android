namespace DowncycleItemQuality;

public sealed class ModConfig
{
    public int ItemQuantity { get; set; } = 1;

    public void Normalize()
    {
        ItemQuantity = Math.Clamp(ItemQuantity, 1, 999);
    }
}