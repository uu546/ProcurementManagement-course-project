using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProcurementManagementWeb.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261210173147_AddColumnUserFullName : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "creator_full_name",
            schema: "procurement",
            table: "purchase_requests",
            type: "text",
            nullable: true,
            comment: "ФИО создателя заявки.");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "creator_full_name",
            schema: "procurement",
            table: "purchase_requests");
    }
}
