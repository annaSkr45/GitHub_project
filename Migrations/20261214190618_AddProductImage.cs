using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductManagement.API.Migrations;

/// <inheritdoc />
public partial class _20261214190618_AddProductImage : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ImageFileName",
            table: "Products",
            type: "nvarchar(max)",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ImageFileName",
            table: "Products");
    }
}
