#nullable enable

using BasarSoftIntern.DTOs;
using BasarSoftIntern.Entity;
using BasarSoftIntern.Interfaces;
using BasarSoftIntern.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NetTopologySuite.IO;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BasarSoftIntern.Services
{
    public class PointAdoNetService : IPointService
    {
        private readonly IPointRepository _pointRepository;
        private readonly ILogger<PointAdoNetService> _logger;
        private readonly string _connectionString;

        public PointAdoNetService(IPointRepository pointRepository, ILogger<PointAdoNetService> logger, IConfiguration configuration)
        {
            _pointRepository = pointRepository;
            _logger = logger;
            _connectionString = configuration.GetConnectionString("PostgreSQL")
                ?? throw new InvalidOperationException("PostgreSQL connection string was not found.");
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

            throw new NotImplementedException();
        }
        public Task<Point?> AddAsync(AddPointDto newPointDto)
        {
            try
            {
                var newPoint = new Point { Name = newPointDto.Name, WKT = newPointDto.WKT };
                var result = _pointRepository.Add(newPoint);
                return Task.FromResult<Point?>(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AdoNetService.AddAsync metodu sırasında bir hata oluştu.");
                return Task.FromResult<Point?>(null);
            }
        }

        public async Task<(List<Point> Points, int TotalRecords)> GetAllPaginatedAsync(int pageNumber, int pageSize, string? searchTerm, string? selectedType)
        {
            var points = new List<Point>();
            int totalRecords = 0;
            var whereClauses = new List<string>();
            var parameters = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                whereClauses.Add("\"Name\" ILIKE @SearchTerm");
                parameters["@SearchTerm"] = $"%{searchTerm}%";
            }
            if (!string.IsNullOrWhiteSpace(selectedType) && selectedType.ToLower() != "all")
            {
                whereClauses.Add("\"Type\" = @Type");
                parameters["@Type"] = selectedType;
            }

            string whereSql = whereClauses.Any() ? $"WHERE {string.Join(" AND ", whereClauses)}" : "";

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string countSql = $"SELECT COUNT(*) FROM public.\"Points\" {whereSql}";
                using (var countCommand = new NpgsqlCommand(countSql, connection))
                {
                    foreach (var p in parameters) countCommand.Parameters.AddWithValue(p.Key, p.Value);
                    totalRecords = Convert.ToInt32(await countCommand.ExecuteScalarAsync());
                }

                if (totalRecords == 0)
                {
                    return (points, 0);
                }

                string dataSql = $"SELECT * FROM public.\"Points\" {whereSql} ORDER BY \"Id\" OFFSET @Offset LIMIT @Limit";
                using (var dataCommand = new NpgsqlCommand(dataSql, connection))
                {
                    foreach (var p in parameters) dataCommand.Parameters.AddWithValue(p.Key, p.Value);
                    dataCommand.Parameters.AddWithValue("@Offset", (pageNumber - 1) * pageSize);
                    dataCommand.Parameters.AddWithValue("@Limit", pageSize);

                    using (var reader = await dataCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            points.Add(new Point
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                Name = reader.GetString(reader.GetOrdinal("Name")),
                                WKT = reader.GetString(reader.GetOrdinal("WKT")),
                                Type = reader.GetString(reader.GetOrdinal("Type")),
                                ImagePath = reader.IsDBNull(reader.GetOrdinal("ImagePath")) ? null : reader.GetString(reader.GetOrdinal("ImagePath"))
                            });
                        }
                    }
                }
            }
            return (points, totalRecords);
        }

        public Task<List<Point>?> AddRangeAsync(List<AddPointDto> pointsToAddDtos)
        {
            try
            {
                var addedPoints = new List<Point>();
                foreach (var dto in pointsToAddDtos)
                {
                    var newPoint = new Point { Name = dto.Name, WKT = dto.WKT };
                    var addedPoint = _pointRepository.Add(newPoint);
                    if (addedPoint != null) addedPoints.Add(addedPoint);
                }
                return Task.FromResult<List<Point>?>(addedPoints);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AdoNetService.AddRangeAsync metodu sırasında bir hata oluştu.");
                return Task.FromResult<List<Point>?>(null);
            }
        }

        public Task<bool> DeleteAsync(int id)
        {
            try
            {
                var result = _pointRepository.Delete(id);
                if (!result) _logger.LogWarning($"AdoNetService: Silinecek nokta bulunamadı. Id: {id}");
                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"AdoNetService: Nokta silinirken bir hata oluştu. Id: {id}");
                return Task.FromResult(false);
            }
        }

        public Task<List<Point>> GetAllAsync()
        {
            try
            {
                return Task.FromResult(_pointRepository.GetAll());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AdoNetService.GetAllAsync metodu sırasında bir hata oluştu.");
                return Task.FromResult(new List<Point>());
            }
        }

        public Task<Point?> GetByIdAsync(int id)
        {
            try
            {
                return Task.FromResult<Point?>(_pointRepository.GetById(id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"AdoNetService.GetByIdAsync metodu sırasında bir hata oluştu. Id: {id}");
                return Task.FromResult<Point?>(null);
            }
        }

        public Task<Point?> UpdateAsync(int id, AddPointDto updatedPointDto)
        {
            try
            {
                var pointToUpdate = new Point { Id = id, Name = updatedPointDto.Name, WKT = updatedPointDto.WKT };
                var result = _pointRepository.Update(pointToUpdate);
                if (result == null) _logger.LogWarning($"AdoNetService: Güncellenecek nokta bulunamadı. Id: {id}");

                return Task.FromResult<Point?>(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"AdoNetService: Nokta güncellenirken bir hata oluştu. Id: {id}");
                return Task.FromResult<Point?>(null);
            }
        }

        public Task<bool> WktExistsAsync(string wkt, int? excludeId = null)
        {
            try
            {
                var point = _pointRepository.GetByWkt(wkt);
                return Task.FromResult(point != null && point.Id != excludeId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AdoNetService.WktExistsAsync metodu sırasında bir hata oluştu.");
                return Task.FromResult(true);
            }
        }

        public Task<bool> NameAndTypeExistsAsync(string name, string wkt, int? excludeId = null)
        {
            try
            {
                var newWktType = GetWktType(wkt);
                var existingPoint = _pointRepository.GetByName(name);

                if (existingPoint == null || existingPoint.Id == excludeId)
                {
                    return Task.FromResult(false);
                }

                var existingWktType = GetWktType(existingPoint.WKT);
                return Task.FromResult(existingWktType.Equals(newWktType, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AdoNetService.NameAndTypeExistsAsync metodu sırasında bir hata oluştu.");
                return Task.FromResult(true);
            }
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