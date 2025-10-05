namespace HarryProject.Web.Models;

public class CameraDto
{
    public int Id { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string CameraType { get; set; } = string.Empty;
}

public class PlantingSectionDto
{
    public int Id { get; set; }
    public int GrowthDensity { get; set; }
    public int WateringLevel { get; set; }
    public bool Fertilized { get; set; }
    
    public string GrowthDensityName => ((Density)GrowthDensity).ToString();
    public string WateringLevelName => ((WaterLevel)WateringLevel).ToString();
}

public class ParentImageDto
{
    public int Id { get; set; }
    public float RobotXCoord { get; set; }
    public float RobotYCoord { get; set; }
    public float? CenterXCoord { get; set; }
    public float? CenterYCoord { get; set; }
    public float CameraAngle { get; set; }
    public DateTime TimeCaptured { get; set; }
    public int CameraUsed { get; set; }
    public string ImageStoredAt { get; set; } = string.Empty;
    public float? HeightOfCamera { get; set; }
    public int? RowNumber { get; set; }
    public float? DistanceInRow { get; set; }
    public int Section { get; set; }
    public bool NaturalLighting { get; set; }
    public bool ArtificialLighting { get; set; }
    public float? LightingIntensityLumen { get; set; }
    public string? LightingIntensitySetting { get; set; }
    public string? LightingColorHex { get; set; }
}

public class ChildImageDto
{
    public int Id { get; set; }
    public int ParentImageId { get; set; }
    public float PlantXCoord { get; set; }
    public float PlantYCoord { get; set; }
    public int? ImgXCropped { get; set; }
    public int? ImgYCropped { get; set; }
    public int? ImgCroppedLength { get; set; }
    public int? ImgCroppedWidth { get; set; }
}

public record CreateCameraDto(
    string SerialNumber,
    string CameraType
);

public record CreatePlantingSectionDto(
    int Id,
    string GrowthDensity,
    string WateringLevel,
    bool Fertilized
);

public record CreateParentImageDto(
    float RobotXCoord,
    float RobotYCoord,
    float? CenterXCoord,
    float? CenterYCoord,
    float CameraAngle,
    DateTime TimeCaptured,
    int CameraUsed,
    string ImageStoredAt,
    float? HeightOfCamera,
    int? RowNumber,
    float? DistanceInRow,
    int Section,
    bool NaturalLighting,
    bool ArtificialLighting,
    float? LightingIntensityLumen,
    string? LightingIntensitySetting,
    string? LightingColorHex
);

public record CreateChildImageDto(
    int ParentImageId,
    float PlantXCoord,
    float PlantYCoord,
    int? ImgXCropped,
    int? ImgYCropped,
    int? ImgCroppedLength,
    int? ImgCroppedWidth
);

public enum Density
{
    Low,
    Medium,
    High
}

public enum WaterLevel
{
    Low,
    High
}