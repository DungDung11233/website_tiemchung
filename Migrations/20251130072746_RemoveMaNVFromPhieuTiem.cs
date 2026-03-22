using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAnChuyenNganh.Migrations
{
    /// <inheritdoc />
    public partial class RemoveMaNVFromPhieuTiem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DANGKYLICHTIEM_HOSOSUCKHOE_HoSoSucKhoeMaHS",
                table: "DANGKYLICHTIEM");

            migrationBuilder.DropForeignKey(
                name: "FK_KETQUATIEM_NHANVIENYTE_MaNhanVienYTe",
                table: "KETQUATIEM");

            migrationBuilder.DropIndex(
                name: "IX_DANGKYLICHTIEM_HoSoSucKhoeMaHS",
                table: "DANGKYLICHTIEM");

            migrationBuilder.DropColumn(
                name: "HoSoSucKhoeMaHS",
                table: "DANGKYLICHTIEM");

            migrationBuilder.RenameColumn(
                name: "MaNhanVienYTe",
                table: "KETQUATIEM",
                newName: "MaNV");

            migrationBuilder.RenameIndex(
                name: "IX_KETQUATIEM_MaNhanVienYTe",
                table: "KETQUATIEM",
                newName: "IX_KETQUATIEM_MaNV");

            migrationBuilder.AddForeignKey(
                name: "FK_KETQUATIEM_NHANVIENYTE_MaNV",
                table: "KETQUATIEM",
                column: "MaNV",
                principalTable: "NHANVIENYTE",
                principalColumn: "MaNV");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KETQUATIEM_NHANVIENYTE_MaNV",
                table: "KETQUATIEM");

            migrationBuilder.RenameColumn(
                name: "MaNV",
                table: "KETQUATIEM",
                newName: "MaNhanVienYTe");

            migrationBuilder.RenameIndex(
                name: "IX_KETQUATIEM_MaNV",
                table: "KETQUATIEM",
                newName: "IX_KETQUATIEM_MaNhanVienYTe");

            migrationBuilder.AddColumn<int>(
                name: "HoSoSucKhoeMaHS",
                table: "DANGKYLICHTIEM",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DANGKYLICHTIEM_HoSoSucKhoeMaHS",
                table: "DANGKYLICHTIEM",
                column: "HoSoSucKhoeMaHS");

            migrationBuilder.AddForeignKey(
                name: "FK_DANGKYLICHTIEM_HOSOSUCKHOE_HoSoSucKhoeMaHS",
                table: "DANGKYLICHTIEM",
                column: "HoSoSucKhoeMaHS",
                principalTable: "HOSOSUCKHOE",
                principalColumn: "MaHS");

            migrationBuilder.AddForeignKey(
                name: "FK_KETQUATIEM_NHANVIENYTE_MaNhanVienYTe",
                table: "KETQUATIEM",
                column: "MaNhanVienYTe",
                principalTable: "NHANVIENYTE",
                principalColumn: "MaNV");
        }
    }
}
