using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace L3C4WebApi.Migrations
{
    /// <inheritdoc />
    public partial class RolesSeeded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { new Guid("644d3766-eba8-4a67-8ba5-86c17a4eb789"), "d1178110-688e-43ab-9d3f-dacb347ce966", "Student", "STUDENT" },
                    { new Guid("65411cd3-a733-49f3-8c26-cd9d36dfd8b8"), "1cdad58c-495e-4032-9dbe-f90c15b52fe3", "Admin", "ADMIN" },
                    { new Guid("e3288216-5d43-46fd-838c-06282105cc4a"), "f9283c1c-ebb0-4102-9e91-31293e55267b", "Staff", "STAFF" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("644d3766-eba8-4a67-8ba5-86c17a4eb789"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("65411cd3-a733-49f3-8c26-cd9d36dfd8b8"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("e3288216-5d43-46fd-838c-06282105cc4a"));
        }
    }
}
