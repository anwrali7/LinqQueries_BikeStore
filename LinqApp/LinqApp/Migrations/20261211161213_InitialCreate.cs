using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LinqApp.Migrations;

/// <inheritdoc />
public partial class _20261211161213_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "sales");

        migrationBuilder.EnsureSchema(
            name: "production");

        migrationBuilder.CreateTable(
            name: "addresses",
            schema: "sales",
            columns: table => new
            {
                address_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                street = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                city = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                state = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: true),
                zip_code = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK__addresse__CAA247C8095B6604", x => x.address_id);
            });

        migrationBuilder.CreateTable(
            name: "brands",
            schema: "production",
            columns: table => new
            {
                brand_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                brand_name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK__brands__5E5A8E2763DDA78F", x => x.brand_id);
            });

        migrationBuilder.CreateTable(
            name: "categories",
            schema: "production",
            columns: table => new
            {
                category_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                category_name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK__categori__D54EE9B49E70D5D2", x => x.category_id);
            });

        migrationBuilder.CreateTable(
            name: "category_logs",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                message = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                date = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK__category__3213E83F75380155", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "customers",
            schema: "sales",
            columns: table => new
            {
                customer_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                first_name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                last_name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                phone = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: true),
                email = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                street = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                city = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                state = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: true),
                zip_code = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK__customer__CD65CB85FA00FA80", x => x.customer_id);
            });

        migrationBuilder.CreateTable(
            name: "invoices",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                customer_id = table.Column<int>(type: "int", nullable: false),
                total = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK__invoices__3213E83FE29C2BF2", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "logs",
            columns: table => new
            {
                log_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                message = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                created_at = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK__logs__9E2397E01CF594D4", x => x.log_id);
            });

        migrationBuilder.CreateTable(
            name: "parts",
            schema: "production",
            columns: table => new
            {
                part_id = table.Column<int>(type: "int", nullable: false),
                part_name = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK__parts__A0E3FAB886AF717D", x => x.part_id);
            });

        migrationBuilder.CreateTable(
            name: "product_audits",
            schema: "production",
            columns: table => new
            {
                change_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                product_id = table.Column<int>(type: "int", nullable: false),
                product_name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                brand_id = table.Column<int>(type: "int", nullable: false),
                category_id = table.Column<int>(type: "int", nullable: false),
                model_year = table.Column<short>(type: "smallint", nullable: false),
                list_price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                updated_at = table.Column<DateTime>(type: "datetime", nullable: false),
                operation = table.Column<string>(type: "char(3)", unicode: false, fixedLength: true, maxLength: 3, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK__product___F4EFE5966C049516", x => x.change_id);
            });

        migrationBuilder.CreateTable(
            name: "stores",
            schema: "sales",
            columns: table => new
            {
                store_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                store_name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                phone = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: true),
                email = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                street = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                city = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                state = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                zip_code = table.Column<string>(type: "varchar(5)", unicode: false, maxLength: 5, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK__stores__A2F2A30C16FCAE16", x => x.store_id);
            });

        migrationBuilder.CreateTable(
            name: "products",
            schema: "production",
            columns: table => new
            {
                product_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                product_name = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                brand_id = table.Column<int>(type: "int", nullable: false),
                category_id = table.Column<int>(type: "int", nullable: false),
                model_year = table.Column<short>(type: "smallint", nullable: false),
                list_price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                quantity = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK__products__47027DF50DF07605", x => x.product_id);
                table.ForeignKey(
                    name: "FK__products__brand___4F7CD00D",
                    column: x => x.brand_id,
                    principalSchema: "production",
                    principalTable: "brands",
                    principalColumn: "brand_id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK__products__catego__4E88ABD4",
                    column: x => x.category_id,
                    principalSchema: "production",
                    principalTable: "categories",
                    principalColumn: "category_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "invoice_items",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false),
                invoice_id = table.Column<int>(type: "int", nullable: false),
                item_name = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                tax = table.Column<decimal>(type: "decimal(4,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK__invoice___BD4B37EB2C1D0CEC", x => new { x.id, x.invoice_id });
                table.ForeignKey(
                    name: "FK__invoice_i__invoi__6EF57B66",
                    column: x => x.invoice_id,
                    principalTable: "invoices",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "staffs",
            schema: "sales",
            columns: table => new
            {
                staff_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                first_name = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                last_name = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                email = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                phone = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: true),
                active = table.Column<byte>(type: "tinyint", nullable: false),
                store_id = table.Column<int>(type: "int", nullable: false),
                manager_id = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK__staffs__1963DD9CF9DD5F25", x => x.staff_id);
                table.ForeignKey(
                    name: "FK__staffs__manager___5812160E",
                    column: x => x.manager_id,
                    principalSchema: "sales",
                    principalTable: "staffs",
                    principalColumn: "staff_id");
                table.ForeignKey(
                    name: "FK__staffs__store_id__571DF1D5",
                    column: x => x.store_id,
                    principalSchema: "sales",
                    principalTable: "stores",
                    principalColumn: "store_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "stocks",
            schema: "production",
            columns: table => new
            {
                store_id = table.Column<int>(type: "int", nullable: false),
                product_id = table.Column<int>(type: "int", nullable: false),
                quantity = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK__stocks__E68284D3DEFC31C7", x => new { x.store_id, x.product_id });
                table.ForeignKey(
                    name: "FK__stocks__product___656C112C",
                    column: x => x.product_id,
                    principalSchema: "production",
                    principalTable: "products",
                    principalColumn: "product_id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK__stocks__store_id__6477ECF3",
                    column: x => x.store_id,
                    principalSchema: "sales",
                    principalTable: "stores",
                    principalColumn: "store_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "orders",
            schema: "sales",
            columns: table => new
            {
                order_id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                customer_id = table.Column<int>(type: "int", nullable: true),
                order_status = table.Column<byte>(type: "tinyint", nullable: false),
                order_date = table.Column<DateOnly>(type: "date", nullable: false),
                required_date = table.Column<DateOnly>(type: "date", nullable: false),
                shipped_date = table.Column<DateOnly>(type: "date", nullable: true),
                store_id = table.Column<int>(type: "int", nullable: false),
                staff_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK__orders__4659622983413102", x => x.order_id);
                table.ForeignKey(
                    name: "FK__orders__customer__5AEE82B9",
                    column: x => x.customer_id,
                    principalSchema: "sales",
                    principalTable: "customers",
                    principalColumn: "customer_id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK__orders__staff_id__5CD6CB2B",
                    column: x => x.staff_id,
                    principalSchema: "sales",
                    principalTable: "staffs",
                    principalColumn: "staff_id");
                table.ForeignKey(
                    name: "FK__orders__store_id__5BE2A6F2",
                    column: x => x.store_id,
                    principalSchema: "sales",
                    principalTable: "stores",
                    principalColumn: "store_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "order_items",
            schema: "sales",
            columns: table => new
            {
                order_id = table.Column<int>(type: "int", nullable: false),
                item_id = table.Column<int>(type: "int", nullable: false),
                product_id = table.Column<int>(type: "int", nullable: false),
                quantity = table.Column<int>(type: "int", nullable: false),
                list_price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                discount = table.Column<decimal>(type: "decimal(4,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK__order_it__837942D4F172574B", x => new { x.order_id, x.item_id });
                table.ForeignKey(
                    name: "FK__order_ite__order__60A75C0F",
                    column: x => x.order_id,
                    principalSchema: "sales",
                    principalTable: "orders",
                    principalColumn: "order_id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK__order_ite__produ__619B8048",
                    column: x => x.product_id,
                    principalSchema: "production",
                    principalTable: "products",
                    principalColumn: "product_id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "index_name",
            schema: "sales",
            table: "customers",
            column: "city");

        migrationBuilder.CreateIndex(
            name: "IX_invoice_items_invoice_id",
            table: "invoice_items",
            column: "invoice_id");

        migrationBuilder.CreateIndex(
            name: "IX_order_items_product_id",
            schema: "sales",
            table: "order_items",
            column: "product_id");

        migrationBuilder.CreateIndex(
            name: "IX_orders_customer_id",
            schema: "sales",
            table: "orders",
            column: "customer_id");

        migrationBuilder.CreateIndex(
            name: "IX_orders_staff_id",
            schema: "sales",
            table: "orders",
            column: "staff_id");

        migrationBuilder.CreateIndex(
            name: "IX_orders_store_id",
            schema: "sales",
            table: "orders",
            column: "store_id");

        migrationBuilder.CreateIndex(
            name: "IX_products_brand_id",
            schema: "production",
            table: "products",
            column: "brand_id");

        migrationBuilder.CreateIndex(
            name: "IX_products_category_id",
            schema: "production",
            table: "products",
            column: "category_id");

        migrationBuilder.CreateIndex(
            name: "IX_staffs_manager_id",
            schema: "sales",
            table: "staffs",
            column: "manager_id");

        migrationBuilder.CreateIndex(
            name: "IX_staffs_store_id",
            schema: "sales",
            table: "staffs",
            column: "store_id");

        migrationBuilder.CreateIndex(
            name: "UQ__staffs__AB6E6164C6030953",
            schema: "sales",
            table: "staffs",
            column: "email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_stocks_product_id",
            schema: "production",
            table: "stocks",
            column: "product_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "addresses",
            schema: "sales");

        migrationBuilder.DropTable(
            name: "category_logs");

        migrationBuilder.DropTable(
            name: "invoice_items");

        migrationBuilder.DropTable(
            name: "logs");

        migrationBuilder.DropTable(
            name: "order_items",
            schema: "sales");

        migrationBuilder.DropTable(
            name: "parts",
            schema: "production");

        migrationBuilder.DropTable(
            name: "product_audits",
            schema: "production");

        migrationBuilder.DropTable(
            name: "stocks",
            schema: "production");

        migrationBuilder.DropTable(
            name: "invoices");

        migrationBuilder.DropTable(
            name: "orders",
            schema: "sales");

        migrationBuilder.DropTable(
            name: "products",
            schema: "production");

        migrationBuilder.DropTable(
            name: "customers",
            schema: "sales");

        migrationBuilder.DropTable(
            name: "staffs",
            schema: "sales");

        migrationBuilder.DropTable(
            name: "brands",
            schema: "production");

        migrationBuilder.DropTable(
            name: "categories",
            schema: "production");

        migrationBuilder.DropTable(
            name: "stores",
            schema: "sales");
    }
}
