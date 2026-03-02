using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Neo_Sites.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Aksessuar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rasm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nomi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Turi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dioptriya = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Miqdor = table.Column<int>(type: "int", nullable: false),
                    Narx = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Izoh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aksessuar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Antikompyuter",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rasm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nomi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Turi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dioptriya = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Miqdor = table.Column<int>(type: "int", nullable: false),
                    Narx = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Izoh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Antikompyuter", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Archives",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Filial = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserFullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsPdfDownloaded = table.Column<bool>(type: "bit", nullable: false),
                    IsTelegramShared = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Archives", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Feedbacks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Feedbacks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Gatoviy",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Narx = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Nomi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dioptriya = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Miqdor = table.Column<int>(type: "int", nullable: false),
                    Izoh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Filial = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gatoviy", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kapliyalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rasm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nomi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Turi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dioptriya = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Miqdor = table.Column<int>(type: "int", nullable: false),
                    Narx = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Izoh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kapliyalar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Opravalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rasm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nomi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Turi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dioptriya = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Miqdor = table.Column<int>(type: "int", nullable: false),
                    Narx = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Izoh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Opravalar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Narx = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Dioptriya = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Miqdor = table.Column<int>(type: "int", nullable: false),
                    Izoh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Filial = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsSent = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rangli",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rasm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nomi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Turi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dioptriya = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Miqdor = table.Column<int>(type: "int", nullable: false),
                    Narx = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Izoh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rangli", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rangsiz",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rasm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nomi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Turi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dioptriya = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Miqdor = table.Column<int>(type: "int", nullable: false),
                    Narx = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Izoh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rangsiz", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TelegramChats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChatId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TelegramChats", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Parol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ArchiveItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dioptriya = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Miqdor = table.Column<int>(type: "int", nullable: false),
                    Izoh = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ArchiveId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArchiveItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArchiveItems_Archives_ArchiveId",
                        column: x => x.ArchiveId,
                        principalTable: "Archives",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArchiveItems_ArchiveId",
                table: "ArchiveItems",
                column: "ArchiveId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Aksessuar");

            migrationBuilder.DropTable(
                name: "Antikompyuter");

            migrationBuilder.DropTable(
                name: "ArchiveItems");

            migrationBuilder.DropTable(
                name: "Feedbacks");

            migrationBuilder.DropTable(
                name: "Gatoviy");

            migrationBuilder.DropTable(
                name: "Kapliyalar");

            migrationBuilder.DropTable(
                name: "Opravalar");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Rangli");

            migrationBuilder.DropTable(
                name: "Rangsiz");

            migrationBuilder.DropTable(
                name: "TelegramChats");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Archives");
        }
    }
}
