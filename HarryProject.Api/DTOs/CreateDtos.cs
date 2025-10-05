namespace HarryProject.Api.DTOs;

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
