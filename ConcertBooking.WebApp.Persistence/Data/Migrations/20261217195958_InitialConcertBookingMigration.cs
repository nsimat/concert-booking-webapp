using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConcertBooking.WebApp.Persistence.Data.Migrations;

/// <inheritdoc />
public partial class _20261217195958_InitialConcertBookingMigration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "ConcertBookingMgt");

        migrationBuilder.CreateTable(
            name: "Artist",
            schema: "ConcertBookingMgt",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                StageName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Bio = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                MusicalStyle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ImageUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastModifiedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Artist", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Customer",
            schema: "ConcertBookingMgt",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastModifiedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Customer", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Venue",
            schema: "ConcertBookingMgt",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                SeatCapacity = table.Column<int>(type: "int", nullable: false),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastModifiedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Venue", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Concert",
            schema: "ConcertBookingMgt",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                ImageUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DateTime = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                AvailableSeats = table.Column<int>(type: "int", nullable: false),
                VenueId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ArtistId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastModifiedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Concert", x => x.Id);
                table.ForeignKey(
                    name: "FK_Concert_Artist_ArtistId",
                    column: x => x.ArtistId,
                    principalSchema: "ConcertBookingMgt",
                    principalTable: "Artist",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Concert_Venue_VenueId",
                    column: x => x.VenueId,
                    principalSchema: "ConcertBookingMgt",
                    principalTable: "Venue",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Booking",
            schema: "ConcertBookingMgt",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ConcertId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                BookingDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                SeatsReserved = table.Column<int>(type: "int", nullable: false),
                CancellationReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                RefundTransactionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastModifiedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Booking", x => x.Id);
                table.ForeignKey(
                    name: "FK_Booking_Concert_ConcertId",
                    column: x => x.ConcertId,
                    principalSchema: "ConcertBookingMgt",
                    principalTable: "Concert",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Booking_Customer_CustomerId",
                    column: x => x.CustomerId,
                    principalSchema: "ConcertBookingMgt",
                    principalTable: "Customer",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Ticket",
            schema: "ConcertBookingMgt",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                TicketNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                SeatNumber = table.Column<int>(type: "int", maxLength: 10, nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                IsBooked = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                IsScanned = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                BookingId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ConcertId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastModifiedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ticket", x => x.Id);
                table.ForeignKey(
                    name: "FK_Ticket_Booking_BookingId",
                    column: x => x.BookingId,
                    principalSchema: "ConcertBookingMgt",
                    principalTable: "Booking",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Ticket_Concert_ConcertId",
                    column: x => x.ConcertId,
                    principalSchema: "ConcertBookingMgt",
                    principalTable: "Concert",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Ticket_Customer_CustomerId",
                    column: x => x.CustomerId,
                    principalSchema: "ConcertBookingMgt",
                    principalTable: "Customer",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_Booking_ConcertId",
            schema: "ConcertBookingMgt",
            table: "Booking",
            column: "ConcertId");

        migrationBuilder.CreateIndex(
            name: "IX_Booking_CustomerId",
            schema: "ConcertBookingMgt",
            table: "Booking",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_Concert_ArtistId",
            schema: "ConcertBookingMgt",
            table: "Concert",
            column: "ArtistId");

        migrationBuilder.CreateIndex(
            name: "IX_Concert_VenueId",
            schema: "ConcertBookingMgt",
            table: "Concert",
            column: "VenueId");

        migrationBuilder.CreateIndex(
            name: "IX_Ticket_BookingId",
            schema: "ConcertBookingMgt",
            table: "Ticket",
            column: "BookingId");

        migrationBuilder.CreateIndex(
            name: "IX_Ticket_ConcertId",
            schema: "ConcertBookingMgt",
            table: "Ticket",
            column: "ConcertId");

        migrationBuilder.CreateIndex(
            name: "IX_Ticket_CustomerId",
            schema: "ConcertBookingMgt",
            table: "Ticket",
            column: "CustomerId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Ticket",
            schema: "ConcertBookingMgt");

        migrationBuilder.DropTable(
            name: "Booking",
            schema: "ConcertBookingMgt");

        migrationBuilder.DropTable(
            name: "Concert",
            schema: "ConcertBookingMgt");

        migrationBuilder.DropTable(
            name: "Customer",
            schema: "ConcertBookingMgt");

        migrationBuilder.DropTable(
            name: "Artist",
            schema: "ConcertBookingMgt");

        migrationBuilder.DropTable(
            name: "Venue",
            schema: "ConcertBookingMgt");
    }
}
