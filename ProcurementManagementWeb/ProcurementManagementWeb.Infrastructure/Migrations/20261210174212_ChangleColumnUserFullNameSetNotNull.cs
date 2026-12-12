using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProcurementManagementWeb.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261210174212_ChangleColumnUserFullNameSetNotNull : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "creator_full_name",
            schema: "procurement",
            table: "purchase_requests",
            type: "text",
            nullable: false,
            defaultValue: "",
            comment: "ФИО создателя заявки.",
            oldClrType: typeof(string),
            oldType: "text",
            oldNullable: true,
            oldComment: "ФИО создателя заявки.");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "creator_full_name",
            schema: "procurement",
            table: "purchase_requests",
            type: "text",
            nullable: true,
            comment: "ФИО создателя заявки.",
            oldClrType: typeof(string),
            oldType: "text",
            oldComment: "ФИО создателя заявки.");
    }
}
