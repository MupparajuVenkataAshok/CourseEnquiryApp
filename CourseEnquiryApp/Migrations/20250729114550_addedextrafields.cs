using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourseEnquiryApp.Migrations
{
    /// <inheritdoc />
    public partial class addedextrafields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Message",
                table: "Enquiries",
                newName: "Qualification");

            migrationBuilder.AddColumn<string>(
                name: "Comments",
                table: "Enquiries",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfBirth",
                table: "Enquiries",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "Enquiries",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PreferredTiming",
                table: "Enquiries",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Comments",
                table: "Enquiries");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "Enquiries");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "Enquiries");

            migrationBuilder.DropColumn(
                name: "PreferredTiming",
                table: "Enquiries");

            migrationBuilder.RenameColumn(
                name: "Qualification",
                table: "Enquiries",
                newName: "Message");
        }
    }
}
