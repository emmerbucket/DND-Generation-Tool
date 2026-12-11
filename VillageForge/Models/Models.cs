
namespace VillageForge.Models;

public class Village
{
    public string Name { get; set; } = "New Village";

    public int Width { get; set; } = 40;

    public int Height { get; set; } = 40;

    public List<Building> Buildings { get; set; } = new();

    public List<Road> Roads { get; set; } = new();

    public List<Terrain> Terrain { get; set; } = new();
}
