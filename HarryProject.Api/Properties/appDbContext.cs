using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Camera> Cameras { get; set; }
    public DbSet<PlantingSection> PlantingSections { get; set; }
    public DbSet<ParentImage> ParentImages { get; set; }
    public DbSet<ChildImage> ChildImages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Camera>(entity =>
        {
            entity.ToTable("camera");
            entity.HasKey(e => e.Id).HasName("PK_camera");
            entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(e => e.SerialNumber).HasColumnName("serial_number").IsRequired();
            entity.Property(e => e.CameraType).HasColumnName("camera_type").IsRequired();
        });

        modelBuilder.Entity<PlantingSection>(entity =>
        {
            entity.ToTable("planting_section");
            entity.HasKey(e => e.Id).HasName("PK_planting_section");
            entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedNever(); // Not auto-increment
            entity.Property(e => e.GrowthDensity).HasColumnName("growth_density").IsRequired()
                .HasConversion<string>(); // Store enum as string
            entity.Property(e => e.WateringLevel).HasColumnName("watering_level").IsRequired()
                .HasConversion<string>(); // Store enum as string
            entity.Property(e => e.Fertilized).HasColumnName("fertilized").IsRequired();
        });

        modelBuilder.Entity<ParentImage>(entity =>
        {
            entity.ToTable("parent_image");
            entity.HasKey(e => e.Id).HasName("PK_parent_image");
            entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(e => e.RobotXCoord).HasColumnName("robot_x_coord").IsRequired();
            entity.Property(e => e.RobotYCoord).HasColumnName("robot_y_coord").IsRequired();
            entity.Property(e => e.CenterXCoord).HasColumnName("center_x_coord");
            entity.Property(e => e.CenterYCoord).HasColumnName("center_y_coord");
            entity.Property(e => e.CameraAngle).HasColumnName("camera_angle").IsRequired();
            entity.Property(e => e.TimeCaptured).HasColumnName("time_captured").IsRequired();
            entity.Property(e => e.CameraUsed).HasColumnName("camera_used").IsRequired();
            entity.Property(e => e.ImageStoredAt).HasColumnName("image_stored_at").IsRequired();
            entity.Property(e => e.HeightOfCamera).HasColumnName("height_of_camera");
            entity.Property(e => e.RowNumber).HasColumnName("row_number");
            entity.Property(e => e.DistanceInRow).HasColumnName("distance_in_row");
            entity.Property(e => e.Section).HasColumnName("section").IsRequired();
            entity.Property(e => e.NaturalLighting).HasColumnName("natural_lighting").IsRequired();
            entity.Property(e => e.ArtificialLighting).HasColumnName("artificial_lighting").IsRequired();
            entity.Property(e => e.LightingIntensityLumen).HasColumnName("lighting_intensity_lumen");
            entity.Property(e => e.LightingIntensitySetting).HasColumnName("lighting_intensity_setting");
            entity.Property(e => e.LightingColorHex).HasColumnName("lighting_color_hex").HasMaxLength(7);

            entity.HasOne<Camera>()
                  .WithMany()
                  .HasForeignKey(e => e.CameraUsed)
                  .HasConstraintName("FK_parent_image_camera")
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<PlantingSection>()
                  .WithMany()
                  .HasForeignKey(e => e.Section)
                  .HasConstraintName("FK_parent_image_planting_section")
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ChildImage>(entity =>
        {
            entity.ToTable("child_image");
            entity.HasKey(e => e.Id).HasName("PK_child_image");
            entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(e => e.ParentImageId).HasColumnName("parent_image_id").IsRequired();
            entity.Property(e => e.PlantXCoord).HasColumnName("plant_x_coord").IsRequired();
            entity.Property(e => e.PlantYCoord).HasColumnName("plant_y_coord").IsRequired();
            entity.Property(e => e.ImgXCropped).HasColumnName("img_x_cropped");
            entity.Property(e => e.ImgYCropped).HasColumnName("img_y_cropped");
            entity.Property(e => e.ImgCroppedLength).HasColumnName("img_cropped_length");
            entity.Property(e => e.ImgCroppedWidth).HasColumnName("img_cropped_width");

            entity.HasOne<ParentImage>()
                  .WithMany()
                  .HasForeignKey(e => e.ParentImageId)
                  .HasConstraintName("FK_child_image_parent_image")
                  .OnDelete(DeleteBehavior.Cascade);
        });

        base.OnModelCreating(modelBuilder);
    }
}