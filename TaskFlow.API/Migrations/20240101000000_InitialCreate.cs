using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskFlow.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SystemSettings",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false, defaultValue: 1),
                    ComplexitySimple = table.Column<double>(nullable: false, defaultValue: 1.0),
                    ComplexityMedium = table.Column<double>(nullable: false, defaultValue: 1.5),
                    ComplexityComplex = table.Column<double>(nullable: false, defaultValue: 2.0),
                    PriorityLow = table.Column<double>(nullable: false, defaultValue: 1.0),
                    PriorityMedium = table.Column<double>(nullable: false, defaultValue: 1.2),
                    PriorityHigh = table.Column<double>(nullable: false, defaultValue: 1.5),
                    PriorityCritical = table.Column<double>(nullable: false, defaultValue: 2.0),
                    WorkloadAvailableUpperLimit = table.Column<double>(nullable: false, defaultValue: 15.0),
                    WorkloadModerateUpperLimit = table.Column<double>(nullable: false, defaultValue: 25.0),
                    UpdatedAt = table.Column<DateTime>(nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_SystemSettings", x => x.Id));

            migrationBuilder.CreateTable(
                name: "Teams",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(maxLength: 100, nullable: false),
                    TeamLeaderId = table.Column<int>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    UpdatedAt = table.Column<DateTime>(nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_Teams", x => x.Id));

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(maxLength: 100, nullable: false),
                    Email = table.Column<string>(maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(nullable: false),
                    Role = table.Column<string>(nullable: false, defaultValue: "member"),
                    TeamId = table.Column<int>(nullable: true),
                    IsActive = table.Column<bool>(nullable: false, defaultValue: true),
                    PasswordResetCode = table.Column<string>(nullable: true),
                    PasswordResetCodeExpiry = table.Column<DateTime>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    UpdatedAt = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey("FK_Users_Teams_TeamId", x => x.TeamId,
                        "Teams", "Id", onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(maxLength: 200, nullable: false),
                    Description = table.Column<string>(maxLength: 1000, nullable: true),
                    Status = table.Column<string>(nullable: false, defaultValue: "new"),
                    Priority = table.Column<string>(nullable: false, defaultValue: "medium"),
                    Complexity = table.Column<string>(nullable: false, defaultValue: "medium"),
                    EstimatedEffort = table.Column<double>(nullable: false, defaultValue: 8.0),
                    Weight = table.Column<double>(nullable: false, defaultValue: 0.0),
                    StartDate = table.Column<DateTime>(nullable: false),
                    DueDate = table.Column<DateTime>(nullable: false),
                    IsAcknowledged = table.Column<bool>(nullable: false, defaultValue: false),
                    AssignedToId = table.Column<int>(nullable: true),
                    CreatedById = table.Column<int>(nullable: true),
                    TeamId = table.Column<int>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    UpdatedAt = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.Id);
                    table.ForeignKey("FK_Tasks_Users_AssignedToId", x => x.AssignedToId,
                        "Users", "Id", onDelete: ReferentialAction.SetNull);
                    table.ForeignKey("FK_Tasks_Users_CreatedById", x => x.CreatedById,
                        "Users", "Id", onDelete: ReferentialAction.SetNull);
                    table.ForeignKey("FK_Tasks_Teams_TeamId", x => x.TeamId,
                        "Teams", "Id", onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ChangeRequests",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    TaskId = table.Column<int>(nullable: false),
                    RequestedById = table.Column<int>(nullable: false),
                    RequestType = table.Column<string>(nullable: false),
                    Reason = table.Column<string>(maxLength: 500, nullable: false),
                    CurrentValue = table.Column<string>(maxLength: 500, nullable: false),
                    RequestedValue = table.Column<string>(maxLength: 500, nullable: false),
                    Status = table.Column<string>(nullable: false, defaultValue: "pending"),
                    ReviewedById = table.Column<int>(nullable: true),
                    ReviewedAt = table.Column<DateTime>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChangeRequests", x => x.Id);
                    table.ForeignKey("FK_ChangeRequests_Tasks_TaskId", x => x.TaskId,
                        "Tasks", "Id", onDelete: ReferentialAction.Cascade);
                    table.ForeignKey("FK_ChangeRequests_Users_RequestedById", x => x.RequestedById,
                        "Users", "Id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey("FK_ChangeRequests_Users_ReviewedById", x => x.ReviewedById,
                        "Users", "Id", onDelete: ReferentialAction.SetNull);
                });

            // Unique indexes
            migrationBuilder.CreateIndex("IX_Users_Email", "Users", "Email", unique: true);
            migrationBuilder.CreateIndex("IX_Teams_Name",  "Teams", "Name",  unique: true);
            migrationBuilder.CreateIndex("IX_Teams_TeamLeaderId", "Teams", "TeamLeaderId", unique: true);
            migrationBuilder.CreateIndex("IX_Users_TeamId",         "Users",          "TeamId");
            migrationBuilder.CreateIndex("IX_Tasks_AssignedToId",   "Tasks",          "AssignedToId");
            migrationBuilder.CreateIndex("IX_Tasks_CreatedById",    "Tasks",          "CreatedById");
            migrationBuilder.CreateIndex("IX_Tasks_TeamId",         "Tasks",          "TeamId");
            migrationBuilder.CreateIndex("IX_ChangeRequests_TaskId",        "ChangeRequests", "TaskId");
            migrationBuilder.CreateIndex("IX_ChangeRequests_RequestedById", "ChangeRequests", "RequestedById");
            migrationBuilder.CreateIndex("IX_ChangeRequests_ReviewedById",  "ChangeRequests", "ReviewedById");

            // FK for Teams.TeamLeaderId → Users.Id
            migrationBuilder.AddForeignKey("FK_Teams_Users_TeamLeaderId", "Teams",
                "TeamLeaderId", "Users", "Id", onDelete: ReferentialAction.SetNull);

            // ── Seed data ────────────────────────────────────────────────
            migrationBuilder.InsertData("SystemSettings", new[]
            {
                "Id","ComplexitySimple","ComplexityMedium","ComplexityComplex",
                "PriorityLow","PriorityMedium","PriorityHigh","PriorityCritical",
                "WorkloadAvailableUpperLimit","WorkloadModerateUpperLimit","UpdatedAt"
            }, new object[]
            {
                1, 1.0, 1.5, 2.0, 1.0, 1.2, 1.5, 2.0, 15.0, 25.0,
                new DateTime(2024,1,1,0,0,0,DateTimeKind.Utc)
            });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable("ChangeRequests");
            migrationBuilder.DropTable("Tasks");
            migrationBuilder.DropTable("Users");
            migrationBuilder.DropTable("Teams");
            migrationBuilder.DropTable("SystemSettings");
        }
    }
}
