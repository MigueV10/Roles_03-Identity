using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _03_identity.Data.Migrations
{
    /// <inheritdoc />
    public partial class AlumnosEstadoShema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Alumnos_Persona_PersonasID",
                table: "Alumnos");

            migrationBuilder.DropIndex(
                name: "IX_Alumnos_PersonasID",
                table: "Alumnos");

            migrationBuilder.RenameColumn(
                name: "PersonasID",
                table: "Alumnos",
                newName: "Genero");

            migrationBuilder.AddColumn<string>(
                name: "Ap1",
                table: "Alumnos",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Ap2",
                table: "Alumnos",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CURP",
                table: "Alumnos",
                type: "nvarchar(18)",
                maxLength: 18,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EstadosR",
                table: "Alumnos",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaNacimiento",
                table: "Alumnos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Nombre",
                table: "Alumnos",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RFC10",
                table: "Alumnos",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RFCHomoClave",
                table: "Alumnos",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ap1",
                table: "Alumnos");

            migrationBuilder.DropColumn(
                name: "Ap2",
                table: "Alumnos");

            migrationBuilder.DropColumn(
                name: "CURP",
                table: "Alumnos");

            migrationBuilder.DropColumn(
                name: "EstadosR",
                table: "Alumnos");

            migrationBuilder.DropColumn(
                name: "FechaNacimiento",
                table: "Alumnos");

            migrationBuilder.DropColumn(
                name: "Nombre",
                table: "Alumnos");

            migrationBuilder.DropColumn(
                name: "RFC10",
                table: "Alumnos");

            migrationBuilder.DropColumn(
                name: "RFCHomoClave",
                table: "Alumnos");

            migrationBuilder.RenameColumn(
                name: "Genero",
                table: "Alumnos",
                newName: "PersonasID");

            migrationBuilder.CreateIndex(
                name: "IX_Alumnos_PersonasID",
                table: "Alumnos",
                column: "PersonasID");

            migrationBuilder.AddForeignKey(
                name: "FK_Alumnos_Persona_PersonasID",
                table: "Alumnos",
                column: "PersonasID",
                principalTable: "Persona",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
