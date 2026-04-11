using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WellTrack.Services.Wellness.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Wellness");

            migrationBuilder.CreateTable(
                name: "Programs",
                schema: "Wellness",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    HRID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Programs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SessionAttendances",
                schema: "Wellness",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EmployeeName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsPresent = table.Column<bool>(type: "bit", nullable: false),
                    JoinTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LeaveTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionAttendances", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SessionResources",
                schema: "Wellness",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Url = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    UploadedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionResources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sessions",
                schema: "Wellness",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProgramID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CoachID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaxParticipants = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sessions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Activities",
                schema: "Wellness",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProgramID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    AssignedCoachID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AssignedCoachName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SessionID = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SessionTitle = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Activities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Activities_Programs_ProgramID",
                        column: x => x.ProgramID,
                        principalSchema: "Wellness",
                        principalTable: "Programs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "Wellness",
                table: "Programs",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Description", "EndDate", "HRID", "StartDate", "Status", "Title", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "A 12-week fitness challenge to improve overall health and wellness", new DateTime(2026, 6, 30, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Fitness Challenge 2026", null, null },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Monthly sessions focused on mental health and stress management", new DateTime(2026, 12, 31, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Mental Health Awareness", null, null }
                });

            migrationBuilder.InsertData(
                schema: "Wellness",
                table: "SessionAttendances",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "EmployeeID", "EmployeeName", "IsPresent", "JoinTime", "LeaveTime", "Notes", "SessionID", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("c1000000-0000-0000-0000-000000000001"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, new Guid("33333333-3333-3333-3333-333333333333"), "John Employee", true, new DateTime(2026, 3, 8, 7, 55, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 8, 8, 45, 0, 0, DateTimeKind.Utc), null, new Guid("a1000000-0000-0000-0000-000000000004"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1000000-0000-0000-0000-000000000002"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, new Guid("11111111-1111-1111-1111-111111111111"), "Sarah Williams", true, new DateTime(2026, 3, 8, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 8, 8, 45, 0, 0, DateTimeKind.Utc), null, new Guid("a1000000-0000-0000-0000-000000000004"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("c1000000-0000-0000-0000-000000000003"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, new Guid("33333333-3333-3333-3333-333333333333"), "John Employee", true, new DateTime(2026, 3, 5, 16, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 5, 17, 0, 0, 0, DateTimeKind.Utc), null, new Guid("a1000000-0000-0000-0000-000000000005"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null }
                });

            migrationBuilder.InsertData(
                schema: "Wellness",
                table: "SessionResources",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Description", "SessionID", "Title", "Type", "UpdatedAt", "UpdatedBy", "UploadedBy", "Url" },
                values: new object[,]
                {
                    { new Guid("d1000000-0000-0000-0000-000000000001"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "Complete HIIT workout reference guide", new Guid("a1000000-0000-0000-0000-000000000004"), "HIIT Workout Guide", "PDF", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, new Guid("44444444-4444-4444-4444-444444444444"), "https://example.com/hiit-guide.pdf" },
                    { new Guid("d1000000-0000-0000-0000-000000000002"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "5-minute warm-up before HIIT", new Guid("a1000000-0000-0000-0000-000000000004"), "Warm-up Routine Video", "Video", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, new Guid("44444444-4444-4444-4444-444444444444"), "https://example.com/warmup.mp4" },
                    { new Guid("d1000000-0000-0000-0000-000000000003"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "Daily sleep hygiene checklist", new Guid("a1000000-0000-0000-0000-000000000005"), "Sleep Hygiene Checklist", "PDF", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, new Guid("44444444-4444-4444-4444-444444444444"), "https://example.com/sleep-checklist.pdf" },
                    { new Guid("d1000000-0000-0000-0000-000000000004"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, "Guided relaxation for better sleep", new Guid("a1000000-0000-0000-0000-000000000005"), "Relaxation Audio", "Audio", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, new Guid("44444444-4444-4444-4444-444444444444"), "https://example.com/relaxation.mp3" }
                });

            migrationBuilder.InsertData(
                schema: "Wellness",
                table: "Sessions",
                columns: new[] { "Id", "CoachID", "CreatedAt", "CreatedBy", "Date", "Description", "Duration", "Location", "MaxParticipants", "ProgramID", "Status", "Title", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("a1000000-0000-0000-0000-000000000001"), new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 3, 16, 9, 0, 0, 0, DateTimeKind.Utc), "Start your day with energizing yoga and mindfulness practices.", 60, "Studio A", 20, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Scheduled", "Morning Yoga & Mindfulness", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("a1000000-0000-0000-0000-000000000002"), new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 3, 18, 14, 0, 0, 0, DateTimeKind.Utc), "Learn evidence-based techniques to manage workplace stress.", 90, "Conference Room B", 25, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Scheduled", "Stress Management Workshop", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("a1000000-0000-0000-0000-000000000003"), new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 3, 20, 11, 0, 0, 0, DateTimeKind.Utc), "Understand the basics of balanced nutrition for optimal performance.", 75, "Training Room 1", 30, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Scheduled", "Nutrition Fundamentals", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("a1000000-0000-0000-0000-000000000004"), new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 3, 8, 8, 0, 0, 0, DateTimeKind.Utc), "High-intensity interval training for cardiovascular health.", 45, "Gym Floor", 15, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Completed", "HIIT Cardio Blast", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("a1000000-0000-0000-0000-000000000005"), new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 3, 5, 16, 0, 0, 0, DateTimeKind.Utc), "Improve sleep quality and recovery strategies.", 60, "Wellness Center", 20, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Completed", "Sleep Hygiene & Recovery", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null },
                    { new Guid("a1000000-0000-0000-0000-000000000006"), new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 3, 22, 10, 0, 0, 0, DateTimeKind.Utc), "Group wellness challenge to build team cohesion.", 120, "Main Hall", 50, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Scheduled", "Team Wellness Challenge", new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), null }
                });

            migrationBuilder.InsertData(
                schema: "Wellness",
                table: "Activities",
                columns: new[] { "Id", "AssignedCoachID", "AssignedCoachName", "CreatedAt", "CreatedBy", "Date", "Description", "Duration", "ProgramID", "SessionID", "SessionTitle", "Status", "Title", "Type", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("66666666-6666-6666-6666-666666666666"), null, null, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 4, 5, 7, 0, 0, 0, DateTimeKind.Utc), "", 60, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), null, null, 1, "Morning Yoga Session", "Yoga", null, null },
                    { new Guid("77777777-7777-7777-7777-777777777777"), null, null, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 4, 10, 6, 30, 0, 0, DateTimeKind.Utc), "", 45, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), null, null, 1, "Team Running Challenge", "Running", null, null },
                    { new Guid("88888888-8888-8888-8888-888888888888"), null, null, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, new DateTime(2026, 4, 15, 14, 0, 0, 0, DateTimeKind.Utc), "", 90, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), null, null, 1, "Mindfulness Workshop", "Workshop", null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Activities_ProgramID",
                schema: "Wellness",
                table: "Activities",
                column: "ProgramID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Activities",
                schema: "Wellness");

            migrationBuilder.DropTable(
                name: "SessionAttendances",
                schema: "Wellness");

            migrationBuilder.DropTable(
                name: "SessionResources",
                schema: "Wellness");

            migrationBuilder.DropTable(
                name: "Sessions",
                schema: "Wellness");

            migrationBuilder.DropTable(
                name: "Programs",
                schema: "Wellness");
        }
    }
}
