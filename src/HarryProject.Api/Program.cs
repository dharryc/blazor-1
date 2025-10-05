using Microsoft.EntityFrameworkCore;
using HarryProject.Api.DTOs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

// Add CORS for production
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowWebApp", policy =>
    {
        policy.WithOrigins(
            builder.Configuration["WebAppUrl"] ?? "https://localhost:7243",
            "https://*.azurecontainerapps.io"
        )
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Data Source=./project7.db";
    options.UseSqlite(connectionString);
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

app.MapPost("/api/cameras", async (CreateCameraDto dto, AppDbContext db) =>
{
    var camera = new Camera
    {
        SerialNumber = dto.SerialNumber,
        CameraType = dto.CameraType
    };
    
    db.Cameras.Add(camera);
    await db.SaveChangesAsync();
    
    return Results.Created($"/api/cameras/{camera.Id}", camera);
});

app.MapGet("/api/cameras", async (AppDbContext db) =>
{
    var cameras = await db.Cameras.ToListAsync();
    return Results.Ok(cameras);
});

app.MapPost("/api/planting-sections", async (CreatePlantingSectionDto dto, AppDbContext db) =>
{
    try
    {
        // Check if ID already exists
        var existingSection = await db.PlantingSections.FindAsync(dto.Id);
        if (existingSection != null)
        {
            return Results.Conflict($"Planting section with ID {dto.Id} already exists");
        }

        if (!Enum.TryParse<PlantingSection.Density>(dto.GrowthDensity, true, out var density))
        {
            return Results.BadRequest($"Invalid growth density. Valid values: {string.Join(", ", Enum.GetNames<PlantingSection.Density>())}");
        }
        
        if (!Enum.TryParse<PlantingSection.WaterLevel>(dto.WateringLevel, true, out var waterLevel))
        {
            return Results.BadRequest($"Invalid watering level. Valid values: {string.Join(", ", Enum.GetNames<PlantingSection.WaterLevel>())}");
        }
        
        var section = new PlantingSection
        {
            Id = dto.Id,
            GrowthDensity = density,
            WateringLevel = waterLevel,
            Fertilized = dto.Fertilized
        };
        
        db.PlantingSections.Add(section);
        await db.SaveChangesAsync();
        
        return Results.Created($"/api/planting-sections/{section.Id}", section);
    }
    catch (Exception ex)
    {
        return Results.Problem($"An error occurred while creating the planting section: {ex.Message}");
    }
});

app.MapGet("/api/planting-sections", async (AppDbContext db) =>
{
    var sections = await db.PlantingSections.ToListAsync();
    return Results.Ok(sections);
});

app.MapPost("/api/parent-images", async (CreateParentImageDto dto, AppDbContext db) =>
{
    var cameraExists = await db.Cameras.AnyAsync(c => c.Id == dto.CameraUsed);
    if (!cameraExists)
    {
        return Results.BadRequest($"Camera with ID {dto.CameraUsed} does not exist");
    }
    
    var sectionExists = await db.PlantingSections.AnyAsync(s => s.Id == dto.Section);
    if (!sectionExists)
    {
        return Results.BadRequest($"Planting section with ID {dto.Section} does not exist");
    }
    
    if (dto.NaturalLighting == dto.ArtificialLighting)
    {
        return Results.BadRequest("Exactly one of NaturalLighting or ArtificialLighting must be true");
    }
    
    var parentImage = new ParentImage
    {
        RobotXCoord = dto.RobotXCoord,
        RobotYCoord = dto.RobotYCoord,
        CenterXCoord = dto.CenterXCoord,
        CenterYCoord = dto.CenterYCoord,
        CameraAngle = dto.CameraAngle,
        TimeCaptured = dto.TimeCaptured,
        CameraUsed = dto.CameraUsed,
        ImageStoredAt = dto.ImageStoredAt,
        HeightOfCamera = dto.HeightOfCamera,
        RowNumber = dto.RowNumber,
        DistanceInRow = dto.DistanceInRow,
        Section = dto.Section,
        NaturalLighting = dto.NaturalLighting,
        ArtificialLighting = dto.ArtificialLighting,
        LightingIntensityLumen = dto.LightingIntensityLumen,
        LightingIntensitySetting = dto.LightingIntensitySetting,
        LightingColorHex = dto.LightingColorHex
    };
    
    db.ParentImages.Add(parentImage);
    await db.SaveChangesAsync();
    
    return Results.Created($"/api/parent-images/{parentImage.Id}", parentImage);
});

app.MapGet("/api/parent-images", async (AppDbContext db) =>
{
    var images = await db.ParentImages.ToListAsync();
    return Results.Ok(images);
});

app.MapPost("/api/child-images", async (CreateChildImageDto dto, AppDbContext db) =>
{
    var parentExists = await db.ParentImages.AnyAsync(p => p.Id == dto.ParentImageId);
    if (!parentExists)
    {
        return Results.BadRequest($"Parent image with ID {dto.ParentImageId} does not exist");
    }
    
    var childImage = new ChildImage
    {
        ParentImageId = dto.ParentImageId,
        PlantXCoord = dto.PlantXCoord,
        PlantYCoord = dto.PlantYCoord,
        ImgXCropped = dto.ImgXCropped,
        ImgYCropped = dto.ImgYCropped,
        ImgCroppedLength = dto.ImgCroppedLength,
        ImgCroppedWidth = dto.ImgCroppedWidth
    };
    
    db.ChildImages.Add(childImage);
    await db.SaveChangesAsync();
    
    return Results.Created($"/api/child-images/{childImage.Id}", childImage);
});

app.MapGet("/api/child-images", async (AppDbContext db) =>
{
    var images = await db.ChildImages.ToListAsync();
    return Results.Ok(images);
});

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowWebApp");

app.Run();