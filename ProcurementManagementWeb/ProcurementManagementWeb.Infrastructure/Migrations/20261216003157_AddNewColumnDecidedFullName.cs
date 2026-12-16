using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProcurementManagementWeb.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261216003157_AddNewColumnDecidedFullName : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "decided_full_name",
            schema: "procurement",
            table: "purchase_requests",
            type: "text",
            nullable: true,
            comment: "ФИО менеджера, принявшего решение.");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "decided_full_name",
            schema: "procurement",
            table: "purchase_requests");
    }
}
