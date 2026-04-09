using System;  // Provides basic system functionalities like DateTime
using Microsoft.EntityFrameworkCore.Migrations;  // EF Core migration classes

#nullable disable  // Disables nullable reference type warnings

namespace Assignment1_EventSignup.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration  // Migration class to create initial database schema
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)  // Runs when applying migration (creating tables)
        {
            // Create Events table
            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)  // Primary key
                        .Annotation("SqlServer:Identity", "1, 1"),  // Auto-increment
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),  // Event title
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),  // Event description
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),  // Event date and time
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),  // Event location
                    BannerUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)  // Image URL for event banner
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);  // Set Id as primary key
                });

            // Create Attendees table
            migrationBuilder.CreateTable(
                name: "Attendees",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),  // Primary key (string type)
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),  // Attendee name
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),  // Attendee email
                    EventId = table.Column<int>(type: "int", nullable: false)  // Foreign key referencing Events table
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendees", x => x.Id);  // Set Id as primary key

                    // Define foreign key relationship between Attendees and Events
                    table.ForeignKey(
                        name: "FK_Attendees_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);  // If event is deleted, related attendees are also deleted
                });

            // Create index on EventId for faster queries
            migrationBuilder.CreateIndex(
                name: "IX_Attendees_EventId",
                table: "Attendees",
                column: "EventId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)  // Runs when rolling back migration
        {
            migrationBuilder.DropTable(
                name: "Attendees");  // Drop Attendees table first (due to foreign key dependency)

            migrationBuilder.DropTable(
                name: "Events");  // Drop Events table
        }
    }
}