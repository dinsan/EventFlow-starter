using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventFlow.Infrastructure.Persistence.Migrations;

[DbContext(typeof(EventFlowDbContext))]
[Migration("20261221141530_InitialPersistence")]
public sealed partial class InitialPersistence : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "tenants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_tenants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "webhook_endpoints",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                Destination = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: false),
                Description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                IsEnabled = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_webhook_endpoints", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "events",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                EventType = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Payload = table.Column<string>(type: "text", nullable: false),
                IdempotencyKey = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                AcceptedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_events", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "deliveries",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                EventId = table.Column<Guid>(type: "uuid", nullable: false),
                EndpointId = table.Column<Guid>(type: "uuid", nullable: false),
                Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                ScheduledAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                AttemptCount = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_deliveries", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_deliveries_TenantId_Status_ScheduledAt",
            table: "deliveries",
            columns: new[] { "TenantId", "Status", "ScheduledAt" });
        migrationBuilder.CreateIndex(
            name: "IX_deliveries_TenantId_EventId_EndpointId",
            table: "deliveries",
            columns: new[] { "TenantId", "EventId", "EndpointId" },
            unique: true);
        migrationBuilder.CreateIndex(
            name: "IX_events_TenantId_OccurredAt",
            table: "events",
            columns: new[] { "TenantId", "OccurredAt" });
        migrationBuilder.CreateIndex(
            name: "IX_events_TenantId_Status",
            table: "events",
            columns: new[] { "TenantId", "Status" });
        migrationBuilder.CreateIndex(
            name: "IX_events_TenantId_IdempotencyKey",
            table: "events",
            columns: new[] { "TenantId", "IdempotencyKey" },
            unique: true);
        migrationBuilder.CreateIndex(
            name: "IX_tenants_Name",
            table: "tenants",
            column: "Name",
            unique: true);
        migrationBuilder.CreateIndex(
            name: "IX_webhook_endpoints_TenantId_IsEnabled",
            table: "webhook_endpoints",
            columns: new[] { "TenantId", "IsEnabled" });
        migrationBuilder.CreateIndex(
            name: "IX_webhook_endpoints_TenantId_Id",
            table: "webhook_endpoints",
            columns: new[] { "TenantId", "Id" },
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "deliveries");
        migrationBuilder.DropTable(name: "events");
        migrationBuilder.DropTable(name: "webhook_endpoints");
        migrationBuilder.DropTable(name: "tenants");
    }
}
