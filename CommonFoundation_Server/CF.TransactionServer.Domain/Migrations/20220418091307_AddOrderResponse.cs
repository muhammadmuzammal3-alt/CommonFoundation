using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TransactionServer.Domain.Migrations
{
    public partial class AddOrderResponse : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OrderPaymentTypeId",
                table: "OrdersCashOut",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrderPaymentTypeId",
                table: "OrdersCashIn",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "OrderPaymentTypeId",
                table: "OrderImbalance",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OrderPaymentType",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderPaymentType = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CardInfo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreateUser = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdateUser = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Concurrent = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderPaymentType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderPaymentType_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrdersCashOut_OrderId",
                table: "OrdersCashOut",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdersCashOut_OrderPaymentTypeId",
                table: "OrdersCashOut",
                column: "OrderPaymentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdersCashIn_OrderId",
                table: "OrdersCashIn",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdersCashIn_OrderPaymentTypeId",
                table: "OrdersCashIn",
                column: "OrderPaymentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderImbalance_OrderId",
                table: "OrderImbalance",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderImbalance_OrderPaymentTypeId",
                table: "OrderImbalance",
                column: "OrderPaymentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderPaymentType_OrderId",
                table: "OrderPaymentType",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderImbalance_OrderPaymentType_OrderPaymentTypeId",
                table: "OrderImbalance",
                column: "OrderPaymentTypeId",
                principalTable: "OrderPaymentType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderImbalance_Orders_OrderId",
                table: "OrderImbalance",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdersCashIn_OrderPaymentType_OrderPaymentTypeId",
                table: "OrdersCashIn",
                column: "OrderPaymentTypeId",
                principalTable: "OrderPaymentType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdersCashIn_Orders_OrderId",
                table: "OrdersCashIn",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdersCashOut_OrderPaymentType_OrderPaymentTypeId",
                table: "OrdersCashOut",
                column: "OrderPaymentTypeId",
                principalTable: "OrderPaymentType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdersCashOut_Orders_OrderId",
                table: "OrdersCashOut",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderImbalance_OrderPaymentType_OrderPaymentTypeId",
                table: "OrderImbalance");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderImbalance_Orders_OrderId",
                table: "OrderImbalance");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdersCashIn_OrderPaymentType_OrderPaymentTypeId",
                table: "OrdersCashIn");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdersCashIn_Orders_OrderId",
                table: "OrdersCashIn");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdersCashOut_OrderPaymentType_OrderPaymentTypeId",
                table: "OrdersCashOut");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdersCashOut_Orders_OrderId",
                table: "OrdersCashOut");

            migrationBuilder.DropTable(
                name: "OrderPaymentType");

            migrationBuilder.DropIndex(
                name: "IX_OrdersCashOut_OrderId",
                table: "OrdersCashOut");

            migrationBuilder.DropIndex(
                name: "IX_OrdersCashOut_OrderPaymentTypeId",
                table: "OrdersCashOut");

            migrationBuilder.DropIndex(
                name: "IX_OrdersCashIn_OrderId",
                table: "OrdersCashIn");

            migrationBuilder.DropIndex(
                name: "IX_OrdersCashIn_OrderPaymentTypeId",
                table: "OrdersCashIn");

            migrationBuilder.DropIndex(
                name: "IX_OrderImbalance_OrderId",
                table: "OrderImbalance");

            migrationBuilder.DropIndex(
                name: "IX_OrderImbalance_OrderPaymentTypeId",
                table: "OrderImbalance");

            migrationBuilder.DropColumn(
                name: "OrderPaymentTypeId",
                table: "OrdersCashOut");

            migrationBuilder.DropColumn(
                name: "OrderPaymentTypeId",
                table: "OrdersCashIn");

            migrationBuilder.DropColumn(
                name: "OrderPaymentTypeId",
                table: "OrderImbalance");
        }
    }
}
