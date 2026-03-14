using Microsoft.EntityFrameworkCore;
using WebApplicationAssetManagement.Models;
using WebApplicationAssetManagement.Repository;
using WebApplicationAssetManagement.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//1-connection string as middleware
builder.Services.AddDbContext<AssetmanagementContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("WebApiDBConnection")));

builder.Services.AddScoped<IAssetRepository, AssetRepositoryImpl>();
builder.Services.AddScoped<IAssetService, AssetServiceImpl>();
builder.Services.AddScoped<IVendorRepository, VendorRepositoryImpl>();
builder.Services.AddScoped<IVendorService, VendorServiceImpl>();


//configuring the json option to quick fix cycles ignore cycles better than json ingnore annotation
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
