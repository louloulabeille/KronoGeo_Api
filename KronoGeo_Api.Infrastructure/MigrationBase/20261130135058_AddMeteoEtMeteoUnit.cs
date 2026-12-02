using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace KronoGeo_Api.Infrastructure.MigrationBase
{
    /// <inheritdoc />
    public partial class AddMeteoEtMeteoUnit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Meteo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TimeOffset = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Temperature_2m = table.Column<float>(type: "real", nullable: true),
                    Relative_humidity_2m = table.Column<int>(type: "integer", nullable: true),
                    Dew_point_2m = table.Column<float>(type: "real", nullable: true),
                    Apparent_temperature = table.Column<float>(type: "real", nullable: true),
                    Wind_speed_10m = table.Column<float>(type: "real", nullable: true),
                    Precipitation = table.Column<float>(type: "real", nullable: true),
                    Surface_pressure = table.Column<float>(type: "real", nullable: true),
                    Weather_code = table.Column<int>(type: "integer", nullable: true),
                    LocalisationGroupId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Meteo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Meteo_LocalisationGroup_LocalisationGroupId",
                        column: x => x.LocalisationGroupId,
                        principalTable: "LocalisationGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MeteoUnit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Temperature_2m = table.Column<string>(type: "text", nullable: false),
                    Relative_humidity_2m = table.Column<string>(type: "text", nullable: false),
                    Dew_point_2m = table.Column<string>(type: "text", nullable: false),
                    Apparent_temperature = table.Column<string>(type: "text", nullable: false),
                    Wind_speed_10m = table.Column<string>(type: "text", nullable: false),
                    Precipitation = table.Column<string>(type: "text", nullable: false),
                    Surface_pressure = table.Column<string>(type: "text", nullable: false),
                    MeteoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeteoUnit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeteoUnit_Meteo_MeteoId",
                        column: x => x.MeteoId,
                        principalTable: "Meteo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Meteo_LocalisationGroupId",
                table: "Meteo",
                column: "LocalisationGroupId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MeteoUnit_MeteoId",
                table: "MeteoUnit",
                column: "MeteoId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MeteoUnit");

            migrationBuilder.DropTable(
                name: "Meteo");
        }
    }
}
