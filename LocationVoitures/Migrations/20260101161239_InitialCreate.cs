using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LocationVoitures.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Agence",
                columns: table => new
                {
                    idAgence = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nom = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    adresse = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agence", x => x.idAgence);
                });

            migrationBuilder.CreateTable(
                name: "Client",
                columns: table => new
                {
                    idClient = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nom = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    prenom = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    adresse = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    telephone = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Client", x => x.idClient);
                });

            migrationBuilder.CreateTable(
                name: "Location",
                columns: table => new
                {
                    idLocation = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    dateDebut = table.Column<DateOnly>(type: "date", nullable: true),
                    dateFin = table.Column<DateOnly>(type: "date", nullable: true),
                    montantTotal = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Location", x => x.idLocation);
                });

            migrationBuilder.CreateTable(
                name: "Paiement",
                columns: table => new
                {
                    idPaiement = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    datePaiement = table.Column<DateOnly>(type: "date", nullable: true),
                    montant = table.Column<double>(type: "float", nullable: true),
                    modePaiement = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paiement", x => x.idPaiement);
                });

            migrationBuilder.CreateTable(
                name: "Voiture",
                columns: table => new
                {
                    idVoiture = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    marque = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    modele = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    immatriculation = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    disponible = table.Column<bool>(type: "bit", nullable: true),
                    PrixParJour = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Voiture", x => x.idVoiture);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Agence");

            migrationBuilder.DropTable(
                name: "Client");

            migrationBuilder.DropTable(
                name: "Location");

            migrationBuilder.DropTable(
                name: "Paiement");

            migrationBuilder.DropTable(
                name: "Voiture");
        }
    }
}
