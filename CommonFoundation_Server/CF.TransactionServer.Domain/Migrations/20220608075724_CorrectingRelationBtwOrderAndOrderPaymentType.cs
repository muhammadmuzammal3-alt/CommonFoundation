using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TransactionServer.Domain.Migrations
{
    public partial class CorrectingRelationBtwOrderAndOrderPaymentType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SMOrders_SMOrderPaymentTypes_OrderPaymentTypeId",
                table: "SMOrders");

            migrationBuilder.DropIndex(
                name: "IX_SMOrders_OrderPaymentTypeId",
                table: "SMOrders");

            migrationBuilder.DropColumn(
                name: "OrderPaymentTypeId",
                table: "SMOrders");

            migrationBuilder.CreateIndex(
                name: "IX_SMOrderPaymentTypes_OrderId",
                table: "SMOrderPaymentTypes",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_SMOrderPaymentTypes_SMOrders_OrderId",
                table: "SMOrderPaymentTypes",
                column: "OrderId",
                principalTable: "SMOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SMOrderPaymentTypes_SMOrders_OrderId",
                table: "SMOrderPaymentTypes");

            migrationBuilder.DropIndex(
                name: "IX_SMOrderPaymentTypes_OrderId",
                table: "SMOrderPaymentTypes");

            migrationBuilder.AddColumn<Guid>(
                name: "OrderPaymentTypeId",
                table: "SMOrders",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SMOrders_OrderPaymentTypeId",
                table: "SMOrders",
                column: "OrderPaymentTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_SMOrders_SMOrderPaymentTypes_OrderPaymentTypeId",
                table: "SMOrders",
                column: "OrderPaymentTypeId",
                principalTable: "SMOrderPaymentTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
