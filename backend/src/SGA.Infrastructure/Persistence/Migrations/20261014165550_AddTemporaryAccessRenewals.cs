using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTemporaryAccessRenewals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RenewalOfUserAccessId",
                schema: "sga",
                table: "access_requests",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "RenewalPreviousEndDate",
                schema: "sga",
                table: "access_requests",
                type: "date",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_access_requests_RenewalOfUserAccessId",
                schema: "sga",
                table: "access_requests",
                column: "RenewalOfUserAccessId");

            migrationBuilder.AddForeignKey(
                name: "FK_access_requests_user_accesses_RenewalOfUserAccessId",
                schema: "sga",
                table: "access_requests",
                column: "RenewalOfUserAccessId",
                principalSchema: "sga",
                principalTable: "user_accesses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_access_requests_user_accesses_RenewalOfUserAccessId",
                schema: "sga",
                table: "access_requests");

            migrationBuilder.DropIndex(
                name: "IX_access_requests_RenewalOfUserAccessId",
                schema: "sga",
                table: "access_requests");

            migrationBuilder.DropColumn(
                name: "RenewalOfUserAccessId",
                schema: "sga",
                table: "access_requests");

            migrationBuilder.DropColumn(
                name: "RenewalPreviousEndDate",
                schema: "sga",
                table: "access_requests");
        }
    }
}
