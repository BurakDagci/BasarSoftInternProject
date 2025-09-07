using BasarSoftIntern.Core.Interfaces;
using BasarSoftIntern.Entity;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace BasarSoftIntern.Core.Interfaces
{
    public interface IPointRepository : IGenericRepository<Point>
    {
        Task<IEnumerable<Point>> GetByWktAsync(string wkt);
        Task<IEnumerable<Point>> FindByWktAsync(string wkt);
        Task<IEnumerable<Point>> GetNearbyLineStringsAsync(string pointWkt, double distance);
        Task<IEnumerable<Point>> GetIntersectingPolygonsAsync(string pointWkt);
        Task<IEnumerable<Point>> GetNearbyPointsAsync(string lineStringWkt, double distance);
        Task<IEnumerable<Point>> GetIntersectingLineStringsAsync(string pointWkt);
        Task<bool> IsPointWithinPolygonOfCategoryAsync(string pointWkt, string category);
        Task<bool> DoesPolygonOverlapWithSameCategoryAsync(string polygonWkt, string category, int? excludeId = null);
        Task<bool> DoesPolygonContainPointsOfCategoryAsync(string polygonWkt, string category);

    }
}