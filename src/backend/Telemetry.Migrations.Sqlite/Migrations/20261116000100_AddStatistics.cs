using Microsoft.EntityFrameworkCore.Migrations;
#nullable disable
namespace Telemetry.Migrations.Sqlite.Migrations;
public partial class AddStatistics : Migration
{
    protected override void Up(MigrationBuilder m)
    {
        m.CreateTable(name: "command_usage_daily", columns: t => new { Id = t.Column<Guid>(nullable: false), DateUtc = t.Column<DateTime>(nullable: false), Username = t.Column<string>(maxLength: 100, nullable: false), ExtensionId = t.Column<string>(maxLength: 250, nullable: false), CommandId = t.Column<string>(maxLength: 500, nullable: false), CommandName = t.Column<string>(maxLength: 250, nullable: false), RevitVersion = t.Column<string>(maxLength: 100, nullable: false), ExecutionCount = t.Column<long>(nullable: false), SuccessCount = t.Column<long>(nullable: false), ErrorCount = t.Column<long>(nullable: false), SystemExitCount = t.Column<long>(nullable: false), UnknownCount = t.Column<long>(nullable: false), LastExecutionUtc = t.Column<DateTime>(nullable: false) }, constraints: t => t.PrimaryKey("PK_command_usage_daily", x => x.Id));
        m.CreateTable(name: "event_usage_daily", columns: t => new { Id = t.Column<Guid>(nullable: false), DateUtc = t.Column<DateTime>(nullable: false), Username = t.Column<string>(maxLength: 100, nullable: false), EventType = t.Column<string>(maxLength: 100, nullable: false), RevitVersion = t.Column<string>(maxLength: 100, nullable: false), EventCount = t.Column<long>(nullable: false), CancelCount = t.Column<long>(nullable: false), LastEventUtc = t.Column<DateTime>(nullable: false) }, constraints: t => t.PrimaryKey("PK_event_usage_daily", x => x.Id));
        m.CreateTable(name: "statistics_job_state", columns: t => new { Id = t.Column<Guid>(nullable: false), StatisticsType = t.Column<string>(maxLength: 100, nullable: false), DateUtc = t.Column<DateTime>(nullable: false), Status = t.Column<string>(maxLength: 50, nullable: false), StartedUtc = t.Column<DateTime>(nullable: false), CompletedUtc = t.Column<DateTime>(nullable: true), AlgorithmVersion = t.Column<string>(maxLength: 50, nullable: false), Error = t.Column<string>(maxLength: 4000, nullable: true) }, constraints: t => t.PrimaryKey("PK_statistics_job_state", x => x.Id));
        Indexes(m);
    }
    protected override void Down(MigrationBuilder m) { m.DropTable("statistics_job_state"); m.DropTable("event_usage_daily"); m.DropTable("command_usage_daily"); }
    private static void Indexes(MigrationBuilder m)
    {
        m.CreateIndex(name: "IX_command_usage_daily_business_key", table: "command_usage_daily", columns: new[] { "DateUtc", "Username", "ExtensionId", "CommandId", "RevitVersion" }, unique: true);
        m.CreateIndex(name: "IX_event_usage_daily_business_key", table: "event_usage_daily", columns: new[] { "DateUtc", "Username", "EventType", "RevitVersion" }, unique: true);
        m.CreateIndex(name: "IX_statistics_job_state_business_key", table: "statistics_job_state", columns: new[] { "StatisticsType", "DateUtc" }, unique: true);
        m.CreateIndex(name: "IX_command_usage_daily_date", table: "command_usage_daily", column: "DateUtc"); m.CreateIndex(name: "IX_event_usage_daily_date", table: "event_usage_daily", column: "DateUtc"); m.CreateIndex(name: "IX_statistics_job_state_date", table: "statistics_job_state", column: "DateUtc");
    }
}
