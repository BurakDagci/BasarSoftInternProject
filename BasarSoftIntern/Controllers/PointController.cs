#nullable enable
using BasarSoftIntern.DTOs;
using BasarSoftIntern.Interfaces;
using BasarSoftIntern.Resources;
using BasarSoftIntern.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BasarSoftIntern.Entity;
using Microsoft.Extensions.Logging;
using System;
using BasarSoftIntern.Core.Interfaces;

namespace BasarSoftIntern.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class PointController : CustomBaseController
    {
        private readonly IPointService _pointService;
        private readonly IStringLocalizer<Messages> _localizer;
        private readonly ILogger<PointController> _logger;

        public PointController(IPointService pointService, IStringLocalizer<Messages> localizer, ILogger<PointController> logger)
        {
            _pointService = pointService;
            _localizer = localizer;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPoints([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 100, [FromQuery] string? searchTerm = null, [FromQuery] string? selectedType = null, [FromQuery] string? selectedCategory = null)
        {
            var (points, totalRecords) = await _pointService.GetAllPaginatedAsync(pageNumber, pageSize, searchTerm, selectedType, selectedCategory);

            var pointsDto = points.Select(p => new PointDto
            {
                Id = p.Id,
                Name = p.Name,
                WKT = p.WKT,
                Type = p.Type,
                Category = p.Category,
                ImagePath = p.ImagePath
            }).ToList();

            _logger.LogInformation($"Sayfa {pageNumber} için {pointsDto.Count} adet nokta başarıyla getirildi.");

            return CreateApiResponse(ApiResponse<List<PointDto>>.Success(pointsDto, 200, totalRecords));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMapPoints()
        {
            var points = await _pointService.GetAllAsync();

            var pointsDto = points.Select(p => new PointDto
            {
                Id = p.Id,
                Name = p.Name,
                WKT = p.WKT,
                Type = p.Type,
                Category = p.Category,
                ImagePath = p.ImagePath
            }).ToList();

            _logger.LogInformation($"Harita için {pointsDto.Count} adet nokta başarıyla getirildi.");

            return CreateApiResponse(ApiResponse<List<PointDto>>.Success(pointsDto, 200));
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetPointById(int id)
        {
            var point = await _pointService.GetByIdAsync(id);
            if (point == null)
            {
                _logger.LogInformation($"Getirilecek nokta bulunamadı.");
                return CreateApiResponse(ApiResponse<Point>.Fail(_localizer["PointNotFound"], 404));
            }
            _logger.LogInformation($"Nokta başarıyla getirildi.");
            return CreateApiResponse(ApiResponse<Point>.Success(point, 200));
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddPoint([FromForm] AddPointDto newPointDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return CreateApiResponse(ApiResponse<Point>.Fail(string.Join(", ", errors), 400));
            }

            bool isPoint = newPointDto.WKT.Trim().StartsWith("POINT", StringComparison.OrdinalIgnoreCase);
            if (isPoint && (newPointDto.ImageFile == null || newPointDto.ImageFile.Length == 0))
            {
                return CreateApiResponse(ApiResponse<Point>.Fail(_localizer["Error_ImageRequired"], 400));
            }
            else if (!isPoint && newPointDto.ImageFile != null)
            {
                return CreateApiResponse(ApiResponse<Point>.Fail(_localizer["Error_ImageForPointOnly"], 400));
            }

            if (!_pointService.IsWktValid(newPointDto.WKT))
            {
                return CreateApiResponse(ApiResponse<Point>.Fail(_localizer["InvalidWktFormat"], 400));
            }
            if (await _pointService.WktExistsAsync(newPointDto.WKT))
            {
                var wktType = newPointDto.WKT.Split('(')[0].Trim();
                return CreateApiResponse(ApiResponse<Point>.Fail(_localizer["WktConflict", wktType], 409));
            }
            if (await _pointService.NameAndTypeExistsAsync(newPointDto.Name, newPointDto.WKT))
            {
                var wktType = newPointDto.WKT.Split('(')[0].Trim();
                return CreateApiResponse(ApiResponse<Point>.Fail(_localizer["NameAndTypeConflict", newPointDto.Name, wktType], 409));
            }

            var validationError = await _pointService.ValidateAddPointRulesAsync(newPointDto);
            if (validationError != null)
            {
                _logger.LogWarning(validationError);
                return CreateApiResponse(ApiResponse<Point>.Fail(validationError, 409));
            }

            var addedPoint = await _pointService.AddAsync(newPointDto);

            if (addedPoint == null)
            {
                return CreateApiResponse(ApiResponse<Point>.Fail(_localizer["UnknownError"], 500));
            }

            _logger.LogInformation($"Yeni nokta başarıyla eklendi. Id: {addedPoint.Id}");
            return CreateApiResponse(ApiResponse<Point>.Success(addedPoint, 201));
        }

        [HttpPost]
        public async Task<IActionResult> AddRange([FromBody] List<AddPointDto> pointsToAddDtos)
        {
            foreach (var pointDto in pointsToAddDtos)
            {
                if (!_pointService.IsWktValid(pointDto.WKT))
                {
                    _logger.LogWarning($"AddRange isteği geçersiz WKT formatı nedeniyle reddedildi. WKT: {pointDto.WKT}");
                    return CreateApiResponse(ApiResponse<List<Point>>.Fail(_localizer["InvalidWktFormat"], 400));
                }
            }

            var duplicateWktsInRequest = pointsToAddDtos
                .GroupBy(p => p.WKT.ToLower())
                .Where(g => g.Count() > 1)
                .Select(g => g.Key);

            if (duplicateWktsInRequest.Any())
            {
                _logger.LogWarning($"AddRange isteği içinde tekrar eden WKT değerleri nedeniyle reddedildi. WKT'ler: {string.Join(", ", duplicateWktsInRequest)}");
                return CreateApiResponse(ApiResponse<List<Point>>.Fail(_localizer["DuplicateWktInRequest", string.Join(", ", duplicateWktsInRequest)], 409));
            }

            var duplicateNameAndTypeInRequest = pointsToAddDtos
                .GroupBy(p => new { Name = p.Name.ToLower(), Type = p.WKT.Split('(')[0].Trim().ToLower() })
                .Where(g => g.Count() > 1)
                .Select(g => $"{g.Key.Name} ({g.Key.Type})");

            if (duplicateNameAndTypeInRequest.Any())
            {
                _logger.LogWarning($"AddRange isteği içinde tekrar eden isim ve tip kombinasyonları nedeniyle reddedildi. Kombinasyonlar: {string.Join(", ", duplicateNameAndTypeInRequest)}");
                return CreateApiResponse(ApiResponse<List<Point>>.Fail(_localizer["DuplicateNameAndTypeInRequest", string.Join(", ", duplicateNameAndTypeInRequest)], 409));
            }

            foreach (var pointDto in pointsToAddDtos)
            {
                if (await _pointService.WktExistsAsync(pointDto.WKT))
                {
                    _logger.LogWarning($"AddRange isteğindeki WKT değeri sistemde zaten mevcut. WKT: {pointDto.WKT}");
                    return CreateApiResponse(ApiResponse<List<Point>>.Fail(_localizer["SystemWktConflict", pointDto.WKT], 409));
                }

                if (await _pointService.NameAndTypeExistsAsync(pointDto.Name, pointDto.WKT))
                {
                    var wktType = pointDto.WKT.Split('(')[0].Trim();
                    _logger.LogWarning($"AddRange isteğindeki isim ve tip kombinasyonu sistemde zaten mevcut. İsim: {pointDto.Name}, Tip: {wktType}");
                    return CreateApiResponse(ApiResponse<List<Point>>.Fail(_localizer["SystemNameAndTypeConflict", pointDto.Name, wktType], 409));
                }
            }

            var addedPoints = await _pointService.AddRangeAsync(pointsToAddDtos);

            if (addedPoints == null || !addedPoints.Any())
            {
                _logger.LogError("AddRange metodu sırasında bilinmeyen bir hata oluştu.");
                return CreateApiResponse(ApiResponse<List<Point>>.Fail(_localizer["AddRangeError"], 500));
            }

            _logger.LogInformation($"Başarıyla {addedPoints.Count} adet nokta eklendi.");
            return CreateApiResponse(ApiResponse<List<Point>>.Success(addedPoints, 201));
        }

        [HttpPost("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdatePoint(int id, [FromForm] AddPointDto updatedPointDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                _logger.LogWarning($"UpdatePoint isteği validasyon hatası nedeniyle reddedildi: {string.Join(", ", errors)}");
                return CreateApiResponse(ApiResponse<Point>.Fail(string.Join(", ", errors), 400));
            }
            var validationError = await _pointService.ValidateUpdatePointRulesAsync(id, updatedPointDto);
            if (validationError != null)
            {
                _logger.LogWarning($"Güncelleme kural ihlali nedeniyle reddedildi. Id: {id}, Hata: {validationError}");
                return CreateApiResponse(ApiResponse<object>.Fail(validationError, 409)); // 409 Conflict
            }

            if (!_pointService.IsWktValid(updatedPointDto.WKT))
            {
                _logger.LogWarning($"UpdatePoint isteği geçersiz WKT formatı nedeniyle reddedildi. Id: {id}, WKT: {updatedPointDto.WKT}");
                return CreateApiResponse(ApiResponse<object>.Fail(_localizer["InvalidWktFormat"], 400));
            }

            var pointInDb = await _pointService.GetByIdAsync(id);
            if (pointInDb == null)
            {
                _logger.LogWarning($"Güncellenmek istenen nokta bulunamadı. Id: {id}");
                return CreateApiResponse(ApiResponse<object>.Fail(_localizer["UpdatePointNotFound"], 404));
            }

            if (await _pointService.WktExistsAsync(updatedPointDto.WKT, id))
            {
                _logger.LogWarning($"Güncelleme isteği WKT çakışması nedeniyle reddedildi. Id: {id}, WKT: {updatedPointDto.WKT}");
                return CreateApiResponse(ApiResponse<object>.Fail(_localizer["UpdateWktConflict"], 409));
            }

            if (await _pointService.NameAndTypeExistsAsync(updatedPointDto.Name, updatedPointDto.WKT, id))
            {
                var wktType = updatedPointDto.WKT.Split('(')[0].Trim();
                _logger.LogWarning($"Güncelleme isteği isim ve tip çakışması nedeniyle reddedildi. Id: {id}, İsim: {updatedPointDto.Name}, Tip: {wktType}");
                return CreateApiResponse(ApiResponse<object>.Fail(_localizer["UpdateNameAndTypeConflict", updatedPointDto.Name, wktType], 409));
            }

            var result = await _pointService.UpdateAsync(id, updatedPointDto);

            if (result == null)
            {
                _logger.LogError($"UpdatePoint metodu sırasında bilinmeyen bir hata oluştu. Id: {id}");
                return CreateApiResponse(ApiResponse<object>.Fail(_localizer["UpdateError"], 500));
            }

            _logger.LogInformation($"Nokta başarıyla güncellendi. Id: {id}");
            return CreateApiResponse(ApiResponse<Point>.Success(result, 200));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePoint(int id)
        {
            var result = await _pointService.DeleteAsync(id);
            if (!result)
            {
                _logger.LogWarning($"Silinmek istenen nokta bulunamadı. Id: {id}");
                return CreateApiResponse(ApiResponse<object>.Fail(_localizer["DeletePointNotFound"], 404));
            }

            _logger.LogInformation($"Nokta başarıyla silindi. Id: {id}");
            return CreateApiResponse(ApiResponse<object>.Success(204));
        }
    }
}