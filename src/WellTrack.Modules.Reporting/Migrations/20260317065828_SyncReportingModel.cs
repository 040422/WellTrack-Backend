using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WellTrack.Modules.Reporting.Migrations
{
    /// <inheritdoc />
    public partial class SyncReportingModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Reporting",
                table: "Reports",
                keyColumn: "Id",
                keyValue: new Guid("f1000000-0000-0000-0000-000000000001"),
                column: "CreatedAt",
                value: new DateTime(2026, 3, 17, 6, 58, 28, 60, DateTimeKind.Utc).AddTicks(2798));

            migrationBuilder.UpdateData(
                schema: "Reporting",
                table: "Reports",
                keyColumn: "Id",
                keyValue: new Guid("f1000000-0000-0000-0000-000000000002"),
                column: "CreatedAt",
                value: new DateTime(2026, 3, 17, 6, 58, 28, 60, DateTimeKind.Utc).AddTicks(3882));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Reporting",
                table: "Reports",
                keyColumn: "Id",
                keyValue: new Guid("f1000000-0000-0000-0000-000000000001"),
                column: "CreatedAt",
                value: new DateTime(2026, 3, 17, 6, 56, 19, 579, DateTimeKind.Utc).AddTicks(6625));

            migrationBuilder.UpdateData(
                schema: "Reporting",
                table: "Reports",
                keyColumn: "Id",
                keyValue: new Guid("f1000000-0000-0000-0000-000000000002"),
                column: "CreatedAt",
                value: new DateTime(2026, 3, 17, 6, 56, 19, 579, DateTimeKind.Utc).AddTicks(8978));
        }
    }
}
