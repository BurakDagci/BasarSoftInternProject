// DTOs/AddPointDto.cs - GÜNCELLENMİŞ HALİ

using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations;

namespace BasarSoftIntern.DTOs
{
    public class AddPointDto
    {
        [Required(ErrorMessage = "Konum adı boş olamaz.")]
        [StringLength(50, ErrorMessage = "Konum adı 50 karakterden uzun olamaz.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "WKT verisi zorunludur.")]

        [StringLength(512, ErrorMessage = "WKT verisi 512 karakterden uzun olamaz.")]
        public string WKT { get; set; }

        [StringLength(50)]
        public string Category { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}