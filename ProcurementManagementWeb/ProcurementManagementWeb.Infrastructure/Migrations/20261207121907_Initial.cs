using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ProcurementManagementWeb.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261207121907_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "identity");

        migrationBuilder.EnsureSchema(
            name: "catalog");

        migrationBuilder.EnsureSchema(
            name: "procurement");

        migrationBuilder.CreateTable(
            name: "AspNetRoles",
            schema: "identity",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "departments",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false, comment: "PK.")
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "Код отдела. Неизменяемый, по нему связывается история закупок для ML."),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false, comment: "Наименование отдела.")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_departments", x => x.id);
            },
            comment: "Таблица отделов.");

        migrationBuilder.CreateTable(
            name: "products",
            schema: "catalog",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false, comment: "PK.")
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "Код товара. Неизменяемый, по нему связывается история закупок для ML."),
                name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false, comment: "Наименование товара."),
                price = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "Текущая цена товара в рублях."),
                image_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, comment: "Относительный URL изображения товара. Null, если изображения нет.")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_products", x => x.id);
            },
            comment: "Таблица товаров.");

        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            schema: "identity",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                RoleId = table.Column<int>(type: "integer", nullable: false),
                ClaimType = table.Column<string>(type: "text", nullable: true),
                ClaimValue = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalSchema: "identity",
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            schema: "identity",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "Имя пользователя."),
                LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, comment: "Фамилия пользователя."),
                DepartmentId = table.Column<int>(type: "integer", nullable: false, comment: "Id отдела к которому относится пользователь."),
                RefreshToken = table.Column<string>(type: "text", nullable: true, comment: "Токен обновления, для получения нового AccessToken."),
                RefreshTokenExpiryTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Время истечения токена обновления."),
                UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: true),
                SecurityStamp = table.Column<string>(type: "text", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                PhoneNumber = table.Column<string>(type: "text", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUsers_departments_DepartmentId",
                    column: x => x.DepartmentId,
                    principalSchema: "catalog",
                    principalTable: "departments",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            },
            comment: "Таблица пользователей системы.");

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            schema: "identity",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserId = table.Column<int>(type: "integer", nullable: false),
                ClaimType = table.Column<string>(type: "text", nullable: true),
                ClaimValue = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalSchema: "identity",
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            schema: "identity",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "text", nullable: false),
                ProviderKey = table.Column<string>(type: "text", nullable: false),
                ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                UserId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalSchema: "identity",
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            schema: "identity",
            columns: table => new
            {
                UserId = table.Column<int>(type: "integer", nullable: false),
                RoleId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalSchema: "identity",
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalSchema: "identity",
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            schema: "identity",
            columns: table => new
            {
                UserId = table.Column<int>(type: "integer", nullable: false),
                LoginProvider = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Value = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalSchema: "identity",
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "purchase_requests",
            schema: "procurement",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false, comment: "PK.")
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                creator_department_id = table.Column<int>(type: "integer", nullable: false, comment: "Id отдела создателя заявки. Определяет маршрут согласования."),
                created_by = table.Column<int>(type: "integer", nullable: false, comment: "Id пользователя-создателя."),
                status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, comment: "Статус согласования заявки."),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()", comment: "Дата и время создания заявки."),
                decided_by = table.Column<int>(type: "integer", nullable: true, comment: "Id менеджера, принявшего решение. Null, пока заявка не рассмотрена."),
                decided_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true, comment: "Дата и время решения по заявке."),
                decision_comment = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true, comment: "Комментарий менеджера при отклонении. Null при согласовании.")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_purchase_requests", x => x.id);
                table.ForeignKey(
                    name: "FK_purchase_requests_AspNetUsers_created_by",
                    column: x => x.created_by,
                    principalSchema: "identity",
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_purchase_requests_AspNetUsers_decided_by",
                    column: x => x.decided_by,
                    principalSchema: "identity",
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_purchase_requests_departments_creator_department_id",
                    column: x => x.creator_department_id,
                    principalSchema: "catalog",
                    principalTable: "departments",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            },
            comment: "Таблица заявок на закупку.");

        migrationBuilder.CreateTable(
            name: "purchase_request_items",
            schema: "procurement",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false, comment: "PK.")
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                purchase_request_id = table.Column<int>(type: "integer", nullable: false, comment: "Id заявки."),
                product_id = table.Column<int>(type: "integer", nullable: false, comment: "Id товара каталога."),
                quantity = table.Column<int>(type: "integer", nullable: false, comment: "Количество товара в заявке."),
                product_unit_price = table.Column<decimal>(type: "numeric(18,2)", nullable: false, comment: "Цена единицы товара на момент создания заявки.")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_purchase_request_items", x => x.id);
                table.ForeignKey(
                    name: "FK_purchase_request_items_products_product_id",
                    column: x => x.product_id,
                    principalSchema: "catalog",
                    principalTable: "products",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_purchase_request_items_purchase_requests_purchase_request_id",
                    column: x => x.purchase_request_id,
                    principalSchema: "procurement",
                    principalTable: "purchase_requests",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            },
            comment: "Таблица позиций заявок на закупку.");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetRoleClaims_RoleId",
            schema: "identity",
            table: "AspNetRoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            schema: "identity",
            table: "AspNetRoles",
            column: "NormalizedName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserClaims_UserId",
            schema: "identity",
            table: "AspNetUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLogins_UserId",
            schema: "identity",
            table: "AspNetUserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserRoles_RoleId",
            schema: "identity",
            table: "AspNetUserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            schema: "identity",
            table: "AspNetUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "ix_AspNetUsers_DepartmentId",
            schema: "identity",
            table: "AspNetUsers",
            column: "DepartmentId");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            schema: "identity",
            table: "AspNetUsers",
            column: "NormalizedUserName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_departments_code",
            schema: "catalog",
            table: "departments",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_products_code",
            schema: "catalog",
            table: "products",
            column: "code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_purchase_request_items_product_id",
            schema: "procurement",
            table: "purchase_request_items",
            column: "product_id");

        migrationBuilder.CreateIndex(
            name: "ix_purchase_request_items_request_product",
            schema: "procurement",
            table: "purchase_request_items",
            columns: new[] { "purchase_request_id", "product_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_purchase_requests_created_by",
            schema: "procurement",
            table: "purchase_requests",
            column: "created_by");

        migrationBuilder.CreateIndex(
            name: "IX_purchase_requests_decided_by",
            schema: "procurement",
            table: "purchase_requests",
            column: "decided_by");

        migrationBuilder.CreateIndex(
            name: "ix_purchase_requests_department_status",
            schema: "procurement",
            table: "purchase_requests",
            columns: new[] { "creator_department_id", "status" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AspNetRoleClaims",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "AspNetUserClaims",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "AspNetUserLogins",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "AspNetUserRoles",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "AspNetUserTokens",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "purchase_request_items",
            schema: "procurement");

        migrationBuilder.DropTable(
            name: "AspNetRoles",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "products",
            schema: "catalog");

        migrationBuilder.DropTable(
            name: "purchase_requests",
            schema: "procurement");

        migrationBuilder.DropTable(
            name: "AspNetUsers",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "departments",
            schema: "catalog");
    }
}
