using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAnChuyenNganh.Migrations
{
    /// <inheritdoc />
    public partial class hehi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PHANHOI_NGUOIDUNG_MaND",
                table: "PHANHOI");

            migrationBuilder.AddColumn<int>(
                name: "MaNDTraLoi",
                table: "PHANHOI",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayTraLoi",
                table: "PHANHOI",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TraLoi",
                table: "PHANHOI",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PHANHOI_MaNDTraLoi",
                table: "PHANHOI",
                column: "MaNDTraLoi");

            migrationBuilder.AddForeignKey(
                name: "FK_PHANHOI_NGUOIDUNG_MaND",
                table: "PHANHOI",
                column: "MaND",
                principalTable: "NGUOIDUNG",
                principalColumn: "MaND");

            migrationBuilder.AddForeignKey(
                name: "FK_PHANHOI_NGUOIDUNG_MaNDTraLoi",
                table: "PHANHOI",
                column: "MaNDTraLoi",
                principalTable: "NGUOIDUNG",
                principalColumn: "MaND",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PHANHOI_NGUOIDUNG_MaND",
                table: "PHANHOI");

            migrationBuilder.DropForeignKey(
                name: "FK_PHANHOI_NGUOIDUNG_MaNDTraLoi",
                table: "PHANHOI");

            migrationBuilder.DropIndex(
                name: "IX_PHANHOI_MaNDTraLoi",
                table: "PHANHOI");

            migrationBuilder.DropColumn(
                name: "MaNDTraLoi",
                table: "PHANHOI");

            migrationBuilder.DropColumn(
                name: "NgayTraLoi",
                table: "PHANHOI");

            migrationBuilder.DropColumn(
                name: "TraLoi",
                table: "PHANHOI");

            migrationBuilder.AddForeignKey(
                name: "FK_PHANHOI_NGUOIDUNG_MaND",
                table: "PHANHOI",
                column: "MaND",
                principalTable: "NGUOIDUNG",
                principalColumn: "MaND",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
