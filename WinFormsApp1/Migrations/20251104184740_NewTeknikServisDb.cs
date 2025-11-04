using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WinFormsApp1.Migrations
{
    /// <inheritdoc />
    public partial class NewTeknikServisDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KullanilanParcalar_ServisKayitlari_ServisKayitServisID",
                table: "KullanilanParcalar");

            migrationBuilder.DropForeignKey(
                name: "FK_KullanilanParcalar_YedekParcalar_YedekParcaParcaID",
                table: "KullanilanParcalar");

            migrationBuilder.DropForeignKey(
                name: "FK_ServisKayitlari_Personel_PersonelID",
                table: "ServisKayitlari");

            migrationBuilder.DropIndex(
                name: "IX_KullanilanParcalar_ServisKayitServisID",
                table: "KullanilanParcalar");

            migrationBuilder.DropIndex(
                name: "IX_KullanilanParcalar_YedekParcaParcaID",
                table: "KullanilanParcalar");

            migrationBuilder.DropColumn(
                name: "ServisKayitServisID",
                table: "KullanilanParcalar");

            migrationBuilder.DropColumn(
                name: "YedekParcaParcaID",
                table: "KullanilanParcalar");

            migrationBuilder.InsertData(
                table: "Personel",
                columns: new[] { "PersonelID", "Ad", "AktifMi", "Email", "KayitTarihi", "KullaniciAdi", "Pozisyon", "Sifre", "Soyad", "Telefon" },
                values: new object[] { 1, "Admin", true, "admin@teknikservis.com", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin", "Yönetici", "1234", "User", "5554443322" });

            migrationBuilder.CreateIndex(
                name: "IX_KullanilanParcalar_ParcaID",
                table: "KullanilanParcalar",
                column: "ParcaID");

            migrationBuilder.AddForeignKey(
                name: "FK_KullanilanParcalar_YedekParcalar_ParcaID",
                table: "KullanilanParcalar",
                column: "ParcaID",
                principalTable: "YedekParcalar",
                principalColumn: "ParcaID");

            migrationBuilder.AddForeignKey(
                name: "FK_ServisKayitlari_Personel_PersonelID",
                table: "ServisKayitlari",
                column: "PersonelID",
                principalTable: "Personel",
                principalColumn: "PersonelID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KullanilanParcalar_YedekParcalar_ParcaID",
                table: "KullanilanParcalar");

            migrationBuilder.DropForeignKey(
                name: "FK_ServisKayitlari_Personel_PersonelID",
                table: "ServisKayitlari");

            migrationBuilder.DropIndex(
                name: "IX_KullanilanParcalar_ParcaID",
                table: "KullanilanParcalar");

            migrationBuilder.DeleteData(
                table: "Personel",
                keyColumn: "PersonelID",
                keyValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "ServisKayitServisID",
                table: "KullanilanParcalar",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "YedekParcaParcaID",
                table: "KullanilanParcalar",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_KullanilanParcalar_ServisKayitServisID",
                table: "KullanilanParcalar",
                column: "ServisKayitServisID");

            migrationBuilder.CreateIndex(
                name: "IX_KullanilanParcalar_YedekParcaParcaID",
                table: "KullanilanParcalar",
                column: "YedekParcaParcaID");

            migrationBuilder.AddForeignKey(
                name: "FK_KullanilanParcalar_ServisKayitlari_ServisKayitServisID",
                table: "KullanilanParcalar",
                column: "ServisKayitServisID",
                principalTable: "ServisKayitlari",
                principalColumn: "ServisID");

            migrationBuilder.AddForeignKey(
                name: "FK_KullanilanParcalar_YedekParcalar_YedekParcaParcaID",
                table: "KullanilanParcalar",
                column: "YedekParcaParcaID",
                principalTable: "YedekParcalar",
                principalColumn: "ParcaID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServisKayitlari_Personel_PersonelID",
                table: "ServisKayitlari",
                column: "PersonelID",
                principalTable: "Personel",
                principalColumn: "PersonelID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
