using HarryProject.Web.Models;
using System.Text.Json;

namespace HarryProject.Web.Services;

public class SiteServices
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public SiteServices(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task<List<CameraDto>> GetCamerasAsync()
    {
        var response = await _httpClient.GetAsync("/api/cameras");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<CameraDto>>(json, _jsonOptions) ?? [];
    }

    public async Task<CameraDto?> CreateCameraAsync(string serialNumber, string cameraType)
    {
        var dto = new CreateCameraDto(serialNumber, cameraType);
        var json = JsonSerializer.Serialize(dto, _jsonOptions);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync("/api/cameras", content);
        response.EnsureSuccessStatusCode();
        
        var responseJson = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<CameraDto>(responseJson, _jsonOptions);
    }

    public async Task<List<PlantingSectionDto>> GetPlantingSectionsAsync()
    {
        var response = await _httpClient.GetAsync("/api/planting-sections");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<PlantingSectionDto>>(json, _jsonOptions) ?? [];
    }

    public async Task<PlantingSectionDto?> CreatePlantingSectionAsync(CreatePlantingSectionDto newSection)
    {
        var json = JsonSerializer.Serialize(newSection, _jsonOptions);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync("/api/planting-sections", content);
        response.EnsureSuccessStatusCode();
        
        var responseJson = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<PlantingSectionDto>(responseJson, _jsonOptions);
    }

    public async Task<List<ParentImageDto>> GetParentImagesAsync()
    {
        var response = await _httpClient.GetAsync("/api/parent-images");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<ParentImageDto>>(json, _jsonOptions) ?? new List<ParentImageDto>();
    }

    public async Task<ParentImageDto?> CreateParentImageAsync(CreateParentImageDto dto)
    {
        var json = JsonSerializer.Serialize(dto, _jsonOptions);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync("/api/parent-images", content);
        response.EnsureSuccessStatusCode();
        
        var responseJson = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ParentImageDto>(responseJson, _jsonOptions);
    }

    public async Task<List<ChildImageDto>> GetChildImagesAsync()
    {
        var response = await _httpClient.GetAsync("/api/child-images");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<ChildImageDto>>(json, _jsonOptions) ?? [];
    }

    public async Task<ChildImageDto?> CreateChildImageAsync(CreateChildImageDto dto)
    {
        var json = JsonSerializer.Serialize(dto, _jsonOptions);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync("/api/child-images", content);
        response.EnsureSuccessStatusCode();
        
        var responseJson = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ChildImageDto>(responseJson, _jsonOptions);
    }
}