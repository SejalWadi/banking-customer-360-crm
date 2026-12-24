using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ServiceRequestCommunication.Api.Migrations;

/// <inheritdoc />
public partial class _20261224092346_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ServiceRequests",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RequestNumber = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AccountId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                RequestType = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                RequestedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                ApprovedBy = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                ApprovalNotes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServiceRequests", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CommunicationLogs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Channel = table.Column<int>(type: "int", nullable: false),
                Direction = table.Column<int>(type: "int", nullable: false),
                Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Summary = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                ReferenceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                OccurredAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommunicationLogs", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommunicationLogs_ServiceRequests_ReferenceId",
                    column: x => x.ReferenceId,
                    principalTable: "ServiceRequests",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.InsertData(
            table: "ServiceRequests",
            columns: new[] { "Id", "AccountId", "ApprovalNotes", "ApprovedBy", "CreatedAt", "CustomerId", "RequestNumber", "RequestType", "RequestedBy", "Status", "UpdatedAt" },
            values: new object[,]
            {
                { new Guid("2ce1116b-c1f0-4dd2-a9a8-40e9269787dd"), new Guid("2aa9a276-e8c9-4649-b62d-af90ed931f63"), "Verified supporting information.", "supervisor-1", new DateTimeOffset(new DateTime(2025, 2, 2, 10, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("4e6bcf68-16c8-4fb9-9187-d8ae9ea99486"), "SR-20250202-0002", 4, "customer-agent-1", 1, new DateTimeOffset(new DateTime(2025, 2, 2, 13, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) },
                { new Guid("c5bd7606-bf97-4b79-99d5-3eb2480af14f"), new Guid("e61edb6e-d1bb-42a8-9777-744b25bc5f32"), null, null, new DateTimeOffset(new DateTime(2025, 1, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("d785ce2a-e680-43bb-8434-539c2235f120"), "SR-20250115-0001", 0, "demo", 0, new DateTimeOffset(new DateTime(2025, 1, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)) }
            });

        migrationBuilder.InsertData(
            table: "CommunicationLogs",
            columns: new[] { "Id", "Channel", "CustomerId", "Direction", "OccurredAt", "ReferenceId", "Subject", "Summary" },
            values: new object[,]
            {
                { new Guid("59a79d91-e632-45af-b2e1-5352f412138d"), 1, new Guid("d785ce2a-e680-43bb-8434-539c2235f120"), 1, new DateTimeOffset(new DateTime(2025, 1, 15, 9, 1, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("c5bd7606-bf97-4b79-99d5-3eb2480af14f"), "Service request received", "We received your cheque book request and it is pending approval." },
                { new Guid("99b22cf4-8e61-4545-99d9-ea9231d2f41e"), 0, new Guid("d785ce2a-e680-43bb-8434-539c2235f120"), 0, new DateTimeOffset(new DateTime(2025, 1, 15, 8, 55, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("c5bd7606-bf97-4b79-99d5-3eb2480af14f"), "Cheque book request", "Customer requested a cheque book through online banking." },
                { new Guid("e11c640d-6112-4c14-a5ba-39020acfc14c"), 2, new Guid("4e6bcf68-16c8-4fb9-9187-d8ae9ea99486"), 0, new DateTimeOffset(new DateTime(2025, 2, 2, 9, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("2ce1116b-c1f0-4dd2-a9a8-40e9269787dd"), "Limit increase follow-up", "Customer called to request a limit increase on the current account." }
            });

        migrationBuilder.CreateIndex(
            name: "IX_CommunicationLogs_ReferenceId",
            table: "CommunicationLogs",
            column: "ReferenceId");

        migrationBuilder.CreateIndex(
            name: "IX_ServiceRequests_RequestNumber",
            table: "ServiceRequests",
            column: "RequestNumber",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CommunicationLogs");

        migrationBuilder.DropTable(
            name: "ServiceRequests");
    }
}
