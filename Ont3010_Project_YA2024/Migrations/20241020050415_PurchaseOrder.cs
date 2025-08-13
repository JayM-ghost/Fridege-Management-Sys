using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ont3010_Project_YA2024.Migrations
{
    /// <inheritdoc />
    public partial class PurchaseOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_Quotations_QuotationId",
                table: "PurchaseOrders");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrders_QuotationId",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "QuotationId",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "PurchaseOrders");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "PurchaseOrders",
                newName: "SupplierName");

            migrationBuilder.RenameColumn(
                name: "OrderStatus",
                table: "PurchaseOrders",
                newName: "QuotationNumber");

            migrationBuilder.RenameColumn(
                name: "OrderDate",
                table: "PurchaseOrders",
                newName: "DateCreated");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "PurchaseOrders",
                newName: "ItemDescription");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "PurchaseOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactNumber",
                table: "PurchaseOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "QuotedPrice",
                table: "PurchaseOrders",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "ContactNumber",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "QuotedPrice",
                table: "PurchaseOrders");

            migrationBuilder.RenameColumn(
                name: "SupplierName",
                table: "PurchaseOrders",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "QuotationNumber",
                table: "PurchaseOrders",
                newName: "OrderStatus");

            migrationBuilder.RenameColumn(
                name: "ItemDescription",
                table: "PurchaseOrders",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "DateCreated",
                table: "PurchaseOrders",
                newName: "OrderDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "PurchaseOrders",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "QuotationId",
                table: "PurchaseOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "PurchaseOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_QuotationId",
                table: "PurchaseOrders",
                column: "QuotationId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_Quotations_QuotationId",
                table: "PurchaseOrders",
                column: "QuotationId",
                principalTable: "Quotations",
                principalColumn: "QuotationId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
