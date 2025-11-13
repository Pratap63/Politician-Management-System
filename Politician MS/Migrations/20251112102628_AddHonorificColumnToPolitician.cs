using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Politician_MS.Migrations
{
    /// <inheritdoc />
    public partial class AddHonorificColumnToPolitician : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "DateOfBirth",
                table: "Politicians",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Honorific",
                table: "Politicians");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "DateOfBirth",
                table: "Politicians",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");
        }
    }
}
