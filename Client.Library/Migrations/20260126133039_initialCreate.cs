using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Client.Library.Migrations
{
    /// <inheritdoc />
    public partial class initialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegisteredOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "ClientName", "CreatedBy", "DateCreated", "DateModified", "ModifiedBy", "RegisteredOn", "location" },
                values: new object[,]
                {
                    { 1, "William Walkon", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2025, 6, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Tableview" },
                    { 2, "Steve Skiena", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2023, 6, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Pretoria" },
                    { 3, "Adnan Aziz", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 8, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Middleburg" },
                    { 4, "George Heineman", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2022, 6, 20, 9, 15, 0, 0, DateTimeKind.Unspecified), "Polokwane" },
                    { 5, "Eric Matthes", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 6, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Cape Town" },
                    { 6, "Joshua Bloch", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 1, 21, 9, 15, 0, 0, DateTimeKind.Unspecified), "Polokwane" },
                    { 7, "Brian W. Kernighan", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 9, 16, 9, 15, 0, 0, DateTimeKind.Unspecified), "Cape Town" },
                    { 8, "Gary Donahue", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 6, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Pretoria" },
                    { 9, "Rich Seifert and James Edwards", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 8, 16, 9, 15, 0, 0, DateTimeKind.Unspecified), "Johannesburg" },
                    { 10, "Marijn Haverbeke", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 5, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Pretoria" },
                    { 11, "James F Kurose and Keith W Ross", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 6, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Johannesburg" },
                    { 12, "Gary Donahue", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 5, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Tableview" },
                    { 13, "Brian W. Kernighan, Dennis M", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2023, 3, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Pretoria" },
                    { 14, "Kathy Sierra and Bert Bates", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 6, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "tableview" },
                    { 15, "Forouzan", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2025, 10, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Pretoria" },
                    { 16, "Paul Barry", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 6, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Pretoria" },
                    { 17, "Paul Donald E. Knuth", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 6, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Johannesburg" },
                    { 18, "James F Kurose", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2025, 10, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Pretoria" },
                    { 19, "James Edwards", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2026, 1, 9, 9, 15, 0, 0, DateTimeKind.Unspecified), "Middleburg" },
                    { 20, "Marijn Haverbeke", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 6, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Pretoria" },
                    { 21, "Alan Dennis", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 11, 20, 9, 15, 0, 0, DateTimeKind.Unspecified), "Middleburg" },
                    { 22, "Kathy Sierra", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 6, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Johannesburg" },
                    { 23, "Dennis M. Ritchie", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2023, 3, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Cape Town" },
                    { 24, "Donald E. Knuth", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2024, 6, 11, 9, 15, 0, 0, DateTimeKind.Unspecified), "Pretoria" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
