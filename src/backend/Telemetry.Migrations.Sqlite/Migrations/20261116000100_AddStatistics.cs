using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Telemetry.Migrations.Sqlite.Migrations
{
    /// <inheritdoc />
    public partial class AddStatistics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "exec_timestamp_utc",
                table: "scripts",
                type: "TEXT",
                nullable: false,
                computedColumnSql: "datetime(substr(\"exec_timestamp\", 1, 19) || substr(\"exec_timestamp\", -6)) || substr(\"exec_timestamp\", 20, length(\"exec_timestamp\") - 25)",
                stored: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "timestamp_utc",
                table: "events",
                type: "TEXT",
                nullable: false,
                computedColumnSql: "datetime(substr(\"timestamp\", 1, 19) || substr(\"timestamp\", -6)) || substr(\"timestamp\", 20, length(\"timestamp\") - 25)",
                stored: false);

            migrationBuilder.CreateTable(
                name: "command_usage_daily",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    DateUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Username = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ExtensionId = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    CommandId = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    CommandName = table.Column<string>(type: "TEXT", maxLength: 250, nullable: false),
                    RevitVersion = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ExecutionCount = table.Column<long>(type: "INTEGER", nullable: false),
                    SuccessCount = table.Column<long>(type: "INTEGER", nullable: false),
                    ErrorCount = table.Column<long>(type: "INTEGER", nullable: false),
                    SystemExitCount = table.Column<long>(type: "INTEGER", nullable: false),
                    UnknownCount = table.Column<long>(type: "INTEGER", nullable: false),
                    LastExecutionUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_command_usage_daily", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "event_usage_daily",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    DateUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Username = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    EventType = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    RevitVersion = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    EventCount = table.Column<long>(type: "INTEGER", nullable: false),
                    CancelCount = table.Column<long>(type: "INTEGER", nullable: false),
                    LastEventUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_event_usage_daily", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "statistics_job_state",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    StatisticsType = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DateUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    StartedUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CompletedUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    AlgorithmVersion = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Error = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_statistics_job_state", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_scripts_exec_timestamp_utc",
                table: "scripts",
                column: "exec_timestamp_utc");

            migrationBuilder.CreateIndex(
                name: "IX_events_timestamp_utc",
                table: "events",
                column: "timestamp_utc");

            migrationBuilder.CreateIndex(
                name: "IX_command_usage_daily_CommandId",
                table: "command_usage_daily",
                column: "CommandId");

            migrationBuilder.CreateIndex(
                name: "IX_command_usage_daily_DateUtc",
                table: "command_usage_daily",
                column: "DateUtc");

            migrationBuilder.CreateIndex(
                name: "IX_command_usage_daily_DateUtc_Username_ExtensionId_CommandId_RevitVersion",
                table: "command_usage_daily",
                columns: new[] { "DateUtc", "Username", "ExtensionId", "CommandId", "RevitVersion" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_command_usage_daily_ExtensionId",
                table: "command_usage_daily",
                column: "ExtensionId");

            migrationBuilder.CreateIndex(
                name: "IX_command_usage_daily_RevitVersion",
                table: "command_usage_daily",
                column: "RevitVersion");

            migrationBuilder.CreateIndex(
                name: "IX_command_usage_daily_Username",
                table: "command_usage_daily",
                column: "Username");

            migrationBuilder.CreateIndex(
                name: "IX_event_usage_daily_DateUtc",
                table: "event_usage_daily",
                column: "DateUtc");

            migrationBuilder.CreateIndex(
                name: "IX_event_usage_daily_DateUtc_Username_EventType_RevitVersion",
                table: "event_usage_daily",
                columns: new[] { "DateUtc", "Username", "EventType", "RevitVersion" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_event_usage_daily_EventType",
                table: "event_usage_daily",
                column: "EventType");

            migrationBuilder.CreateIndex(
                name: "IX_event_usage_daily_RevitVersion",
                table: "event_usage_daily",
                column: "RevitVersion");

            migrationBuilder.CreateIndex(
                name: "IX_event_usage_daily_Username",
                table: "event_usage_daily",
                column: "Username");

            migrationBuilder.CreateIndex(
                name: "IX_statistics_job_state_DateUtc",
                table: "statistics_job_state",
                column: "DateUtc");

            migrationBuilder.CreateIndex(
                name: "IX_statistics_job_state_StatisticsType_DateUtc",
                table: "statistics_job_state",
                columns: new[] { "StatisticsType", "DateUtc" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "command_usage_daily");

            migrationBuilder.DropTable(
                name: "event_usage_daily");

            migrationBuilder.DropTable(
                name: "statistics_job_state");

            migrationBuilder.DropIndex(
                name: "IX_scripts_exec_timestamp_utc",
                table: "scripts");

            migrationBuilder.DropIndex(
                name: "IX_events_timestamp_utc",
                table: "events");

            migrationBuilder.DropColumn(
                name: "exec_timestamp_utc",
                table: "scripts");

            migrationBuilder.DropColumn(
                name: "timestamp_utc",
                table: "events");
        }
    }
}
