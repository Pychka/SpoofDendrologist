namespace SpoofDendrologist.Helpers;

internal class EntityDTO
{
    public string ObjectName { get; set; } = null!;
    public List<double> BBox { get; set; } = null!;
    public List<List<double>> Polygon { get; set; } = [];
}
