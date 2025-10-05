public class Camera
{
    public int Id { get; set; }
    public string SerialNumber { get; set; }
    public string CameraType { get; set; }
}
public class PlantingSection
{
public enum Density { Low, Medium, High }
public enum WaterLevel { Low, High }
    public int Id { get; set; }
    public Density GrowthDensity { get; set; }
    public WaterLevel WateringLevel { get; set; }
    public bool Fertilized { get; set; }
}

public class ParentImage
{
    public int Id { get; set; }
    public float RobotXCoord { get; set; }
    public float RobotYCoord { get; set; }
    public float? CenterXCoord { get; set; }
    public float? CenterYCoord { get; set; }
    public float CameraAngle { get; set; }
    public DateTime TimeCaptured { get; set; }
    public int CameraUsed { get; set; }
    public string ImageStoredAt { get; set; }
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
public class ChildImage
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