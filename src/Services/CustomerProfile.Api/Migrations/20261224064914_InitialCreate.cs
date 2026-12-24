using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CustomerProfile.Api.Migrations;

/// <inheritdoc />
public partial class _20261224064914_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Email = table.Column<string>(type: "nvarchar(320)", maxLength: 320, nullable: false),
                Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                KycStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Segment = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                RelationshipHealthScore = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Customers", x => x.Id);
            });

        migrationBuilder.InsertData(
            table: "Customers",
            columns: new[] { "Id", "CreatedAt", "Email", "FullName", "KycStatus", "Phone", "RelationshipHealthScore", "Segment" },
            values: new object[,]
            {
                { new Guid("4e6bcf68-16c8-4fb9-9187-d8ae9ea99486"), new DateTimeOffset(new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "morgan.lee@example.com", "Morgan Lee", "Pending", "+1-555-0102", 68, "Standard" },
                { new Guid("d785ce2a-e680-43bb-8434-539c2235f120"), new DateTimeOffset(new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "avery.johnson@example.com", "Avery Johnson", "Verified", "+1-555-0101", 92, "Premium" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Customers_Email",
            table: "Customers",
            column: "Email",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Customers");
    }
}
