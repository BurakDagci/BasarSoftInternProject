#nullable enable 
using BasarSoftIntern.DTOs;
using BasarSoftIntern.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BasarSoftIntern.Interfaces
{
    public interface IPointService
    {
        Task<List<Point>> GetAllAsync();
        Task<Point?> GetByIdAsync(int id);
        Task<Point?> AddAsync(AddPointDto newPointDto);
        Task<List<Point>?> AddRangeAsync(List<AddPointDto> pointsToAddDtos);
        Task<Point?> UpdateAsync(int id, AddPointDto updatedPointDto);
        Task<bool> DeleteAsync(int id);
        Task<(List<Point> Points, int TotalRecords)> GetAllPaginatedAsync(int pageNumber, int pageSize, string? searchTerm, string? selectedType, string? selectedCategory);
        Task<bool> WktExistsAsync(string wkt, int? excludeId = null);
        Task<bool> NameAndTypeExistsAsync(string name, string wkt, int? excludeId = null);
        bool IsWktValid(string wkt);
        Task<string?> ValidateAddPointRulesAsync(AddPointDto pointDto);
        Task<string?> ValidateUpdatePointRulesAsync(int id, AddPointDto pointDto);

    }
}