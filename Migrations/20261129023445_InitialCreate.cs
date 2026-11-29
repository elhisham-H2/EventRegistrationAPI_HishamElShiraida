using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EventRegistrationAPI_HishamElShiraida.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    EventId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Location = table.Column<string>(type: "TEXT", nullable: false),
                    EventDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Capacity = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.EventId);
                });

            migrationBuilder.CreateTable(
                name: "Registrations",
                columns: table => new
                {
                    RegistrationId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EventId = table.Column<int>(type: "INTEGER", nullable: false),
                    StudentName = table.Column<string>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    RegisteredOn = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Registrations", x => x.RegistrationId);
                    table.ForeignKey(
                        name: "FK_Registrations_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "EventId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "EventId", "Capacity", "EventDate", "Location", "Title" },
                values: new object[,]
                {
                    { 1, 100, new DateTime(2026, 9, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), "Trafalgar Student Centre", "Fall 2026 Orientation Kickoff" },
                    { 2, 50, new DateTime(2027, 2, 15, 13, 0, 0, 0, DateTimeKind.Unspecified), "HMC Atrium", "Cloud & AI Career Expo 2027" },
                    { 3, 2, new DateTime(2027, 3, 10, 15, 0, 0, 0, DateTimeKind.Unspecified), "Room B204", "VIP Executive Mentorship Roundtable" },
                    { 4, 120, new DateTime(2027, 4, 20, 9, 0, 0, 0, DateTimeKind.Unspecified), "SCAET Building", "Annual Sheridan Hackathon 2027" }
                });

            migrationBuilder.InsertData(
                table: "Registrations",
                columns: new[] { "RegistrationId", "Email", "EventId", "RegisteredOn", "StudentName" },
                values: new object[,]
                {
                    { 1, "hisham@sheridancollege.ca", 3, new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), "Hisham El-Shiraida" },
                    { 2, "omar@sheridancollege.ca", 3, new DateTime(2026, 11, 2, 14, 30, 0, 0, DateTimeKind.Unspecified), "Omar Alswaitti" },
                    { 3, "alex.mercer@sheridancollege.ca", 2, new DateTime(2026, 11, 5, 9, 15, 0, 0, DateTimeKind.Unspecified), "Alex Mercer" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Registrations_EventId",
                table: "Registrations",
                column: "EventId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Registrations");

            migrationBuilder.DropTable(
                name: "Events");
        }
    }
}
