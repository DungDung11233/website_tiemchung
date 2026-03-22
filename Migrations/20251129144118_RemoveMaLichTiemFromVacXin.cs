using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAnChuyenNganh.Migrations
{
    /// <inheritdoc />
    public partial class RemoveMaLichTiemFromVacXin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VACXIN_DANGKYLICHTIEM_MaLichTiem",
                table: "VACXIN");

            migrationBuilder.DropIndex(
                name: "IX_VACXIN_MaLichTiem",
                table: "VACXIN");

            migrationBuilder.DropColumn(
                name: "MaLichTiem",
                table: "VACXIN");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaLichTiem",
                table: "VACXIN",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_VACXIN_MaLichTiem",
                table: "VACXIN",
                column: "MaLichTiem");

            migrationBuilder.AddForeignKey(
                name: "FK_VACXIN_DANGKYLICHTIEM_MaLichTiem",
                table: "VACXIN",
                column: "MaLichTiem",
                principalTable: "DANGKYLICHTIEM",
                principalColumn: "MaLichTiem");
        }
    }
}
