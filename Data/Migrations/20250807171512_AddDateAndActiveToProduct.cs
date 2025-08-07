using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClothingECommerce.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDateAndActiveToProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Size",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ImageUrl",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Color",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateAdded", "ImageUrl" },
                values: new object[] { new DateTime(2025, 8, 7, 22, 45, 11, 33, DateTimeKind.Local).AddTicks(2692), "/images/products/whitetshirt.jpg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateAdded", "ImageUrl" },
                values: new object[] { new DateTime(2025, 8, 7, 22, 45, 11, 33, DateTimeKind.Local).AddTicks(2724), "/images/products/denimjeans.jpg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateAdded", "ImageUrl" },
                values: new object[] { new DateTime(2025, 8, 7, 22, 45, 11, 33, DateTimeKind.Local).AddTicks(2728), "/images/products/floralsummerdress.jpg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateAdded", "ImageUrl" },
                values: new object[] { new DateTime(2025, 8, 7, 22, 45, 11, 33, DateTimeKind.Local).AddTicks(2731), "/images/products/kidsrainbowhoodie.jpg" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Size",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Products",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ImageUrl",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Color",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateAdded", "ImageUrl" },
                values: new object[] { new DateTime(2025, 8, 6, 23, 44, 7, 320, DateTimeKind.Local).AddTicks(8047), "https://via.placeholder.com/300x400?text=White+T-Shirt" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateAdded", "ImageUrl" },
                values: new object[] { new DateTime(2025, 8, 6, 23, 44, 7, 320, DateTimeKind.Local).AddTicks(8075), "https://via.placeholder.com/300x400?text=Blue+Jeans" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateAdded", "ImageUrl" },
                values: new object[] { new DateTime(2025, 8, 6, 23, 44, 7, 320, DateTimeKind.Local).AddTicks(8079), "https://via.placeholder.com/300x400?text=Summer+Dress" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateAdded", "ImageUrl" },
                values: new object[] { new DateTime(2025, 8, 6, 23, 44, 7, 320, DateTimeKind.Local).AddTicks(8219), "https://via.placeholder.com/300x400?text=Kids+Hoodie" });
        }
    }
}
