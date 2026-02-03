using Microsoft.EntityFrameworkCore.Migrations;



namespace Market.Migrations
{
    /// <inheritdoc />
    public partial class MigrationName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UsersUserID",
                table: "Orders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OrderProducts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNum = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderProducts_Orders_OrderNum",
                        column: x => x.OrderNum,
                        principalTable: "Orders",
                        principalColumn: "Num",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderProducts_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrdWithUserDTO",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrdersNum = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrdWithUserDTO", x => x.UserID);
                    table.ForeignKey(
                        name: "FK_OrdWithUserDTO_Orders_OrdersNum",
                        column: x => x.OrdersNum,
                        principalTable: "Orders",
                        principalColumn: "Num");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UsersUserID",
                table: "Orders",
                column: "UsersUserID");

            migrationBuilder.CreateIndex(
                name: "IX_OrderProducts_OrderNum",
                table: "OrderProducts",
                column: "OrderNum");

            migrationBuilder.CreateIndex(
                name: "IX_OrderProducts_ProductId",
                table: "OrderProducts",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_OrdWithUserDTO_OrdersNum",
                table: "OrdWithUserDTO",
                column: "OrdersNum");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Users_UsersUserID",
                table: "Orders",
                column: "UsersUserID",
                principalTable: "Users",
                principalColumn: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Users_UsersUserID",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "OrderProducts");

            migrationBuilder.DropTable(
                name: "OrdWithUserDTO");

            migrationBuilder.DropIndex(
                name: "IX_Orders_UsersUserID",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "UsersUserID",
                table: "Orders");
        }
    }
}
