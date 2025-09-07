#nullable enable

using BasarSoftIntern.DTOs;
using BasarSoftIntern.Entity;
using BasarSoftIntern.Interfaces;
using Microsoft.Extensions.Logging;
using NetTopologySuite.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BasarSoftIntern.Services
{
    public class PointService : IPointService
    {
        private static readonly List<Point> _liste = new List<Point>
        {
            new Point { Id = 1, Name = "Başlangıç Noktası", WKT = "POINT(27 41)" },
            new Point { Id = 2, Name = "Ankara-İstanbul Yolu", WKT = "LINESTRING(32 39, 29 41)"},
            new Point { Id = 3, Name = "Van Gölü Alanı", WKT = "POLYGON((42 38, 43 38, 43 37, 42 37, 42 38))"}
        };
        private readonly ILogger<PointService> _logger;

        public PointService(ILogger<PointService> logger)
        {
            _logger = logger;
        }

        public Task<(List<Point> Points, int TotalRecords)> GetAllPaginatedAsync(int pageNumber, int pageSize, string? searchTerm, string? selectedType)
        {
            var query = _liste.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(p => p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
            }
            if (!string.IsNullOrWhiteSpace(selectedType) && selectedType.ToLower() != "all")
            {
                query = query.Where(p => GetWktType(p.WKT).Equals(selectedType, StringComparison.OrdinalIgnoreCase));
            }

            var totalRecords = query.Count();
            var paginatedPoints = query
                .OrderBy(p => p.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult((paginatedPoints, totalRecords));
        }
        public Task<string?> ValidateAddPointRulesAsync(AddPointDto pointDto)
        {
            return Task.FromResult<string?>(null);
        }
        public Task<string?> ValidateUpdatePointRulesAsync(int id, AddPointDto pointDto)
        {
            return Task.FromResult<string?>(null);
        }
        public Task<(List<Point> Points, int TotalRecords)> GetAllPaginatedAsync(int pageNumber, int pageSize, string? searchTerm, string? selectedType, string? selectedCategory)
        {
            throw new System.NotImplementedException();
        }
        public Task<Point?> AddAsync(AddPointDto newPointDto)
        {
            try
            {
                var newPoint = new Point
                {
                    Id = _liste.Any() ? _liste.Max(p => p.Id) + 1 : 1,
                    Name = newPointDto.Name,
                    WKT = newPointDto.WKT
                };
                _liste.Add(newPoint);
                return Task.FromResult<Point?>(newPoint);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Statik AddAsync metodu sırasında bir hata oluştu.");
                return Task.FromResult<Point?>(null);
            }
        }

        public Task<bool> DeleteAsync(int id)
        {
            try
            {
                var point = _liste.FirstOrDefault(p => p.Id == id);
                if (point == null)
                {
                    _logger.LogWarning($"Statik listede silinecek nokta bulunamadı. Id: {id}");
                    return Task.FromResult(false);
                }
                _liste.Remove(point);
                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Statik nokta silinirken bir hata oluştu. Id: {id}");
                return Task.FromResult(false);
            }
        }

        public Task<List<Point>?> AddRangeAsync(List<AddPointDto> pointsToAddDtos)
        {
            try
            {
                var addedPoints = new List<Point>();
                var currentMaxId = _liste.Any() ? _liste.Max(p => p.Id) : 0;

                foreach (var dto in pointsToAddDtos)
                {
                    currentMaxId++;
                    var newPoint = new Point { Id = currentMaxId, Name = dto.Name, WKT = dto.WKT };
                    _liste.Add(newPoint);
                    addedPoints.Add(newPoint);
                }
                return Task.FromResult<List<Point>?>(addedPoints);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Statik AddRangeAsync metodu sırasında bir hata oluştu.");
                return Task.FromResult<List<Point>?>(null);
            }
        }

        public Task<List<Point>> GetAllAsync()
        {
            return Task.FromResult(_liste.ToList());
        }

        public Task<Point?> GetByIdAsync(int id)
        {
            return Task.FromResult(_liste.FirstOrDefault(p => p.Id == id));
        }

        public Task<Point?> UpdateAsync(int id, AddPointDto updatedPointDto)
        {
            try
            {
                var pointInDb = _liste.FirstOrDefault(p => p.Id == id);
                if (pointInDb == null)
                {
                    _logger.LogWarning($"Statik listede güncellenecek nokta bulunamadı. Id: {id}");
                    return Task.FromResult<Point?>(null);
                }

                pointInDb.Name = updatedPointDto.Name;
                pointInDb.WKT = updatedPointDto.WKT;
                return Task.FromResult<Point?>(pointInDb);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Statik nokta güncellenirken bir hata oluştu. Id: {id}");
                return Task.FromResult<Point?>(null);
            }
        }


        public Task<bool> WktExistsAsync(string wkt, int? excludeId = null)
        {
            return Task.FromResult(_liste.Any(p => p.Id != excludeId && p.WKT.Equals(wkt, StringComparison.OrdinalIgnoreCase)));
        }

        public Task<bool> NameAndTypeExistsAsync(string name, string wkt, int? excludeId = null)
        {
            var newWktType = GetWktType(wkt);
            return Task.FromResult(_liste.Any(p =>
                p.Id != excludeId &&
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                GetWktType(p.WKT).Equals(newWktType, StringComparison.OrdinalIgnoreCase)));
        }

        public bool IsWktValid(string wkt)
        {
            try
            {
                var reader = new WKTReader();
                var geometry = reader.Read(wkt);
                return geometry.IsValid;
            }
            catch { return false; }
        }

        private string GetWktType(string wkt)
        {
            if (string.IsNullOrWhiteSpace(wkt)) return string.Empty;
            return wkt.Split('(')[0].Trim();
        }
    }
}