using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WellTrack.Modules.Reporting.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Reporting");

            migrationBuilder.CreateTable(
                name: "Reports",
                schema: "Reporting",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Metrics = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    GeneratedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GeneratedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reports", x => x.Id);
                });

            migrationBuilder.InsertData(
                schema: "Reporting",
                table: "Reports",
                columns: new[] { "Id", "CreatedAt", "GeneratedBy", "GeneratedDate", "Metrics", "Scope", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("f1000000-0000-0000-0000-000000000001"), new DateTime(2026, 3, 17, 6, 56, 19, 579, DateTimeKind.Utc).AddTicks(6625), new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2026, 3, 1, 10, 0, 0, 0, DateTimeKind.Utc), "ParticipationRate: 85%, AvgScore: 7.5", "Monthly Wellness", null },
                    { new Guid("f1000000-0000-0000-0000-000000000002"), new DateTime(2026, 3, 17, 6, 56, 19, 579, DateTimeKind.Utc).AddTicks(8978), new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2026, 3, 15, 15, 30, 0, 0, DateTimeKind.Utc), "MostActive: Yoga, LeastActive: Stretching", "Activity Engagement", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reports",
                schema: "Reporting");
        }
    }
}
