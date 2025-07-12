using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ont3010_Project_YA2024.Migrations
{
    /// <inheritdoc />
    public partial class delivn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DeliveryNotes_PurchaseOrders_PurchaseOrderId",
                table: "DeliveryNotes");

            migrationBuilder.DropIndex(
                name: "IX_DeliveryNotes_PurchaseOrderId",
                table: "DeliveryNotes");

            migrationBuilder.DropColumn(
                name: "UpdatedDate",
                table: "DeliveryNotes");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                table: "DeliveryNotes",
                newName: "SupplierAddress");

            migrationBuilder.RenameColumn(
                name: "PurchaseOrderId",
                table: "DeliveryNotes",
                newName: "Quantity");

            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                table: "DeliveryNotes",
                newName: "DateOfIssue");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "DeliveryNotes",
                newName: "Status");

            migrationBuilder.AddColumn<string>(
                name: "DeliveryInstructions",
                table: "DeliveryNotes",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ItemDescription",
                table: "DeliveryNotes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "DeliveryNotes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OrderNumber",
                table: "DeliveryNotes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PaymentTerms",
                table: "DeliveryNotes",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RecipientAddress",
                table: "DeliveryNotes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RecipientName",
                table: "DeliveryNotes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SupplierName",
                table: "DeliveryNotes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "UnitPrice",
                table: "DeliveryNotes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveryInstructions",
                table: "DeliveryNotes");

            migrationBuilder.DropColumn(
                name: "ItemDescription",
                table: "DeliveryNotes");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "DeliveryNotes");

            migrationBuilder.DropColumn(
                name: "OrderNumber",
                table: "DeliveryNotes");

            migrationBuilder.DropColumn(
                name: "PaymentTerms",
                table: "DeliveryNotes");

            migrationBuilder.DropColumn(
                name: "RecipientAddress",
                table: "DeliveryNotes");

            migrationBuilder.DropColumn(
                name: "RecipientName",
                table: "DeliveryNotes");

            migrationBuilder.DropColumn(
                name: "SupplierName",
                table: "DeliveryNotes");

            migrationBuilder.DropColumn(
                name: "UnitPrice",
                table: "DeliveryNotes");

            migrationBuilder.RenameColumn(
                name: "SupplierAddress",
                table: "DeliveryNotes",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "DeliveryNotes",
                newName: "CreatedBy");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "DeliveryNotes",
                newName: "PurchaseOrderId");

            migrationBuilder.RenameColumn(
                name: "DateOfIssue",
                table: "DeliveryNotes",
                newName: "CreatedDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedDate",
                table: "DeliveryNotes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryNotes_PurchaseOrderId",
                table: "DeliveryNotes",
                column: "PurchaseOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_DeliveryNotes_PurchaseOrders_PurchaseOrderId",
                table: "DeliveryNotes",
                column: "PurchaseOrderId",
                principalTable: "PurchaseOrders",
                principalColumn: "PurchaseOrderId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
