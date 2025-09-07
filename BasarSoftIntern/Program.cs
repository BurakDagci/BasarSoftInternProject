// Program.cs
using BasarSoftIntern.Core.Interfaces;
using BasarSoftIntern.Core.Repositories;
using BasarSoftIntern.Data;
using BasarSoftIntern.Interfaces;
using BasarSoftIntern.Repositories;
using BasarSoftIntern.Resources;
using BasarSoftIntern.Services;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite;
using Npgsql;
using Microsoft.Extensions.FileProviders;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins("http://localhost:3000") 
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});



//ADO.NET  Veritabaný 
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
dataSourceBuilder.UseNetTopologySuite();
var dataSource = dataSourceBuilder.Build();
builder.Services.AddSingleton(dataSource);



//EF Core DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"), npgsqlOptions =>
    {
        npgsqlOptions.UseNetTopologySuite();
    });
});



// Add services to the container.
builder.Services.AddLocalization();
builder.Services.AddControllers();

//Unit of Work ve Generic Repository
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

//Servis Implementasyonlarý
builder.Services.AddScoped<IPointService, PointEfService>();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection(); // hata çözmek için bu satýrý kaldýrdým.

// wwwroot klasöründeki dosyalarýn (resimler vb.) dýþarýdan eriþilebilir olmasýný saðlar.
app.UseStaticFiles();

app.UseStaticFiles(new StaticFileOptions
{
    // Fiziksel olarak hangi klasörün hedefleneceðini belirtiyoruz.
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "Uploads")),
    // Tarayýcýdan hangi URL yolu ile eriþileceðini belirtiyoruz.
    RequestPath = "/uploads"
});

app.UseCors(MyAllowSpecificOrigins);


app.UseAuthorization();

app.MapControllers();

app.Run();