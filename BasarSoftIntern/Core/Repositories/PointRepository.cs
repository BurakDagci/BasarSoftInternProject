#nullable enable
using BasarSoftIntern.Core.Interfaces;
using BasarSoftIntern.Data;
using BasarSoftIntern.Entity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System;

namespace BasarSoftIntern.Core.Repositories
{
    public class PointRepository : GenericRepository<Point>, IPointRepository
    {
        public PointRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Point>> FindByWktAsync(string wkt)
        {
            var sql = $"SELECT * FROM points WHERE ST_Equals(wkt, ST_GeomFromText('{wkt}', 4326))";
            return await _dbSet.FromSqlRaw(sql).ToListAsync();
        }

        public async Task<IEnumerable<Point>> GetByWktAsync(string wkt)
        {
            return await _dbSet.Where(p => p.WKT == wkt).ToListAsync();
        }

        public async Task<IEnumerable<Point>> GetIntersectingPolygonsAsync(string pointWkt)
        {
            return await _dbSet.FromSqlInterpolated($@"
                SELECT * FROM points
                WHERE ""Type"" = 'POLYGON'
                AND ST_Intersects(wkt, ST_GeomFromText({pointWkt}, 4326))
            ").ToListAsync();
        }

        public async Task<IEnumerable<Point>> GetNearbyLineStringsAsync(string pointWkt, double distance)
        {
            return await _dbSet.FromSqlInterpolated($@"
                SELECT * FROM points
                WHERE ""Type"" = 'LINESTRING'
                AND ST_DWithin(
                    ST_Transform(wkt, 3857),
                    ST_Transform(ST_GeomFromText({pointWkt}, 4326), 3857),
                    {distance}
                )
            ").ToListAsync();
        }


        public async Task<IEnumerable<Point>> GetNearbyPointsAsync(string lineStringWkt, double distance)
        {
            return await _dbSet.FromSqlInterpolated($@"
                SELECT * FROM points
                WHERE ""Type"" = 'POINT'
                AND ST_DWithin(
                    ST_Transform(wkt, 3857),
                    ST_Transform(ST_GeomFromText({lineStringWkt}, 4326), 3857),
                    {distance}
                )
            ").ToListAsync();
        }

        public async Task<IEnumerable<Point>> GetIntersectingLineStringsAsync(string pointWkt)
        {
            return await _dbSet.FromSqlInterpolated($@"
                SELECT * FROM points
                WHERE ""Type"" = 'LINESTRING'
                AND ST_Intersects(wkt, ST_GeomFromText({pointWkt}, 4326))
            ").ToListAsync();
        }
        public async Task<bool> IsPointWithinPolygonOfCategoryAsync(string pointWkt, string category)
        {

            var count = await _dbSet
                .FromSqlInterpolated($@"
                    SELECT * FROM points
                    WHERE ""Type"" = 'POLYGON' AND ""Category"" = {category}
                    AND ST_Within(ST_GeomFromText({pointWkt}, 4326), wkt)
                ")
                .CountAsync();

            return count > 0;
        }

        public async Task<bool> DoesPolygonOverlapWithSameCategoryAsync(string polygonWkt, string category, int? excludeId = null)
        {
            var baseQuery = _dbSet.FromSqlInterpolated($@"
                SELECT * FROM points
                WHERE ""Type"" = 'POLYGON' 
                AND ""Category"" = {category}
                AND ST_Intersects(wkt, ST_GeomFromText({polygonWkt}, 4326))
            ");

            if (excludeId.HasValue)
            {
                var query = baseQuery.Where(p => p.Id != excludeId.Value);
                return await query.AnyAsync();
            }

            return await baseQuery.AnyAsync();
        }
        public async Task<bool> DoesPolygonContainPointsOfCategoryAsync(string polygonWkt, string category)
        {
            var count = await _dbSet
                .FromSqlInterpolated($@"
                    SELECT * FROM points
                    WHERE ""Type"" = 'POINT' AND ""Category"" = {category}
                    AND ST_Contains(ST_GeomFromText({polygonWkt}, 4326), wkt)
                ")
                .CountAsync();

            return count > 0;
        }
    }
}
    
