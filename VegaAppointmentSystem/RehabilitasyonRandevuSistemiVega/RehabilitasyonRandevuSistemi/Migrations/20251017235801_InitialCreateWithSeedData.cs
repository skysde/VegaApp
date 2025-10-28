using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RehabilitasyonRandevuSistemi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateWithSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GelirKategorileri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RenkKodu = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    SistemVarsayilaniMi = table.Column<bool>(type: "bit", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GelirKategorileri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GiderKategorileri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RenkKodu = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    SistemVarsayilaniMi = table.Column<bool>(type: "bit", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiderKategorileri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roller",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roller", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Gelirler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Aciklama = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GelirKategorisiId = table.Column<int>(type: "int", nullable: false),
                    ReferansNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Not = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gelirler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Gelirler_GelirKategorileri_GelirKategorisiId",
                        column: x => x.GelirKategorisiId,
                        principalTable: "GelirKategorileri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Giderler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Aciklama = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GiderKategorisiId = table.Column<int>(type: "int", nullable: false),
                    FaturaNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OdendiMi = table.Column<bool>(type: "bit", nullable: false),
                    OdemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Not = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Giderler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Giderler_GiderKategorileri_GiderKategorisiId",
                        column: x => x.GiderKategorisiId,
                        principalTable: "GiderKategorileri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciAdi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ParolaHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    AdSoyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Eposta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    RolId = table.Column<int>(type: "int", nullable: false),
                    ProfilResmiYolu = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    KilitliMi = table.Column<bool>(type: "bit", nullable: false),
                    HataliGirisSayisi = table.Column<int>(type: "int", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonGirisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KullaniciGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Kullanicilar_Roller_RolId",
                        column: x => x.RolId,
                        principalTable: "Roller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Doktorlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UzmanlikAlani = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    HastaneKurum = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TcKimlikNo = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: true),
                    Adres = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Sehir = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Ilce = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PostaKodu = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Fotograf = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Not = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doktorlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Doktorlar_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Doktorlar_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Personeller",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TcKimlikNo = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: true),
                    DogumTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DogumYeri = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Cinsiyet = table.Column<int>(type: "int", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Eposta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Adres = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Sehir = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Ilce = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PostaKodu = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Fotograf = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PersonelKategorisi = table.Column<int>(type: "int", nullable: false),
                    Pozisyon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Departman = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IseBaslamaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IstenAyrilmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AyrilmaNedeniKategorisi = table.Column<int>(type: "int", nullable: true),
                    AyrilmaDetayi = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    KurumdanAyrildiMi = table.Column<bool>(type: "bit", nullable: false),
                    Maas = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SonMaasTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CalismaSekli = table.Column<int>(type: "int", nullable: true),
                    HaftalikCalismaSaati = table.Column<int>(type: "int", nullable: true),
                    CalismaSaatleri = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CalismaGunleri = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ToplamDevamsizlik = table.Column<int>(type: "int", nullable: false),
                    ToplamGecikme = table.Column<int>(type: "int", nullable: false),
                    SonDevamsizlikTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SonDevamsizlikNedeni = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ToplamIzinHakki = table.Column<int>(type: "int", nullable: false),
                    KullanilanIzin = table.Column<int>(type: "int", nullable: false),
                    KalanIzin = table.Column<int>(type: "int", nullable: false),
                    SonIzinTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SonIzinNedeni = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Not = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personeller", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Personeller_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Personeller_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UzmanlikAlaniKategorileri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Siralama = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UzmanlikAlaniKategorileri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UzmanlikAlaniKategorileri_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UzmanlikAlaniKategorileri_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PersonelDevamsizliklar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonelId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DevamsizlikTuru = table.Column<int>(type: "int", nullable: false),
                    Nedeni = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MazeretliMi = table.Column<bool>(type: "bit", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Not = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PersonelId1 = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonelDevamsizliklar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonelDevamsizliklar_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PersonelDevamsizliklar_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonelDevamsizliklar_Personeller_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PersonelDevamsizliklar_Personeller_PersonelId1",
                        column: x => x.PersonelId1,
                        principalTable: "Personeller",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PersonelIzinler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonelId = table.Column<int>(type: "int", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IzinTuru = table.Column<int>(type: "int", nullable: false),
                    Nedeni = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PersonelId1 = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonelIzinler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonelIzinler_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PersonelIzinler_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonelIzinler_Personeller_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PersonelIzinler_Personeller_PersonelId1",
                        column: x => x.PersonelId1,
                        principalTable: "Personeller",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PersonelMaaslar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonelId = table.Column<int>(type: "int", nullable: false),
                    MaasTutari = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaasTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaasDonemi = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    OdemeSekli = table.Column<int>(type: "int", nullable: true),
                    OdendiMi = table.Column<bool>(type: "bit", nullable: false),
                    OdemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PersonelId1 = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonelMaaslar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonelMaaslar_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PersonelMaaslar_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonelMaaslar_Personeller_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PersonelMaaslar_Personeller_PersonelId1",
                        column: x => x.PersonelId1,
                        principalTable: "Personeller",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Terapistler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UzmanlikAlaniKategorisiId = table.Column<int>(type: "int", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TcKimlikNo = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: true),
                    DogumTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DogumYeri = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Cinsiyet = table.Column<int>(type: "int", nullable: false),
                    MezunOlduguOkul = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Bolum = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MezuniyetYili = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LisansDerecesi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Sertifikalar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CalistigiYerler = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IseBaslamaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Pozisyon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Adres = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Sehir = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Ilce = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PostaKodu = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Fotograf = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Maas = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    Not = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    KurumdanAyrildiMi = table.Column<bool>(type: "bit", nullable: false),
                    AyrilmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AyrilmaNedeniKategorisi = table.Column<int>(type: "int", nullable: true),
                    AyrilmaDetayi = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    KullaniciId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Terapistler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Terapistler_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Terapistler_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Terapistler_UzmanlikAlaniKategorileri_UzmanlikAlaniKategorisiId",
                        column: x => x.UzmanlikAlaniKategorisiId,
                        principalTable: "UzmanlikAlaniKategorileri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Danisanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DogumTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Cinsiyet = table.Column<int>(type: "int", nullable: false),
                    TcKimlikNo = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: true),
                    DogumYeri = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EgitimDurumu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Okul = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AnneAdi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BabaAdi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VeliAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IkinciTelefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Adres = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Sehir = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Ilce = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AnaTani = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TaniDetaylari = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TaniTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkSaglikBilgileri = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    EngelDurumu = table.Column<bool>(type: "bit", nullable: false),
                    EngelTuru = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EngelOrani = table.Column<int>(type: "int", nullable: true),
                    KullandigiIlaclar = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IlacDozlari = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IlacYanEtkileri = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AlerjikReaksiyonlar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IlacKullanimiAktifMi = table.Column<bool>(type: "bit", nullable: false),
                    Fotograf = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Not = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Ucret = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    Bakiye = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    KurumdanAyrildiMi = table.Column<bool>(type: "bit", nullable: false),
                    AyrilmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AyrilmaNedeniKategorisi = table.Column<int>(type: "int", nullable: true),
                    AyrilmaDetayi = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    DanisanTipi = table.Column<int>(type: "int", nullable: false),
                    DevamliDanisanOlmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DegerlendirmeNotlari = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Danisanlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Danisanlar_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Danisanlar_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Danisanlar_Terapistler_TerapistId",
                        column: x => x.TerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TerapistDevamsizliklar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DevamsizlikTuru = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MazeretliMi = table.Column<bool>(type: "bit", nullable: false),
                    Not = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TerapistDevamsizliklar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TerapistDevamsizliklar_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TerapistDevamsizliklar_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TerapistDevamsizliklar_Terapistler_TerapistId",
                        column: x => x.TerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TerapistIzinBildirimleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    EtkilenenRandevuSayisi = table.Column<int>(type: "int", nullable: false),
                    IzinBaslangic = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IzinBitis = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Mesaj = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Okundu = table.Column<bool>(type: "bit", nullable: false),
                    OkunmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EkNotlar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TerapistIzinBildirimleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TerapistIzinBildirimleri_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TerapistIzinBildirimleri_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TerapistIzinBildirimleri_Terapistler_TerapistId",
                        column: x => x.TerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TerapistIzinler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IzinTuru = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TerapistIzinler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TerapistIzinler_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TerapistIzinler_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TerapistIzinler_Terapistler_TerapistId",
                        column: x => x.TerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TerapistMaaslar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    Miktar = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    OdemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Donem = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    OdemeSekli = table.Column<int>(type: "int", nullable: true),
                    OdendiMi = table.Column<bool>(type: "bit", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Not = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TerapistMaaslar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TerapistMaaslar_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TerapistMaaslar_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TerapistMaaslar_Terapistler_TerapistId",
                        column: x => x.TerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AileToplantilari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    ToplantiTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToplantiKonusu = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Katilimcilar = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    KonusulanKonular = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    AlinanKararlar = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SonrakiAdimlar = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Notlar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ToplantiSuresi = table.Column<int>(type: "int", nullable: true),
                    ToplantiYeri = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AileToplantilari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AileToplantilari_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AileToplantilari_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AileToplantilari_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DanisanDevamsizliklar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DevamsizlikTuru = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MazeretliMi = table.Column<bool>(type: "bit", nullable: false),
                    Not = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DanisanId1 = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanisanDevamsizliklar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DanisanDevamsizliklar_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanisanDevamsizliklar_Danisanlar_DanisanId1",
                        column: x => x.DanisanId1,
                        principalTable: "Danisanlar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DanisanDevamsizliklar_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DanisanDevamsizliklar_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DanisanGelisimRaporlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    RaporTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RaporDonemi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    GenelGelisimDurumu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Hedefler = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    UlasilanHedefler = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DevamEdenHedefler = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    YeniHedefler = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Oneriler = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    VeliOnerileri = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ToplamSeansSayisi = table.Column<int>(type: "int", nullable: false),
                    KatildigiSeansSayisi = table.Column<int>(type: "int", nullable: false),
                    DevamsizlikSayisi = table.Column<int>(type: "int", nullable: false),
                    MazeretliDevamsizlik = table.Column<int>(type: "int", nullable: false),
                    MazeretsizDevamsizlik = table.Column<int>(type: "int", nullable: false),
                    DevamOrani = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    SosyalGelisimPuani = table.Column<int>(type: "int", nullable: true),
                    MotorGelisimPuani = table.Column<int>(type: "int", nullable: true),
                    DilGelisimPuani = table.Column<int>(type: "int", nullable: true),
                    BilisselGelisimPuani = table.Column<int>(type: "int", nullable: true),
                    GenelGelisimPuani = table.Column<int>(type: "int", nullable: true),
                    GelisimNotlari = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanisanGelisimRaporlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DanisanGelisimRaporlari_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DanisanGelisimRaporlari_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DanisanGelisimRaporlari_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DanisanTerapistDegisiklikLoglar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    EskiTerapistId = table.Column<int>(type: "int", nullable: false),
                    YeniTerapistId = table.Column<int>(type: "int", nullable: false),
                    Secenek = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DegisiklikTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DegisiklikNotu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AktarilanRandevuSayisi = table.Column<int>(type: "int", nullable: false),
                    IptalEdilenRandevuSayisi = table.Column<int>(type: "int", nullable: false),
                    Basarili = table.Column<bool>(type: "bit", nullable: false),
                    HataDetaylari = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanisanTerapistDegisiklikLoglar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DanisanTerapistDegisiklikLoglar_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DanisanTerapistDegisiklikLoglar_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DanisanTerapistDegisiklikLoglar_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DanisanTerapistDegisiklikLoglar_Terapistler_EskiTerapistId",
                        column: x => x.EskiTerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DanisanTerapistDegisiklikLoglar_Terapistler_YeniTerapistId",
                        column: x => x.YeniTerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DegerlendirmeFormlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    DegerlendirmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DegerlendirmeTuru = table.Column<int>(type: "int", nullable: false),
                    GozlemNotlari = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    GucluYonler = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    GelismeAlanlari = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    OnerilerVeHedefler = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    AileBilgilendirme = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SonrakiAdimlar = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DevamliDanisanOlabilirMi = table.Column<bool>(type: "bit", nullable: false),
                    DevamliDanisanYapilmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GenelPuan = table.Column<int>(type: "int", nullable: true),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    EkNotlar = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DegerlendirmeFormlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DegerlendirmeFormlari_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DegerlendirmeFormlari_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DegerlendirmeFormlari_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DegerlendirmeFormlari_Terapistler_TerapistId",
                        column: x => x.TerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DoktorRaporlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    RaporNumarasi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RaporTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RaporTuru = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AnaTani = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TaniDetaylari = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    TaniTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EngelTuru = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EngelOrani = table.Column<int>(type: "int", nullable: true),
                    RehabilitasyonBaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RehabilitasyonBitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UygulananTerapiler = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    KullanilanIlaclar = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SeansSayisiVeSikligi = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    MevcutDurumDegerlendirmesi = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    GelisimAlanlari = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ZorlukAlanlari = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    KullandigiIlaclar = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IlacDozlari = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DigerTedaviler = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Oneriler = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    TakipOnerileri = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AileOnerileri = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RaporDurumu = table.Column<int>(type: "int", nullable: false),
                    Notlar = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: false),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    RaporIcerigi = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: false),
                    ToplamSeansSayisi = table.Column<int>(type: "int", nullable: false),
                    KatilimSaglananSeansSayisi = table.Column<int>(type: "int", nullable: false),
                    KatilimOrani = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    RedNedeni = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DanisanId1 = table.Column<int>(type: "int", nullable: true),
                    DoktorId = table.Column<int>(type: "int", nullable: true),
                    TerapistId1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoktorRaporlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoktorRaporlari_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DoktorRaporlari_Danisanlar_DanisanId1",
                        column: x => x.DanisanId1,
                        principalTable: "Danisanlar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DoktorRaporlari_Doktorlar_DoktorId",
                        column: x => x.DoktorId,
                        principalTable: "Doktorlar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DoktorRaporlari_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DoktorRaporlari_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DoktorRaporlari_Terapistler_TerapistId",
                        column: x => x.TerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DoktorRaporlari_Terapistler_TerapistId1",
                        column: x => x.TerapistId1,
                        principalTable: "Terapistler",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Randevular",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: true),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    UzmanlikAlaniKategorisiId = table.Column<int>(type: "int", nullable: true),
                    GrupSeansiMi = table.Column<bool>(type: "bit", nullable: false),
                    MaksimumKatilimci = table.Column<int>(type: "int", nullable: true),
                    GrupSuresi = table.Column<int>(type: "int", nullable: true),
                    TekrarlayanRandevuGrupId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TekrarlayanMi = table.Column<bool>(type: "bit", nullable: false),
                    TekrarPeriyodu = table.Column<int>(type: "int", nullable: true),
                    TekrarSayisi = table.Column<int>(type: "int", nullable: true),
                    TekrarSiraNo = table.Column<int>(type: "int", nullable: true),
                    AnaTekrarRandevuId = table.Column<int>(type: "int", nullable: true),
                    YerineOlusturulanRandevuId = table.Column<int>(type: "int", nullable: true),
                    Baslangic = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Bitis = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RandevuDurumu = table.Column<int>(type: "int", nullable: false),
                    Not = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IptalNedeni = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Ucret = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    OdemeAlindi = table.Column<bool>(type: "bit", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    DegisiklikLogu = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Randevular", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Randevular_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Randevular_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Randevular_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Randevular_Randevular_AnaTekrarRandevuId",
                        column: x => x.AnaTekrarRandevuId,
                        principalTable: "Randevular",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Randevular_Randevular_YerineOlusturulanRandevuId",
                        column: x => x.YerineOlusturulanRandevuId,
                        principalTable: "Randevular",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Randevular_Terapistler_TerapistId",
                        column: x => x.TerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Randevular_UzmanlikAlaniKategorileri_UzmanlikAlaniKategorisiId",
                        column: x => x.UzmanlikAlaniKategorisiId,
                        principalTable: "UzmanlikAlaniKategorileri",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DanisanDoktorlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    DoktorId = table.Column<int>(type: "int", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TakipNotu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OzelNotlar = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    DoktorRaporuId = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanisanDoktorlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DanisanDoktorlar_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanisanDoktorlar_DoktorRaporlari_DoktorRaporuId",
                        column: x => x.DoktorRaporuId,
                        principalTable: "DoktorRaporlari",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DanisanDoktorlar_Doktorlar_DoktorId",
                        column: x => x.DoktorId,
                        principalTable: "Doktorlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DanisanDoktorlar_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DanisanDoktorlar_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "GrupSeansiKatilimcilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RandevuId = table.Column<int>(type: "int", nullable: false),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    Ucret = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    OdemeAlindi = table.Column<bool>(type: "bit", nullable: false),
                    OdemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Not = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    KatildiMi = table.Column<bool>(type: "bit", nullable: false),
                    KatilimTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: false),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GrupSeansiKatilimcilar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GrupSeansiKatilimcilar_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GrupSeansiKatilimcilar_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GrupSeansiKatilimcilar_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GrupSeansiKatilimcilar_Randevular_RandevuId",
                        column: x => x.RandevuId,
                        principalTable: "Randevular",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Odemeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RandevuId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OdemeAlindi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Odemeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Odemeler_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Odemeler_Randevular_RandevuId",
                        column: x => x.RandevuId,
                        principalTable: "Randevular",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RandevuAktarimLoglar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RandevuId = table.Column<int>(type: "int", nullable: false),
                    EskiTerapistId = table.Column<int>(type: "int", nullable: false),
                    YeniTerapistId = table.Column<int>(type: "int", nullable: false),
                    AktaranKullaniciId = table.Column<int>(type: "int", nullable: false),
                    AktarimTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AktarimNotu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RandevuAktarimLoglar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RandevuAktarimLoglar_Kullanicilar_AktaranKullaniciId",
                        column: x => x.AktaranKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RandevuAktarimLoglar_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RandevuAktarimLoglar_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RandevuAktarimLoglar_Randevular_RandevuId",
                        column: x => x.RandevuId,
                        principalTable: "Randevular",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RandevuAktarimLoglar_Terapistler_EskiTerapistId",
                        column: x => x.EskiTerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RandevuAktarimLoglar_Terapistler_YeniTerapistId",
                        column: x => x.YeniTerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SeansNotlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RandevuId = table.Column<int>(type: "int", nullable: false),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    Not = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Hedefler = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Ilerleme = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SonrakiPlan = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Etiketler = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SeansDegerlendirmesi = table.Column<int>(type: "int", nullable: true),
                    DanisanKatilimi = table.Column<bool>(type: "bit", nullable: false),
                    SeansTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    DanisanId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SeansNotlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SeansNotlari_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SeansNotlari_Randevular_RandevuId",
                        column: x => x.RandevuId,
                        principalTable: "Randevular",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SeansNotlari_Terapistler_TerapistId",
                        column: x => x.TerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EvOdevleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SeansNotuId = table.Column<int>(type: "int", nullable: true),
                    TerapistId = table.Column<int>(type: "int", nullable: false),
                    DanisanId = table.Column<int>(type: "int", nullable: false),
                    Baslik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    VerilisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TeslimTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    DosyaYolu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DosyaAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DosyaTuru = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DosyaBoyutu = table.Column<long>(type: "bigint", nullable: true),
                    TerapistNotu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Degerlendirme = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: false),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    DanisanId1 = table.Column<int>(type: "int", nullable: true),
                    TerapistId1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvOdevleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EvOdevleri_Danisanlar_DanisanId",
                        column: x => x.DanisanId,
                        principalTable: "Danisanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EvOdevleri_Danisanlar_DanisanId1",
                        column: x => x.DanisanId1,
                        principalTable: "Danisanlar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EvOdevleri_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EvOdevleri_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EvOdevleri_SeansNotlari_SeansNotuId",
                        column: x => x.SeansNotuId,
                        principalTable: "SeansNotlari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_EvOdevleri_Terapistler_TerapistId",
                        column: x => x.TerapistId,
                        principalTable: "Terapistler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EvOdevleri_Terapistler_TerapistId1",
                        column: x => x.TerapistId1,
                        principalTable: "Terapistler",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EvOdeviDosyalari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EvOdeviId = table.Column<int>(type: "int", nullable: false),
                    DosyaAdi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DosyaYolu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DosyaTuru = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DosyaBoyutu = table.Column<long>(type: "bigint", nullable: true),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellenmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturanKullaniciId = table.Column<int>(type: "int", nullable: false),
                    GuncelleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvOdeviDosyalari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EvOdeviDosyalari_EvOdevleri_EvOdeviId",
                        column: x => x.EvOdeviId,
                        principalTable: "EvOdevleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EvOdeviDosyalari_Kullanicilar_GuncelleyenKullaniciId",
                        column: x => x.GuncelleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EvOdeviDosyalari_Kullanicilar_OlusturanKullaniciId",
                        column: x => x.OlusturanKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Roller",
                columns: new[] { "Id", "Aciklama", "Ad", "AktifMi", "GuncellenmeTarihi", "GuncelleyenKullaniciId", "KayitTarihi", "OlusturanKullaniciId", "OlusturmaTarihi" },
                values: new object[,]
                {
                    { 1, "Sistem yöneticisi", "Admin", true, null, null, new DateTime(2025, 10, 18, 2, 58, 0, 933, DateTimeKind.Local).AddTicks(6553), null, new DateTime(2025, 10, 18, 2, 58, 0, 933, DateTimeKind.Local).AddTicks(6594) },
                    { 2, "Yetkili kullanıcı", "Yetkili", true, null, null, new DateTime(2025, 10, 18, 2, 58, 0, 933, DateTimeKind.Local).AddTicks(6596), null, new DateTime(2025, 10, 18, 2, 58, 0, 933, DateTimeKind.Local).AddTicks(6597) },
                    { 3, "Terapist", "Terapist", true, null, null, new DateTime(2025, 10, 18, 2, 58, 0, 933, DateTimeKind.Local).AddTicks(6598), null, new DateTime(2025, 10, 18, 2, 58, 0, 933, DateTimeKind.Local).AddTicks(6599) }
                });

            migrationBuilder.InsertData(
                table: "Kullanicilar",
                columns: new[] { "Id", "AdSoyad", "AktifMi", "Eposta", "GuncellenmeTarihi", "GuncelleyenKullaniciId", "HataliGirisSayisi", "KayitTarihi", "KilitliMi", "KullaniciAdi", "KullaniciGuid", "OlusturanKullaniciId", "OlusturmaTarihi", "ParolaHash", "ProfilResmiYolu", "RolId", "SonGirisTarihi", "Telefon" },
                values: new object[] { 1, "Sistem Yöneticisi", true, "admin@rehabilitasyon.com", null, null, 0, new DateTime(2025, 10, 18, 2, 58, 0, 933, DateTimeKind.Local).AddTicks(7117), false, "admin", new Guid("6e66c9c9-c48d-4b5c-8414-14a133c08df5"), null, new DateTime(2025, 10, 18, 2, 58, 1, 46, DateTimeKind.Local).AddTicks(816), "$2a$11$sz2rw7qhbW8Tj8k0cRWYPObWKIokD92O7xKXi.BujWXzRqPuKEuLm", null, 1, null, null });

            migrationBuilder.CreateIndex(
                name: "IX_AileToplantilari_DanisanId",
                table: "AileToplantilari",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_AileToplantilari_GuncelleyenKullaniciId",
                table: "AileToplantilari",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_AileToplantilari_OlusturanKullaniciId",
                table: "AileToplantilari",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_AileToplantilari_OlusturmaTarihi",
                table: "AileToplantilari",
                column: "OlusturmaTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_AileToplantilari_ToplantiTarihi",
                table: "AileToplantilari",
                column: "ToplantiTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanDevamsizliklar_DanisanId_Tarih",
                table: "DanisanDevamsizliklar",
                columns: new[] { "DanisanId", "Tarih" });

            migrationBuilder.CreateIndex(
                name: "IX_DanisanDevamsizliklar_DanisanId1",
                table: "DanisanDevamsizliklar",
                column: "DanisanId1");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanDevamsizliklar_DevamsizlikTuru",
                table: "DanisanDevamsizliklar",
                column: "DevamsizlikTuru");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanDevamsizliklar_GuncelleyenKullaniciId",
                table: "DanisanDevamsizliklar",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanDevamsizliklar_OlusturanKullaniciId",
                table: "DanisanDevamsizliklar",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanDoktorlar_DanisanId",
                table: "DanisanDoktorlar",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanDoktorlar_DoktorId",
                table: "DanisanDoktorlar",
                column: "DoktorId");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanDoktorlar_DoktorRaporuId",
                table: "DanisanDoktorlar",
                column: "DoktorRaporuId");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanDoktorlar_GuncelleyenKullaniciId",
                table: "DanisanDoktorlar",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanDoktorlar_OlusturanKullaniciId",
                table: "DanisanDoktorlar",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanGelisimRaporlari_DanisanId",
                table: "DanisanGelisimRaporlari",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanGelisimRaporlari_GuncelleyenKullaniciId",
                table: "DanisanGelisimRaporlari",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanGelisimRaporlari_OlusturanKullaniciId",
                table: "DanisanGelisimRaporlari",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanGelisimRaporlari_OlusturmaTarihi",
                table: "DanisanGelisimRaporlari",
                column: "OlusturmaTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanGelisimRaporlari_RaporTarihi",
                table: "DanisanGelisimRaporlari",
                column: "RaporTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_Danisanlar_AdSoyad",
                table: "Danisanlar",
                column: "AdSoyad");

            migrationBuilder.CreateIndex(
                name: "IX_Danisanlar_Email_Unique",
                table: "Danisanlar",
                column: "Email",
                unique: true,
                filter: "Email IS NOT NULL AND Email != ''");

            migrationBuilder.CreateIndex(
                name: "IX_Danisanlar_GuncelleyenKullaniciId",
                table: "Danisanlar",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Danisanlar_KurumdanAyrildiMi",
                table: "Danisanlar",
                column: "KurumdanAyrildiMi");

            migrationBuilder.CreateIndex(
                name: "IX_Danisanlar_OlusturanKullaniciId",
                table: "Danisanlar",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Danisanlar_TcKimlikNo_Unique",
                table: "Danisanlar",
                column: "TcKimlikNo",
                unique: true,
                filter: "TcKimlikNo IS NOT NULL AND TcKimlikNo != ''");

            migrationBuilder.CreateIndex(
                name: "IX_Danisanlar_Telefon_Unique",
                table: "Danisanlar",
                column: "Telefon",
                unique: true,
                filter: "Telefon IS NOT NULL AND Telefon != ''");

            migrationBuilder.CreateIndex(
                name: "IX_Danisanlar_TerapistId",
                table: "Danisanlar",
                column: "TerapistId");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanTerapistDegisiklikLoglar_DanisanId",
                table: "DanisanTerapistDegisiklikLoglar",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanTerapistDegisiklikLoglar_EskiTerapistId",
                table: "DanisanTerapistDegisiklikLoglar",
                column: "EskiTerapistId");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanTerapistDegisiklikLoglar_GuncelleyenKullaniciId",
                table: "DanisanTerapistDegisiklikLoglar",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanTerapistDegisiklikLoglar_OlusturanKullaniciId",
                table: "DanisanTerapistDegisiklikLoglar",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_DanisanTerapistDegisiklikLoglar_YeniTerapistId",
                table: "DanisanTerapistDegisiklikLoglar",
                column: "YeniTerapistId");

            migrationBuilder.CreateIndex(
                name: "IX_DegerlendirmeFormlari_DanisanId",
                table: "DegerlendirmeFormlari",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_DegerlendirmeFormlari_GuncelleyenKullaniciId",
                table: "DegerlendirmeFormlari",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_DegerlendirmeFormlari_OlusturanKullaniciId",
                table: "DegerlendirmeFormlari",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_DegerlendirmeFormlari_TerapistId",
                table: "DegerlendirmeFormlari",
                column: "TerapistId");

            migrationBuilder.CreateIndex(
                name: "IX_Doktorlar_GuncelleyenKullaniciId",
                table: "Doktorlar",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Doktorlar_OlusturanKullaniciId",
                table: "Doktorlar",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_DoktorRaporlari_DanisanId",
                table: "DoktorRaporlari",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_DoktorRaporlari_DanisanId1",
                table: "DoktorRaporlari",
                column: "DanisanId1");

            migrationBuilder.CreateIndex(
                name: "IX_DoktorRaporlari_DoktorId",
                table: "DoktorRaporlari",
                column: "DoktorId");

            migrationBuilder.CreateIndex(
                name: "IX_DoktorRaporlari_GuncelleyenKullaniciId",
                table: "DoktorRaporlari",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_DoktorRaporlari_OlusturanKullaniciId",
                table: "DoktorRaporlari",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_DoktorRaporlari_RaporNumarasi",
                table: "DoktorRaporlari",
                column: "RaporNumarasi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DoktorRaporlari_RaporTarihi",
                table: "DoktorRaporlari",
                column: "RaporTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_DoktorRaporlari_TerapistId",
                table: "DoktorRaporlari",
                column: "TerapistId");

            migrationBuilder.CreateIndex(
                name: "IX_DoktorRaporlari_TerapistId1",
                table: "DoktorRaporlari",
                column: "TerapistId1");

            migrationBuilder.CreateIndex(
                name: "IX_EvOdeviDosyalari_EvOdeviId",
                table: "EvOdeviDosyalari",
                column: "EvOdeviId");

            migrationBuilder.CreateIndex(
                name: "IX_EvOdeviDosyalari_GuncelleyenKullaniciId",
                table: "EvOdeviDosyalari",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_EvOdeviDosyalari_OlusturanKullaniciId",
                table: "EvOdeviDosyalari",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_EvOdevleri_DanisanId",
                table: "EvOdevleri",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_EvOdevleri_DanisanId1",
                table: "EvOdevleri",
                column: "DanisanId1");

            migrationBuilder.CreateIndex(
                name: "IX_EvOdevleri_GuncelleyenKullaniciId",
                table: "EvOdevleri",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_EvOdevleri_OlusturanKullaniciId",
                table: "EvOdevleri",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_EvOdevleri_SeansNotuId",
                table: "EvOdevleri",
                column: "SeansNotuId");

            migrationBuilder.CreateIndex(
                name: "IX_EvOdevleri_TerapistId",
                table: "EvOdevleri",
                column: "TerapistId");

            migrationBuilder.CreateIndex(
                name: "IX_EvOdevleri_TerapistId1",
                table: "EvOdevleri",
                column: "TerapistId1");

            migrationBuilder.CreateIndex(
                name: "IX_Gelirler_GelirKategorisiId",
                table: "Gelirler",
                column: "GelirKategorisiId");

            migrationBuilder.CreateIndex(
                name: "IX_Giderler_GiderKategorisiId",
                table: "Giderler",
                column: "GiderKategorisiId");

            migrationBuilder.CreateIndex(
                name: "IX_GrupSeansiKatilimcilar_DanisanId",
                table: "GrupSeansiKatilimcilar",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_GrupSeansiKatilimcilar_GuncelleyenKullaniciId",
                table: "GrupSeansiKatilimcilar",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_GrupSeansiKatilimcilar_OlusturanKullaniciId",
                table: "GrupSeansiKatilimcilar",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_GrupSeansiKatilimcilar_RandevuId",
                table: "GrupSeansiKatilimcilar",
                column: "RandevuId");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_Eposta",
                table: "Kullanicilar",
                column: "Eposta");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_KullaniciAdi",
                table: "Kullanicilar",
                column: "KullaniciAdi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_RolId",
                table: "Kullanicilar",
                column: "RolId");

            migrationBuilder.CreateIndex(
                name: "IX_Odemeler_DanisanId",
                table: "Odemeler",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_Odemeler_Odendi",
                table: "Odemeler",
                column: "OdemeAlindi");

            migrationBuilder.CreateIndex(
                name: "IX_Odemeler_RandevuId",
                table: "Odemeler",
                column: "RandevuId");

            migrationBuilder.CreateIndex(
                name: "IX_Odemeler_Tarih",
                table: "Odemeler",
                column: "Tarih");

            migrationBuilder.CreateIndex(
                name: "IX_PersonelDevamsizliklar_DevamsizlikTuru",
                table: "PersonelDevamsizliklar",
                column: "DevamsizlikTuru");

            migrationBuilder.CreateIndex(
                name: "IX_PersonelDevamsizliklar_GuncelleyenKullaniciId",
                table: "PersonelDevamsizliklar",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonelDevamsizliklar_OlusturanKullaniciId",
                table: "PersonelDevamsizliklar",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonelDevamsizliklar_PersonelId_Tarih",
                table: "PersonelDevamsizliklar",
                columns: new[] { "PersonelId", "Tarih" });

            migrationBuilder.CreateIndex(
                name: "IX_PersonelDevamsizliklar_PersonelId1",
                table: "PersonelDevamsizliklar",
                column: "PersonelId1");

            migrationBuilder.CreateIndex(
                name: "IX_PersonelIzinler_Durum",
                table: "PersonelIzinler",
                column: "Durum");

            migrationBuilder.CreateIndex(
                name: "IX_PersonelIzinler_GuncelleyenKullaniciId",
                table: "PersonelIzinler",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonelIzinler_OlusturanKullaniciId",
                table: "PersonelIzinler",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonelIzinler_PersonelId_BaslangicTarihi",
                table: "PersonelIzinler",
                columns: new[] { "PersonelId", "BaslangicTarihi" });

            migrationBuilder.CreateIndex(
                name: "IX_PersonelIzinler_PersonelId1",
                table: "PersonelIzinler",
                column: "PersonelId1");

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_Ad",
                table: "Personeller",
                column: "Ad");

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_Departman",
                table: "Personeller",
                column: "Departman");

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_GuncelleyenKullaniciId",
                table: "Personeller",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_OlusturanKullaniciId",
                table: "Personeller",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_PersonelKategorisi",
                table: "Personeller",
                column: "PersonelKategorisi");

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_Soyad",
                table: "Personeller",
                column: "Soyad");

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_TcKimlikNo_Unique",
                table: "Personeller",
                column: "TcKimlikNo",
                unique: true,
                filter: "TcKimlikNo IS NOT NULL AND TcKimlikNo != ''");

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_Telefon_Unique",
                table: "Personeller",
                column: "Telefon",
                unique: true,
                filter: "Telefon IS NOT NULL AND Telefon != ''");

            migrationBuilder.CreateIndex(
                name: "IX_PersonelMaaslar_GuncelleyenKullaniciId",
                table: "PersonelMaaslar",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonelMaaslar_OlusturanKullaniciId",
                table: "PersonelMaaslar",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonelMaaslar_PersonelId_MaasTarihi",
                table: "PersonelMaaslar",
                columns: new[] { "PersonelId", "MaasTarihi" });

            migrationBuilder.CreateIndex(
                name: "IX_PersonelMaaslar_PersonelId1",
                table: "PersonelMaaslar",
                column: "PersonelId1");

            migrationBuilder.CreateIndex(
                name: "IX_RandevuAktarimLoglar_AktaranKullaniciId",
                table: "RandevuAktarimLoglar",
                column: "AktaranKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_RandevuAktarimLoglar_EskiTerapistId",
                table: "RandevuAktarimLoglar",
                column: "EskiTerapistId");

            migrationBuilder.CreateIndex(
                name: "IX_RandevuAktarimLoglar_GuncelleyenKullaniciId",
                table: "RandevuAktarimLoglar",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_RandevuAktarimLoglar_OlusturanKullaniciId",
                table: "RandevuAktarimLoglar",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_RandevuAktarimLoglar_RandevuId",
                table: "RandevuAktarimLoglar",
                column: "RandevuId");

            migrationBuilder.CreateIndex(
                name: "IX_RandevuAktarimLoglar_YeniTerapistId",
                table: "RandevuAktarimLoglar",
                column: "YeniTerapistId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_AnaTekrarRandevuId",
                table: "Randevular",
                column: "AnaTekrarRandevuId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_Baslangic",
                table: "Randevular",
                column: "Baslangic");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_DanisanId_Baslangic",
                table: "Randevular",
                columns: new[] { "DanisanId", "Baslangic" });

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_GuncelleyenKullaniciId",
                table: "Randevular",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_OdemeAlindi",
                table: "Randevular",
                column: "OdemeAlindi");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_OlusturanKullaniciId",
                table: "Randevular",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_RandevuDurumu",
                table: "Randevular",
                column: "RandevuDurumu");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_TerapistId_Baslangic",
                table: "Randevular",
                columns: new[] { "TerapistId", "Baslangic" });

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_UzmanlikAlaniKategorisiId",
                table: "Randevular",
                column: "UzmanlikAlaniKategorisiId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_YerineOlusturulanRandevuId",
                table: "Randevular",
                column: "YerineOlusturulanRandevuId");

            migrationBuilder.CreateIndex(
                name: "IX_SeansNotlari_DanisanId",
                table: "SeansNotlari",
                column: "DanisanId");

            migrationBuilder.CreateIndex(
                name: "IX_SeansNotlari_RandevuId",
                table: "SeansNotlari",
                column: "RandevuId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SeansNotlari_TerapistId",
                table: "SeansNotlari",
                column: "TerapistId");

            migrationBuilder.CreateIndex(
                name: "IX_TerapistDevamsizliklar_DevamsizlikTuru",
                table: "TerapistDevamsizliklar",
                column: "DevamsizlikTuru");

            migrationBuilder.CreateIndex(
                name: "IX_TerapistDevamsizliklar_GuncelleyenKullaniciId",
                table: "TerapistDevamsizliklar",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_TerapistDevamsizliklar_OlusturanKullaniciId",
                table: "TerapistDevamsizliklar",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_TerapistDevamsizliklar_TerapistId_Tarih",
                table: "TerapistDevamsizliklar",
                columns: new[] { "TerapistId", "Tarih" });

            migrationBuilder.CreateIndex(
                name: "IX_TerapistIzinBildirimleri_GuncelleyenKullaniciId",
                table: "TerapistIzinBildirimleri",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_TerapistIzinBildirimleri_OlusturanKullaniciId",
                table: "TerapistIzinBildirimleri",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_TerapistIzinBildirimleri_TerapistId",
                table: "TerapistIzinBildirimleri",
                column: "TerapistId");

            migrationBuilder.CreateIndex(
                name: "IX_TerapistIzinler_Durum",
                table: "TerapistIzinler",
                column: "Durum");

            migrationBuilder.CreateIndex(
                name: "IX_TerapistIzinler_GuncelleyenKullaniciId",
                table: "TerapistIzinler",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_TerapistIzinler_OlusturanKullaniciId",
                table: "TerapistIzinler",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_TerapistIzinler_TerapistId_BaslangicTarihi",
                table: "TerapistIzinler",
                columns: new[] { "TerapistId", "BaslangicTarihi" });

            migrationBuilder.CreateIndex(
                name: "IX_Terapistler_AdSoyad",
                table: "Terapistler",
                column: "AdSoyad");

            migrationBuilder.CreateIndex(
                name: "IX_Terapistler_Email_Unique",
                table: "Terapistler",
                column: "Email",
                unique: true,
                filter: "Email IS NOT NULL AND Email != ''");

            migrationBuilder.CreateIndex(
                name: "IX_Terapistler_GuncelleyenKullaniciId",
                table: "Terapistler",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Terapistler_OlusturanKullaniciId",
                table: "Terapistler",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Terapistler_TcKimlikNo_Unique",
                table: "Terapistler",
                column: "TcKimlikNo",
                unique: true,
                filter: "TcKimlikNo IS NOT NULL AND TcKimlikNo != ''");

            migrationBuilder.CreateIndex(
                name: "IX_Terapistler_Telefon_Unique",
                table: "Terapistler",
                column: "Telefon",
                unique: true,
                filter: "Telefon IS NOT NULL AND Telefon != ''");

            migrationBuilder.CreateIndex(
                name: "IX_Terapistler_UzmanlikAlaniKategorisiId",
                table: "Terapistler",
                column: "UzmanlikAlaniKategorisiId");

            migrationBuilder.CreateIndex(
                name: "IX_TerapistMaaslar_GuncelleyenKullaniciId",
                table: "TerapistMaaslar",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_TerapistMaaslar_OlusturanKullaniciId",
                table: "TerapistMaaslar",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_TerapistMaaslar_TerapistId_OdemeTarihi",
                table: "TerapistMaaslar",
                columns: new[] { "TerapistId", "OdemeTarihi" });

            migrationBuilder.CreateIndex(
                name: "IX_UzmanlikAlaniKategorileri_GuncelleyenKullaniciId",
                table: "UzmanlikAlaniKategorileri",
                column: "GuncelleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_UzmanlikAlaniKategorileri_OlusturanKullaniciId",
                table: "UzmanlikAlaniKategorileri",
                column: "OlusturanKullaniciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AileToplantilari");

            migrationBuilder.DropTable(
                name: "DanisanDevamsizliklar");

            migrationBuilder.DropTable(
                name: "DanisanDoktorlar");

            migrationBuilder.DropTable(
                name: "DanisanGelisimRaporlari");

            migrationBuilder.DropTable(
                name: "DanisanTerapistDegisiklikLoglar");

            migrationBuilder.DropTable(
                name: "DegerlendirmeFormlari");

            migrationBuilder.DropTable(
                name: "EvOdeviDosyalari");

            migrationBuilder.DropTable(
                name: "Gelirler");

            migrationBuilder.DropTable(
                name: "Giderler");

            migrationBuilder.DropTable(
                name: "GrupSeansiKatilimcilar");

            migrationBuilder.DropTable(
                name: "Odemeler");

            migrationBuilder.DropTable(
                name: "PersonelDevamsizliklar");

            migrationBuilder.DropTable(
                name: "PersonelIzinler");

            migrationBuilder.DropTable(
                name: "PersonelMaaslar");

            migrationBuilder.DropTable(
                name: "RandevuAktarimLoglar");

            migrationBuilder.DropTable(
                name: "TerapistDevamsizliklar");

            migrationBuilder.DropTable(
                name: "TerapistIzinBildirimleri");

            migrationBuilder.DropTable(
                name: "TerapistIzinler");

            migrationBuilder.DropTable(
                name: "TerapistMaaslar");

            migrationBuilder.DropTable(
                name: "DoktorRaporlari");

            migrationBuilder.DropTable(
                name: "EvOdevleri");

            migrationBuilder.DropTable(
                name: "GelirKategorileri");

            migrationBuilder.DropTable(
                name: "GiderKategorileri");

            migrationBuilder.DropTable(
                name: "Personeller");

            migrationBuilder.DropTable(
                name: "Doktorlar");

            migrationBuilder.DropTable(
                name: "SeansNotlari");

            migrationBuilder.DropTable(
                name: "Randevular");

            migrationBuilder.DropTable(
                name: "Danisanlar");

            migrationBuilder.DropTable(
                name: "Terapistler");

            migrationBuilder.DropTable(
                name: "UzmanlikAlaniKategorileri");

            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "Roller");
        }
    }
}
