using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAnChuyenNganh.Migrations
{
    /// <inheritdoc />
    public partial class RemovePhieuTiemsFromNhanVienYTe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop foreign key if exists
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_PHIEUTIEM_NHANVIENYTE_NhanVienYTeMaNV')
                BEGIN
                    ALTER TABLE [PHIEUTIEM] DROP CONSTRAINT [FK_PHIEUTIEM_NHANVIENYTE_NhanVienYTeMaNV];
                END
            ");

            // Drop index if exists
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PHIEUTIEM_NhanVienYTeMaNV')
                BEGIN
                    DROP INDEX [IX_PHIEUTIEM_NhanVienYTeMaNV] ON [PHIEUTIEM];
                END
            ");

            // Drop column if exists
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT 1 FROM sys.columns WHERE name = 'NhanVienYTeMaNV' AND object_id = OBJECT_ID('PHIEUTIEM'))
                BEGIN
                    ALTER TABLE [PHIEUTIEM] DROP COLUMN [NhanVienYTeMaNV];
                END
            ");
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
