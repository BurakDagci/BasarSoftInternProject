using BasarSoftIntern.Entity;
using System.Collections.Generic;

namespace BasarSoftIntern.Repositories
{
    public interface IPointRepository
    {
        List<Point> GetAll();
        Point GetById(int id);
        Point Add(Point newPoint);
        Point Update(Point updatedPoint);
        bool Delete(int id);
        Point GetByWkt(string wkt);
        Point GetByName(string name);
    }
}