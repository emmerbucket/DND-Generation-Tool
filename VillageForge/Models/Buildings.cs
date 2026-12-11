
namespace VillageForge.Models;

public enum BuildingType
{
    House,
    Inn,
    Blacksmith,
    Market,
    Church,
    TownHall,
    Farm,
    Stable
}

public class Building
{
    public string Name { get; set; } = "";

    public BuildingType Type { get; set; }

    public int X { get; set; }

    public int Y { get; set; }

    public int Width { get; set; } = 1;

    public int Height { get; set; } = 1;
}
