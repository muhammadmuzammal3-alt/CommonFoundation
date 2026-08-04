using Microsoft.EntityFrameworkCore.Migrations;

namespace CF.TransactionServer.Domain.Migrations
{
    public partial class RenameTableNames : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderImbalance_OrderPaymentType_OrderPaymentTypeId",
                table: "OrderImbalance");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderImbalance_Orders_OrderId",
                table: "OrderImbalance");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderPaymentType_Orders_OrderId",
                table: "OrderPaymentType");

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

            migrationBuilder.DropForeignKey(
                name: "FK_OrderStatusResponse_Orders_OrderId1",
                table: "OrderStatusResponse");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrdersCashOut",
                table: "OrdersCashOut");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrdersCashIn",
                table: "OrdersCashIn");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Orders",
                table: "Orders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderPaymentType",
                table: "OrderPaymentType");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderImbalance",
                table: "OrderImbalance");

            migrationBuilder.RenameTable(
                name: "OrdersCashOut",
                newName: "SMCashOuts");

            migrationBuilder.RenameTable(
                name: "OrdersCashIn",
                newName: "SMCashIns");

            migrationBuilder.RenameTable(
                name: "Orders",
                newName: "SMOrders");

            migrationBuilder.RenameTable(
                name: "OrderPaymentType",
                newName: "SMOrderPaymentTypes");

            migrationBuilder.RenameTable(
                name: "OrderImbalance",
                newName: "SMImbalances");

            migrationBuilder.RenameIndex(
                name: "IX_OrdersCashOut_OrderPaymentTypeId",
                table: "SMCashOuts",
                newName: "IX_SMCashOuts_OrderPaymentTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_OrdersCashOut_OrderId",
                table: "SMCashOuts",
                newName: "IX_SMCashOuts_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_OrdersCashIn_OrderPaymentTypeId",
                table: "SMCashIns",
                newName: "IX_SMCashIns_OrderPaymentTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_OrdersCashIn_OrderId",
                table: "SMCashIns",
                newName: "IX_SMCashIns_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderPaymentType_OrderId",
                table: "SMOrderPaymentTypes",
                newName: "IX_SMOrderPaymentTypes_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderImbalance_OrderPaymentTypeId",
                table: "SMImbalances",
                newName: "IX_SMImbalances_OrderPaymentTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderImbalance_OrderId",
                table: "SMImbalances",
                newName: "IX_SMImbalances_OrderId");

            migrationBuilder.AlterColumn<string>(
                name: "ServicePointCode",
                table: "SMOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PickupCode",
                table: "SMOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OrderId",
                table: "SMOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Mobile",
                table: "SMOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LocationCode",
                table: "SMOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DeliveredByUser",
                table: "SMOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CustomerName",
                table: "SMOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Currency",
                table: "SMOrderPaymentTypes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CardInfo",
                table: "SMOrderPaymentTypes",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SMCashOuts",
                table: "SMCashOuts",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SMCashIns",
                table: "SMCashIns",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SMOrders",
                table: "SMOrders",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SMOrderPaymentTypes",
                table: "SMOrderPaymentTypes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SMImbalances",
                table: "SMImbalances",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderStatusResponse_SMOrders_OrderId1",
                table: "OrderStatusResponse",
                column: "OrderId1",
                principalTable: "SMOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SMCashIns_SMOrderPaymentTypes_OrderPaymentTypeId",
                table: "SMCashIns",
                column: "OrderPaymentTypeId",
                principalTable: "SMOrderPaymentTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SMCashIns_SMOrders_OrderId",
                table: "SMCashIns",
                column: "OrderId",
                principalTable: "SMOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SMCashOuts_SMOrderPaymentTypes_OrderPaymentTypeId",
                table: "SMCashOuts",
                column: "OrderPaymentTypeId",
                principalTable: "SMOrderPaymentTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SMCashOuts_SMOrders_OrderId",
                table: "SMCashOuts",
                column: "OrderId",
                principalTable: "SMOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SMImbalances_SMOrderPaymentTypes_OrderPaymentTypeId",
                table: "SMImbalances",
                column: "OrderPaymentTypeId",
                principalTable: "SMOrderPaymentTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SMImbalances_SMOrders_OrderId",
                table: "SMImbalances",
                column: "OrderId",
                principalTable: "SMOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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
                name: "FK_OrderStatusResponse_SMOrders_OrderId1",
                table: "OrderStatusResponse");

            migrationBuilder.DropForeignKey(
                name: "FK_SMCashIns_SMOrderPaymentTypes_OrderPaymentTypeId",
                table: "SMCashIns");

            migrationBuilder.DropForeignKey(
                name: "FK_SMCashIns_SMOrders_OrderId",
                table: "SMCashIns");

            migrationBuilder.DropForeignKey(
                name: "FK_SMCashOuts_SMOrderPaymentTypes_OrderPaymentTypeId",
                table: "SMCashOuts");

            migrationBuilder.DropForeignKey(
                name: "FK_SMCashOuts_SMOrders_OrderId",
                table: "SMCashOuts");

            migrationBuilder.DropForeignKey(
                name: "FK_SMImbalances_SMOrderPaymentTypes_OrderPaymentTypeId",
                table: "SMImbalances");

            migrationBuilder.DropForeignKey(
                name: "FK_SMImbalances_SMOrders_OrderId",
                table: "SMImbalances");

            migrationBuilder.DropForeignKey(
                name: "FK_SMOrderPaymentTypes_SMOrders_OrderId",
                table: "SMOrderPaymentTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SMOrders",
                table: "SMOrders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SMOrderPaymentTypes",
                table: "SMOrderPaymentTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SMImbalances",
                table: "SMImbalances");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SMCashOuts",
                table: "SMCashOuts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SMCashIns",
                table: "SMCashIns");

            migrationBuilder.RenameTable(
                name: "SMOrders",
                newName: "Orders");

            migrationBuilder.RenameTable(
                name: "SMOrderPaymentTypes",
                newName: "OrderPaymentType");

            migrationBuilder.RenameTable(
                name: "SMImbalances",
                newName: "OrderImbalance");

            migrationBuilder.RenameTable(
                name: "SMCashOuts",
                newName: "OrdersCashOut");

            migrationBuilder.RenameTable(
                name: "SMCashIns",
                newName: "OrdersCashIn");

            migrationBuilder.RenameIndex(
                name: "IX_SMOrderPaymentTypes_OrderId",
                table: "OrderPaymentType",
                newName: "IX_OrderPaymentType_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_SMImbalances_OrderPaymentTypeId",
                table: "OrderImbalance",
                newName: "IX_OrderImbalance_OrderPaymentTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_SMImbalances_OrderId",
                table: "OrderImbalance",
                newName: "IX_OrderImbalance_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_SMCashOuts_OrderPaymentTypeId",
                table: "OrdersCashOut",
                newName: "IX_OrdersCashOut_OrderPaymentTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_SMCashOuts_OrderId",
                table: "OrdersCashOut",
                newName: "IX_OrdersCashOut_OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_SMCashIns_OrderPaymentTypeId",
                table: "OrdersCashIn",
                newName: "IX_OrdersCashIn_OrderPaymentTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_SMCashIns_OrderId",
                table: "OrdersCashIn",
                newName: "IX_OrdersCashIn_OrderId");

            migrationBuilder.AlterColumn<string>(
                name: "ServicePointCode",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PickupCode",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OrderId",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Mobile",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LocationCode",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DeliveredByUser",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CustomerName",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Currency",
                table: "OrderPaymentType",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CardInfo",
                table: "OrderPaymentType",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Orders",
                table: "Orders",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderPaymentType",
                table: "OrderPaymentType",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderImbalance",
                table: "OrderImbalance",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrdersCashOut",
                table: "OrdersCashOut",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrdersCashIn",
                table: "OrdersCashIn",
                column: "Id");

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
                name: "FK_OrderPaymentType_Orders_OrderId",
                table: "OrderPaymentType",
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

            migrationBuilder.AddForeignKey(
                name: "FK_OrderStatusResponse_Orders_OrderId1",
                table: "OrderStatusResponse",
                column: "OrderId1",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
