using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp4.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Subjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Teacher = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Subjects__3214EC078CA34AD8", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Wizards",
                columns: table => new
                {
                    WizardId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    House = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BloodStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true, defaultValue: "Unknown")
                        .Annotation("Relational:DefaultConstraintName", "DF_Wizards_BloodStatus")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Wizards__EB46AA852B9B7841", x => x.WizardId);
                });

            migrationBuilder.CreateTable(
                name: "HousePoints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WizardID = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false),
                    DateRecorded = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__HousePoi__3214EC07DEDE5BE4", x => x.Id);
                    table.ForeignKey(
                        name: "FK__HousePoin__Subje__66603565",
                        column: x => x.SubjectId,
                        principalTable: "Subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__HousePoin__Wizar__656C112C",
                        column: x => x.WizardID,
                        principalTable: "Wizards",
                        principalColumn: "WizardId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Wands",
                columns: table => new
                {
                    WandId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CoreMaterial = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Length = table.Column<decimal>(type: "decimal(4,1)", nullable: false),
                    WizardID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Wands__BB49E3C8EBC8F560", x => x.WandId);
                    table.ForeignKey(
                        name: "FK_Wands_Wizards_WizardID",
                        column: x => x.WizardID,
                        principalTable: "Wizards",
                        principalColumn: "WizardId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HousePoints_SubjectId",
                table: "HousePoints",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_HousePoints_WizardID",
                table: "HousePoints",
                column: "WizardID");

            migrationBuilder.CreateIndex(
                name: "UQ_Wands_WizardID",
                table: "Wands",
                column: "WizardID",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HousePoints");

            migrationBuilder.DropTable(
                name: "Wands");

            migrationBuilder.DropTable(
                name: "Subjects");

            migrationBuilder.DropTable(
                name: "Wizards");
        }
    }
}
