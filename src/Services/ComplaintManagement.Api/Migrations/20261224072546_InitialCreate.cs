using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ComplaintManagement.Api.Migrations;

/// <inheritdoc />
public partial class _20261224072546_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Complaints",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TicketNumber = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                Priority = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                AssignedTo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                SlaDueAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                EscalatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Complaints", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AuditLogs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ComplaintId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                ChangedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                ChangedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuditLogs", x => x.Id);
                table.ForeignKey(
                    name: "FK_AuditLogs_Complaints_ComplaintId",
                    column: x => x.ComplaintId,
                    principalTable: "Complaints",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Complaints",
            columns: new[] { "Id", "AssignedTo", "Category", "CreatedAt", "CustomerId", "Description", "EscalatedAt", "Priority", "SlaDueAt", "Status", "Subject", "TicketNumber", "UpdatedAt" },
            values: new object[,]
            {
                { new Guid("5efbb9c8-ae09-4795-976d-d9da3c01fa12"), "Support Team B", "Account access", new DateTimeOffset(new DateTime(2026, 12, 23, 18, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("4e6bcf68-16c8-4fb9-9187-d8ae9ea99486"), "Customer is unable to sign in after a password reset and needs assistance.", null, 2, new DateTimeOffset(new DateTime(2026, 12, 24, 18, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1, "Unable to access online banking", "CMP-20261224-0002", new DateTimeOffset(new DateTime(2026, 12, 24, 8, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { new Guid("68f09e15-5305-47ed-b51b-a09c9094bf41"), "Support Team A", "Card services", new DateTimeOffset(new DateTime(2026, 12, 22, 18, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("d785ce2a-e680-43bb-8434-539c2235f120"), "Customer reports an unrecognized card payment and requests an investigation.", null, 2, new DateTimeOffset(new DateTime(2026, 12, 23, 18, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 0, "Card payment dispute", "CMP-20261220-0001", new DateTimeOffset(new DateTime(2026, 12, 22, 18, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
            });

        migrationBuilder.CreateIndex(
            name: "IX_AuditLogs_ComplaintId",
            table: "AuditLogs",
            column: "ComplaintId");

        migrationBuilder.CreateIndex(
            name: "IX_Complaints_TicketNumber",
            table: "Complaints",
            column: "TicketNumber",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AuditLogs");

        migrationBuilder.DropTable(
            name: "Complaints");
    }
}
