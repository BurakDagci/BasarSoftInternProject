#nullable enable

using BasarSoftIntern.Core.Interfaces;
using BasarSoftIntern.DTOs;
using BasarSoftIntern.Entity;
using BasarSoftIntern.Interfaces;
using Microsoft.Extensions.Logging;
using NetTopologySuite.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using BasarSoftIntern.Resources;

namespace BasarSoftIntern.Services
{
    public class PointEfService : IPointService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PointEfService> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IStringLocalizer<Messages> _localizer;

        public PointEfService(IUnitOfWork unitOfWork, ILogger<PointEfService> logger, IWebHostEnvironment webHostEnvironment, IStringLocalizer<Messages> localizer)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
            _localizer = localizer;
        }

        public async Task<string?> ValidateAddPointRulesAsync(AddPointDto pointDto)
        {
            if (pointDto.Category.EndsWith("(Kuralsız)"))
            {
                return null;
            }
            if (pointDto.Category == "Bina")
            {
                var intersectingPolygons = await _unitOfWork.Points.GetIntersectingPolygonsAsync(pointDto.WKT);
                if (intersectingPolygons.Any(p => p.Category == "Park Alanı"))
                {
                    return _localizer["Rule_BuildingInPark"];
                }
            }
            if (pointDto.Category == "Elektrik Direği")
            {
                var nearbyLines = await _unitOfWork.Points.GetNearbyLineStringsAsync(pointDto.WKT, 100);
                if (nearbyLines.Any(line => line.Category == "Doğalgaz Hattı"))
                {
                    return _localizer["Rule_GasPipeProximity"];
                }
            }
            if (pointDto.Category == "Doğalgaz Hattı")
            {
                var nearbyPoints = await _unitOfWork.Points.GetNearbyPointsAsync(pointDto.WKT, 100);
                if (nearbyPoints.Any(point => point.Category == "Elektrik Direği"))
                {
                    return _localizer["Rule_GasPipeNearPole"];
                }
            }
            if (pointDto.Category == "Su Hattı")
            {
                var nearbyPoints = await _unitOfWork.Points.GetNearbyPointsAsync(pointDto.WKT, 10);
                if (nearbyPoints.Any(point => point.Category == "Trafo"))
                {
                    return _localizer["Rule_WaterPipeNearTransformer"];
                }
            }
            if (pointDto.Category == "Vana")
            {
                var nearbyLines = await _unitOfWork.Points.GetNearbyLineStringsAsync(pointDto.WKT, 10); // Tolerans 10m
                if (!nearbyLines.Any(line => line.Category == "Su Hattı"))
                {
                    return _localizer["Rule_ValveMustBeOnWaterPipe"];
                }
            }
            if (pointDto.Category == "Trafo")
            {
                var isWithinPark = await _unitOfWork.Points.IsPointWithinPolygonOfCategoryAsync(pointDto.WKT, "Park Alanı");
                if (!isWithinPark)
                {
                    return _localizer["Rule_TransformerNotInPark"];
                }

                var nearbyLines = await _unitOfWork.Points.GetNearbyLineStringsAsync(pointDto.WKT, 10);
                if (nearbyLines.Any(line => line.Category == "Su Hattı"))
                {
                    return _localizer["Rule_TransformerNearWaterPipe"];
                }
            }
            if (pointDto.Category == "Park Alanı")
            {
                var doesOverlap = await _unitOfWork.Points.DoesPolygonOverlapWithSameCategoryAsync(pointDto.WKT, "Park Alanı");
                if (doesOverlap)
                {
                    return _localizer["Rule_ParkOverlap"];
                }

                var containsBuilding = await _unitOfWork.Points.DoesPolygonContainPointsOfCategoryAsync(pointDto.WKT, "Bina");
                if (containsBuilding)
                {
                    return _localizer["Rule_ParkContainsBuilding"];
                }
            }
            return null;
        }

        public async Task<string?> ValidateUpdatePointRulesAsync(int id, AddPointDto pointDto)
        {
            if (pointDto.Category.EndsWith("(Kuralsız)")) return null;

            if (pointDto.Category == "Bina")
            {
                var intersectingPolygons = await _unitOfWork.Points.GetIntersectingPolygonsAsync(pointDto.WKT);
                if (intersectingPolygons.Any(p => p.Category == "Park Alanı"))
                {
                    return _localizer["Rule_BuildingInPark"];
                }
            }
            if (pointDto.Category == "Elektrik Direği")
            {
                var nearbyLines = await _unitOfWork.Points.GetNearbyLineStringsAsync(pointDto.WKT, 100);
                if (nearbyLines.Any(line => line.Category == "Doğalgaz Hattı"))
                {
                    return _localizer["Rule_GasPipeProximity"];
                }
            }
            if (pointDto.Category == "Doğalgaz Hattı")
            {
                var nearbyPoints = await _unitOfWork.Points.GetNearbyPointsAsync(pointDto.WKT, 100);
                if (nearbyPoints.Any(point => point.Category == "Elektrik Direği"))
                {
                    return _localizer["Rule_GasPipeNearPole"];
                }
            }
            if (pointDto.Category == "Su Hattı")
            {
                var nearbyPoints = await _unitOfWork.Points.GetNearbyPointsAsync(pointDto.WKT, 10);
                if (nearbyPoints.Any(point => point.Category == "Trafo"))
                {
                    return _localizer["Rule_WaterPipeNearTransformer"];
                }
            }
            if (pointDto.Category == "Vana")
            {
                var nearbyLines = await _unitOfWork.Points.GetNearbyLineStringsAsync(pointDto.WKT, 10);
                if (!nearbyLines.Any(line => line.Category == "Su Hattı"))
                {
                    return _localizer["Rule_ValveMustBeOnWaterPipe"];
                }
            }
            if (pointDto.Category == "Trafo")
            {
                var isWithinPark = await _unitOfWork.Points.IsPointWithinPolygonOfCategoryAsync(pointDto.WKT, "Park Alanı");
                if (!isWithinPark)
                {
                    return _localizer["Rule_TransformerNotInPark"];
                }
                var nearbyLines = await _unitOfWork.Points.GetNearbyLineStringsAsync(pointDto.WKT, 10);
                if (nearbyLines.Any(line => line.Category == "Su Hattı"))
                {
                    return _localizer["Rule_TransformerNearWaterPipe"];
                }
            }
            if (pointDto.Category == "Park Alanı")
            {
                var doesOverlap = await _unitOfWork.Points.DoesPolygonOverlapWithSameCategoryAsync(pointDto.WKT, "Park Alanı", id);
                if (doesOverlap)
                {
                    return _localizer["Rule_ParkOverlap"];
                }
                var containsBuilding = await _unitOfWork.Points.DoesPolygonContainPointsOfCategoryAsync(pointDto.WKT, "Bina");
                if (containsBuilding)
                {
                    return _localizer["Rule_ParkContainsBuilding"];
                }
            }
            return null;
        }



        public async Task<Point?> AddAsync(AddPointDto newPointDto)
        {
            try
            {
                string? imagePath = null;
                if (newPointDto.ImageFile != null && newPointDto.ImageFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.ContentRootPath, "Uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + newPointDto.ImageFile.FileName;
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await newPointDto.ImageFile.CopyToAsync(fileStream);
                    }
                    imagePath = Path.Combine("uploads", uniqueFileName).Replace("\\", "/");
                }
                var newPoint = new Point
                {
                    Name = newPointDto.Name,
                    WKT = newPointDto.WKT,
                    Type = GetWktType(newPointDto.WKT),
                    Category = newPointDto.Category,
                    ImagePath = imagePath
                };
                await _unitOfWork.Points.AddAsync(newPoint);
                await _unitOfWork.CompleteAsync();
                return newPoint;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AddAsync metodu sırasında bir hata oluştu.");
                return null;
            }
        }

        public async Task<Point?> UpdateAsync(int id, AddPointDto updatedPointDto)
        {
            try
            {
                var pointInDb = await _unitOfWork.Points.GetByIdAsync(id);
                if (pointInDb == null)
                {
                    _logger.LogWarning($"Güncellenecek nokta bulunamadı. Id: {id}");
                    return null;
                }
                if (updatedPointDto.ImageFile != null && updatedPointDto.ImageFile.Length > 0)
                {
                    if (!string.IsNullOrEmpty(pointInDb.ImagePath))
                    {
                        var oldImagePath = Path.Combine(_webHostEnvironment.ContentRootPath, pointInDb.ImagePath);
                        if (File.Exists(oldImagePath))
                        {
                            File.Delete(oldImagePath);
                        }
                    }
                    var uploadsFolder = Path.Combine(_webHostEnvironment.ContentRootPath, "Uploads");
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + updatedPointDto.ImageFile.FileName;
                    var newFilePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var fileStream = new FileStream(newFilePath, FileMode.Create))
                    {
                        await updatedPointDto.ImageFile.CopyToAsync(fileStream);
                    }
                    pointInDb.ImagePath = Path.Combine("uploads", uniqueFileName).Replace("\\", "/");
                }
                pointInDb.Name = updatedPointDto.Name;
                pointInDb.WKT = updatedPointDto.WKT;
                pointInDb.Type = GetWktType(updatedPointDto.WKT);
                pointInDb.Category = updatedPointDto.Category;
                _unitOfWork.Points.Update(pointInDb);
                await _unitOfWork.CompleteAsync();
                return pointInDb;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Nokta güncellenirken bir hata oluştu. Id: {id}");
                return null;
            }
        }

        public async Task<List<Point>?> AddRangeAsync(List<AddPointDto> pointsToAddDtos)
        {
            try
            {
                var pointsToAdd = pointsToAddDtos.Select(dto => new Point
                {
                    Name = dto.Name,
                    WKT = dto.WKT,
                    Type = GetWktType(dto.WKT),
                    Category = dto.Category
                }).ToList();
                await _unitOfWork.Points.AddRangeAsync(pointsToAdd);
                await _unitOfWork.CompleteAsync();
                return pointsToAdd;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AddRangeAsync metodu sırasında bir hata oluştu.");
                return null;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var pointToDelete = await _unitOfWork.Points.GetByIdAsync(id);
                if (pointToDelete == null)
                {
                    _logger.LogWarning($"Silinecek nokta bulunamadı. Id: {id}");
                    return false;
                }
                if (!string.IsNullOrEmpty(pointToDelete.ImagePath))
                {
                    var imagePath = Path.Combine(_webHostEnvironment.ContentRootPath, pointToDelete.ImagePath);
                    if (File.Exists(imagePath))
                    {
                        File.Delete(imagePath);
                    }
                }
                _unitOfWork.Points.Delete(pointToDelete);
                await _unitOfWork.CompleteAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Nokta silinirken bir hata oluştu. Id: {id}");
                return false;
            }
        }

        public async Task<List<Point>> GetAllAsync()
        {
            try
            {
                var points = await _unitOfWork.Points.GetAllAsync();
                return points.ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Tüm noktalar getirilirken bir hata oluştu.");
                return new List<Point>();
            }
        }

        public async Task<(List<Point> Points, int TotalRecords)> GetAllPaginatedAsync(int pageNumber, int pageSize, string? searchTerm, string? selectedType, string? selectedCategory)
        {
            try
            {
                var query = _unitOfWork.Points.GetAll();
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(p => p.Name.ToLower().Contains(searchTerm.ToLower()));
                }
                if (!string.IsNullOrEmpty(selectedType) && selectedType != "all")
                {
                    query = query.Where(p => p.Type.ToLower() == selectedType.ToLower());
                }
                if (!string.IsNullOrEmpty(selectedCategory) && selectedCategory != "all")
                {
                    query = query.Where(p => p.Category == selectedCategory);
                }
                var totalRecords = await query.CountAsync();
                var points = await query
                    .OrderBy(p => p.Id)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
                return (points, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Sayfalanmış ve filtrelenmiş noktalar getirilirken bir hata oluştu.");
                return (new List<Point>(), 0);
            }
        }

        public async Task<Point?> GetByIdAsync(int id)
        {
            try
            {
                return await _unitOfWork.Points.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Id'ye göre nokta getirilirken bir hata oluştu. Id: {id}");
                return null;
            }
        }

        public async Task<bool> WktExistsAsync(string wkt, int? excludeId = null)
        {
            try
            {
                var existingPoints = await _unitOfWork.Points.GetByWktAsync(wkt);
                return existingPoints.Any(p => p.Id != excludeId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "WktExistsAsync metodu sırasında bir hata oluştu.");
                return true;
            }
        }

        public async Task<bool> NameAndTypeExistsAsync(string name, string wkt, int? excludeId = null)
        {
            try
            {
                var newWktType = GetWktType(wkt);
                var pointsWithSameName = await _unitOfWork.Points.FindAsync(p => p.Name.ToLower() == name.ToLower());
                return pointsWithSameName.Any(p =>
                    p.Id != excludeId &&
                    GetWktType(p.WKT).Equals(newWktType, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "NameAndTypeExistsAsync metodu sırasında bir hata oluştu.");
                return true;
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