using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePurchaseAndStockConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseLines_Purchases_PurchaseId",
                table: "PurchaseLines");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseLines_supplieringredients_SupplierIngredientId",
                table: "PurchaseLines");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_suppliers_SupplierId",
                table: "Purchases");

            migrationBuilder.DropForeignKey(
                name: "FK_StockWithdrawals_ingredients_IngredientId",
                table: "StockWithdrawals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StockWithdrawals",
                table: "StockWithdrawals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Purchases",
                table: "Purchases");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PurchaseLines",
                table: "PurchaseLines");

            migrationBuilder.RenameTable(
                name: "StockWithdrawals",
                newName: "stockwithdrawals");

            migrationBuilder.RenameTable(
                name: "Purchases",
                newName: "purchases");

            migrationBuilder.RenameTable(
                name: "PurchaseLines",
                newName: "purchaselines");

            migrationBuilder.RenameColumn(
                name: "WithdrawalDate",
                table: "stockwithdrawals",
                newName: "withdrawaldate");

            migrationBuilder.RenameColumn(
                name: "QuantityKg",
                table: "stockwithdrawals",
                newName: "quantitykg");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "stockwithdrawals",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "IngredientId",
                table: "stockwithdrawals",
                newName: "ingredient_id");

            migrationBuilder.RenameIndex(
                name: "IX_StockWithdrawals_IngredientId",
                table: "stockwithdrawals",
                newName: "IX_stockwithdrawals_ingredient_id");

            migrationBuilder.RenameColumn(
                name: "PurchaseDate",
                table: "purchases",
                newName: "purchasedate");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "purchases",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "SupplierId",
                table: "purchases",
                newName: "supplier_id");

            migrationBuilder.RenameIndex(
                name: "IX_Purchases_SupplierId",
                table: "purchases",
                newName: "IX_purchases_supplier_id");

            migrationBuilder.RenameColumn(
                name: "UnitPricePerKg",
                table: "purchaselines",
                newName: "unitpriceperkg");

            migrationBuilder.RenameColumn(
                name: "QuantityKg",
                table: "purchaselines",
                newName: "quantitykg");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "purchaselines",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "SupplierIngredientId",
                table: "purchaselines",
                newName: "supplieringredient_id");

            migrationBuilder.RenameColumn(
                name: "PurchaseId",
                table: "purchaselines",
                newName: "purchase_id");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseLines_SupplierIngredientId",
                table: "purchaselines",
                newName: "IX_purchaselines_supplieringredient_id");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseLines_PurchaseId",
                table: "purchaselines",
                newName: "IX_purchaselines_purchase_id");

            migrationBuilder.AlterColumn<decimal>(
                name: "quantitykg",
                table: "stockwithdrawals",
                type: "numeric(10,3)",
                precision: 10,
                scale: 3,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<decimal>(
                name: "unitpriceperkg",
                table: "purchaselines",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<decimal>(
                name: "quantitykg",
                table: "purchaselines",
                type: "numeric(10,3)",
                precision: 10,
                scale: 3,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AddPrimaryKey(
                name: "PK_stockwithdrawals",
                table: "stockwithdrawals",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_purchases",
                table: "purchases",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_purchaselines",
                table: "purchaselines",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_purchaselines_purchases_purchase_id",
                table: "purchaselines",
                column: "purchase_id",
                principalTable: "purchases",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_purchaselines_supplieringredients_supplieringredient_id",
                table: "purchaselines",
                column: "supplieringredient_id",
                principalTable: "supplieringredients",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_purchases_suppliers_supplier_id",
                table: "purchases",
                column: "supplier_id",
                principalTable: "suppliers",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_stockwithdrawals_ingredients_ingredient_id",
                table: "stockwithdrawals",
                column: "ingredient_id",
                principalTable: "ingredients",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_purchaselines_purchases_purchase_id",
                table: "purchaselines");

            migrationBuilder.DropForeignKey(
                name: "FK_purchaselines_supplieringredients_supplieringredient_id",
                table: "purchaselines");

            migrationBuilder.DropForeignKey(
                name: "FK_purchases_suppliers_supplier_id",
                table: "purchases");

            migrationBuilder.DropForeignKey(
                name: "FK_stockwithdrawals_ingredients_ingredient_id",
                table: "stockwithdrawals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_stockwithdrawals",
                table: "stockwithdrawals");

            migrationBuilder.DropPrimaryKey(
                name: "PK_purchases",
                table: "purchases");

            migrationBuilder.DropPrimaryKey(
                name: "PK_purchaselines",
                table: "purchaselines");

            migrationBuilder.RenameTable(
                name: "stockwithdrawals",
                newName: "StockWithdrawals");

            migrationBuilder.RenameTable(
                name: "purchases",
                newName: "Purchases");

            migrationBuilder.RenameTable(
                name: "purchaselines",
                newName: "PurchaseLines");

            migrationBuilder.RenameColumn(
                name: "withdrawaldate",
                table: "StockWithdrawals",
                newName: "WithdrawalDate");

            migrationBuilder.RenameColumn(
                name: "quantitykg",
                table: "StockWithdrawals",
                newName: "QuantityKg");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "StockWithdrawals",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "ingredient_id",
                table: "StockWithdrawals",
                newName: "IngredientId");

            migrationBuilder.RenameIndex(
                name: "IX_stockwithdrawals_ingredient_id",
                table: "StockWithdrawals",
                newName: "IX_StockWithdrawals_IngredientId");

            migrationBuilder.RenameColumn(
                name: "purchasedate",
                table: "Purchases",
                newName: "PurchaseDate");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Purchases",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "supplier_id",
                table: "Purchases",
                newName: "SupplierId");

            migrationBuilder.RenameIndex(
                name: "IX_purchases_supplier_id",
                table: "Purchases",
                newName: "IX_Purchases_SupplierId");

            migrationBuilder.RenameColumn(
                name: "unitpriceperkg",
                table: "PurchaseLines",
                newName: "UnitPricePerKg");

            migrationBuilder.RenameColumn(
                name: "quantitykg",
                table: "PurchaseLines",
                newName: "QuantityKg");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "PurchaseLines",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "supplieringredient_id",
                table: "PurchaseLines",
                newName: "SupplierIngredientId");

            migrationBuilder.RenameColumn(
                name: "purchase_id",
                table: "PurchaseLines",
                newName: "PurchaseId");

            migrationBuilder.RenameIndex(
                name: "IX_purchaselines_supplieringredient_id",
                table: "PurchaseLines",
                newName: "IX_PurchaseLines_SupplierIngredientId");

            migrationBuilder.RenameIndex(
                name: "IX_purchaselines_purchase_id",
                table: "PurchaseLines",
                newName: "IX_PurchaseLines_PurchaseId");

            migrationBuilder.AlterColumn<decimal>(
                name: "QuantityKg",
                table: "StockWithdrawals",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(10,3)",
                oldPrecision: 10,
                oldScale: 3);

            migrationBuilder.AlterColumn<decimal>(
                name: "UnitPricePerKg",
                table: "PurchaseLines",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "QuantityKg",
                table: "PurchaseLines",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(10,3)",
                oldPrecision: 10,
                oldScale: 3);

            migrationBuilder.AddPrimaryKey(
                name: "PK_StockWithdrawals",
                table: "StockWithdrawals",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Purchases",
                table: "Purchases",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PurchaseLines",
                table: "PurchaseLines",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseLines_Purchases_PurchaseId",
                table: "PurchaseLines",
                column: "PurchaseId",
                principalTable: "Purchases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseLines_supplieringredients_SupplierIngredientId",
                table: "PurchaseLines",
                column: "SupplierIngredientId",
                principalTable: "supplieringredients",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_suppliers_SupplierId",
                table: "Purchases",
                column: "SupplierId",
                principalTable: "suppliers",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockWithdrawals_ingredients_IngredientId",
                table: "StockWithdrawals",
                column: "IngredientId",
                principalTable: "ingredients",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
