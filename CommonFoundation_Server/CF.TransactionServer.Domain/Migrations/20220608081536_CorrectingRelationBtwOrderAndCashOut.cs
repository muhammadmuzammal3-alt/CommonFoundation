using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TransactionServer.Domain.Migrations
{
    public partial class CorrectingRelationBtwOrderAndCashOut : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SMOrders_SMCashOuts_CashOutId",
                table: "SMOrders");

            migrationBuilder.DropIndex(
                name: "IX_SMOrders_CashOutId",
                table: "SMOrders");

            migrationBuilder.DropColumn(
                name: "CashOutId",
                table: "SMOrders");

            migrationBuilder.CreateIndex(
                name: "IX_SMCashOuts_OrderId",
                table: "SMCashOuts",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_SMCashOuts_SMOrders_OrderId",
                table: "SMCashOuts",
                column: "OrderId",
                principalTable: "SMOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SMCashOuts_SMOrders_OrderId",
                table: "SMCashOuts");

            migrationBuilder.DropIndex(
                name: "IX_SMCashOuts_OrderId",
                table: "SMCashOuts");

            migrationBuilder.AddColumn<Guid>(
                name: "CashOutId",
                table: "SMOrders",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SMOrders_CashOutId",
                table: "SMOrders",
                column: "CashOutId");

            migrationBuilder.AddForeignKey(
                name: "FK_SMOrders_SMCashOuts_CashOutId",
                table: "SMOrders",
                column: "CashOutId",
                principalTable: "SMCashOuts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
