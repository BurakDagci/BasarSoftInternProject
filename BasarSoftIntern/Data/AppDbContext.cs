using BasarSoftIntern.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using Npgsql;

namespace BasarSoftIntern.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<BasarSoftIntern.Entity.Point> Points { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresExtension("postgis");

            var wktReader = new WKTReader();
            var wktWriter = new WKTWriter();

            var geometryConverter = new ValueConverter<string, Geometry>(
                v => wktReader.Read(v),
                v => wktWriter.Write(v)
            );

            modelBuilder.Entity<BasarSoftIntern.Entity.Point>(entity =>
            {
                entity.ToTable("points");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name).HasColumnName("name");

                entity.Property(e => e.WKT)
                    .HasColumnName("wkt")
                    .HasColumnType("geometry(Geometry, 4326)") 
                    .HasConversion(geometryConverter);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}