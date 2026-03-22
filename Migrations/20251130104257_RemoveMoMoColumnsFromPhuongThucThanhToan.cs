using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAnChuyenNganh.Migrations
{
    /// <inheritdoc />
    public partial class RemoveMoMoColumnsFromPhuongThucThanhToan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MoMoAccessKey",
                table: "PHUONGTHUCTHANHTOAN");

            migrationBuilder.DropColumn(
                name: "MoMoPartnerCode",
                table: "PHUONGTHUCTHANHTOAN");

            migrationBuilder.DropColumn(
                name: "MoMoSecretKey",
                table: "PHUONGTHUCTHANHTOAN");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MoMoAccessKey",
                table: "PHUONGTHUCTHANHTOAN",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MoMoPartnerCode",
                table: "PHUONGTHUCTHANHTOAN",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MoMoSecretKey",
                table: "PHUONGTHUCTHANHTOAN",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);
        }
    }
}
