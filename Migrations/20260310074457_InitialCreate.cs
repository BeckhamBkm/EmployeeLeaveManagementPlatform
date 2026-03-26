using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmployeeLeaveManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsManager = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LeaveTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DefaultDays = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LeaveRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReviewedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    ReviewedById = table.Column<int>(type: "int", nullable: false),
                    LeaveTypeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeaveRequests_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LeaveRequests_Employees_ReviewedById",
                        column: x => x.ReviewedById,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LeaveRequests_LeaveTypes_LeaveTypeId",
                        column: x => x.LeaveTypeId,
                        principalTable: "LeaveTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreatedDate", "Department", "Email", "FullName", "IsManager" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), "Finance", "JoaoCancelo@outlook.co.za", "Cancelo", false },
                    { 2, new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), "Human Resources", "OratileM@outlook.co.za", "Oratile", false },
                    { 3, new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), "Information Technology", "TumeloL@outlook.co.za", "Tumelo", false },
                    { 4, new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), "Marketing", "LeratoT@outlook.co.za", "Lerato", false },
                    { 5, new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), "Human Resources", "BokangModise@outlook.co.za", "Bokang", true }
                });

            migrationBuilder.InsertData(
                table: "LeaveTypes",
                columns: new[] { "Id", "DefaultDays", "Name" },
                values: new object[,]
                {
                    { 1, 21, "Annual" },
                    { 2, 30, "Sick" },
                    { 3, 3, "Family Responsibilty" }
                });

            migrationBuilder.InsertData(
                table: "LeaveRequests",
                columns: new[] { "Id", "CreatedDate", "EmployeeId", "EndDate", "LeaveTypeId", "Reason", "ReviewedById", "ReviewedDate", "StartDate", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), 1, new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), 1, "Vaccation", 5, new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), 2 },
                    { 2, new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), 3, new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), 2, "Sickness", 5, new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), 1 },
                    { 3, new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), 1, new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), 3, "Paternity", 5, new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), new DateTime(2026, 3, 10, 7, 32, 57, 282, DateTimeKind.Utc).AddTicks(4271), 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Email",
                table: "Employees",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_FullName",
                table: "Employees",
                column: "FullName");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_EmployeeId",
                table: "LeaveRequests",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_LeaveTypeId",
                table: "LeaveRequests",
                column: "LeaveTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_ReviewedById",
                table: "LeaveRequests",
                column: "ReviewedById");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeaveRequests");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "LeaveTypes");
        }
    }
}
