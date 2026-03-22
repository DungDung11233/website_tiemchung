using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAnChuyenNganh.Migrations
{
    /// <inheritdoc />
    public partial class RemoveNhanVienYTeMaNVFromPhieuTiem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PHIEUTIEM_NHANVIENYTE_NhanVienYTeMaNV",
                table: "PHIEUTIEM");

            migrationBuilder.DropIndex(
                name: "IX_PHIEUTIEM_NhanVienYTeMaNV",
                table: "PHIEUTIEM");

            migrationBuilder.DropColumn(
                name: "NhanVienYTeMaNV",
                table: "PHIEUTIEM");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NhanVienYTeMaNV",
                table: "PHIEUTIEM",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PHIEUTIEM_NhanVienYTeMaNV",
                table: "PHIEUTIEM",
                column: "NhanVienYTeMaNV");

            migrationBuilder.AddForeignKey(
                name: "FK_PHIEUTIEM_NHANVIENYTE_NhanVienYTeMaNV",
                table: "PHIEUTIEM",
                column: "NhanVienYTeMaNV",
                principalTable: "NHANVIENYTE",
                principalColumn: "MaNV");
        }
    }
}
