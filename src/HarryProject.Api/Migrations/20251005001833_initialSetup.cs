using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HarryProject.Api.Migrations
{
    /// <inheritdoc />
    public partial class initialSetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "camera",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    serial_number = table.Column<string>(type: "TEXT", nullable: false),
                    camera_type = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_camera", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "planting_section",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false),
                    growth_density = table.Column<string>(type: "TEXT", nullable: false),
                    watering_level = table.Column<string>(type: "TEXT", nullable: false),
                    fertilized = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_planting_section", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "parent_image",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    robot_x_coord = table.Column<float>(type: "REAL", nullable: false),
                    robot_y_coord = table.Column<float>(type: "REAL", nullable: false),
                    center_x_coord = table.Column<float>(type: "REAL", nullable: true),
                    center_y_coord = table.Column<float>(type: "REAL", nullable: true),
                    camera_angle = table.Column<float>(type: "REAL", nullable: false),
                    time_captured = table.Column<DateTime>(type: "TEXT", nullable: false),
                    camera_used = table.Column<int>(type: "INTEGER", nullable: false),
                    image_stored_at = table.Column<string>(type: "TEXT", nullable: false),
                    height_of_camera = table.Column<float>(type: "REAL", nullable: true),
                    row_number = table.Column<int>(type: "INTEGER", nullable: true),
                    distance_in_row = table.Column<float>(type: "REAL", nullable: true),
                    section = table.Column<int>(type: "INTEGER", nullable: false),
                    natural_lighting = table.Column<bool>(type: "INTEGER", nullable: false),
                    artificial_lighting = table.Column<bool>(type: "INTEGER", nullable: false),
                    lighting_intensity_lumen = table.Column<float>(type: "REAL", nullable: true),
                    lighting_intensity_setting = table.Column<string>(type: "TEXT", nullable: true),
                    lighting_color_hex = table.Column<string>(type: "TEXT", maxLength: 7, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_parent_image", x => x.id);
                    table.ForeignKey(
                        name: "FK_parent_image_camera",
                        column: x => x.camera_used,
                        principalTable: "camera",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_parent_image_planting_section",
                        column: x => x.section,
                        principalTable: "planting_section",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "child_image",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    parent_image_id = table.Column<int>(type: "INTEGER", nullable: false),
                    plant_x_coord = table.Column<float>(type: "REAL", nullable: false),
                    plant_y_coord = table.Column<float>(type: "REAL", nullable: false),
                    img_x_cropped = table.Column<int>(type: "INTEGER", nullable: true),
                    img_y_cropped = table.Column<int>(type: "INTEGER", nullable: true),
                    img_cropped_length = table.Column<int>(type: "INTEGER", nullable: true),
                    img_cropped_width = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_child_image", x => x.id);
                    table.ForeignKey(
                        name: "FK_child_image_parent_image",
                        column: x => x.parent_image_id,
                        principalTable: "parent_image",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_child_image_parent_image_id",
                table: "child_image",
                column: "parent_image_id");

            migrationBuilder.CreateIndex(
                name: "IX_parent_image_camera_used",
                table: "parent_image",
                column: "camera_used");

            migrationBuilder.CreateIndex(
                name: "IX_parent_image_section",
                table: "parent_image",
                column: "section");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "child_image");

            migrationBuilder.DropTable(
                name: "parent_image");

            migrationBuilder.DropTable(
                name: "camera");

            migrationBuilder.DropTable(
                name: "planting_section");
        }
    }
}
