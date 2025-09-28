using SpoofDendrologist.Models;

namespace SpoofDendrologist.Helpers;

internal class DataProcessor
{
    public Entity? Procces(EntityDTO entity)
    {
        if (entity.BBox.Count != 4 || entity.Polygon.Count < 0)
            return null;
        Entity result = new()
        {
            Bbox = new(entity.BBox[0], entity.BBox[1], entity.BBox[2], entity.BBox[3]),
            ObjectName = entity.ObjectName,
        };
        for (int i = 0; i < entity.Polygon.Count; i++)
        {
            if (entity.Polygon[i].Count > 2)
                continue;
            result.Polygons.Add(new()
            {
                X = entity.Polygon[i][0],
                Y = entity.Polygon[i][1]
            });
        }
        return result;
    }
}
