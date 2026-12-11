
namespace VillageForge.Models;

public enum TerrainType
{
    Grass,
    Dirt,
    Water,
    Forest,
    Sand
}

public class Terrain
{
    public int X { get; set; }

    public int Y { get; set; }

    public TerrainType Type { get; set; }
}
