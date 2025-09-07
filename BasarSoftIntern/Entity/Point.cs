using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;
using NetTopologySuite.Geometries;
namespace BasarSoftIntern.Entity
{
    public class Point
    {
        public int Id { get; set; }

        [SwaggerSchema(Description = "Konum adı")]
        [Required(ErrorMessage = "Konum adı boş olamaz.")]
        [StringLength(50, ErrorMessage = "Konum adı 50 karakterden uzun olamaz.")]
        public string Name { get; set; }

        [SwaggerSchema(Description = "Konum WKT formatındaki koordinatı")]
        [Required(ErrorMessage = "Konum koordinat bilgisi (WKT) boş olamaz.")]
        [RegularExpression(
            @"^((POINT\s?\(-?\d{1,3}(\.\d{1,4})?\s-?\d{1,3}(\.\d{1,4})?\))|" +
            @"(LINESTRING\s?\(-?\d{1,3}(\.\d{1,4})?\s-?\d{1,3}(\.\d{1,4})?(,\s?-?\d{1,3}(\.\d{1,4})?\s-?\d{1,3}(\.\d{1,4})?){1,49}\))|" +
            @"(POLYGON\s?\(\(-?\d{1,3}(\.\d{1,4})?\s-?\d{1,3}(\.\d{1,4})?(,\s?-?\d{1,3}(\.\d{1,4})?\s-?\d{1,3}(\.\d{1,4})?){3,49}\)\)))$",
            ErrorMessage = "Geçersiz WKT formatı. LINESTRING ve POLYGON en fazla 50 nokta içerebilir.")]
        [StringLength(512, ErrorMessage = "WKT verisi 512 karakterden uzun olamaz.")]
        public string WKT { get; set; }

        [SwaggerSchema(Description = "Geometrik şeklin türü (Point, LineString, Polygon)")]
        [StringLength(20)]
        public string Type { get; set; }

        [SwaggerSchema(Description = "Konuma ait resmin dosya yolu")]
        public string ImagePath { get; set; }

        [SwaggerSchema(Description = "Geometrinin alt türü (örn: Elektrik Direği, Doğalgaz Hattı)")]
        [StringLength(50)]
        public string Category { get; set; }

    }
}