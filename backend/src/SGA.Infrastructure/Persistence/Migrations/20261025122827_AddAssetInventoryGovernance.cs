using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAssetInventoryGovernance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AssetOwnerUserId",
                schema: "sga",
                table: "notebooks",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Criticality",
                schema: "sga",
                table: "notebooks",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Unclassified");

            migrationBuilder.AddColumn<string>(
                name: "InformationClassification",
                schema: "sga",
                table: "notebooks",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Unclassified");

            migrationBuilder.AddColumn<Guid>(
                name: "ManagingDepartmentId",
                schema: "sga",
                table: "notebooks",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_notebooks_AssetOwnerUserId",
                schema: "sga",
                table: "notebooks",
                column: "AssetOwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_notebooks_ManagingDepartmentId",
                schema: "sga",
                table: "notebooks",
                column: "ManagingDepartmentId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_notebook_classification",
                schema: "sga",
                table: "notebooks",
                sql: "\"InformationClassification\" IN ('Unclassified','Public','Internal','Confidential','Restricted')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_notebook_criticality",
                schema: "sga",
                table: "notebooks",
                sql: "\"Criticality\" IN ('Unclassified','Low','Medium','High','Critical')");

            migrationBuilder.AddForeignKey(
                name: "FK_notebooks_departments_ManagingDepartmentId",
                schema: "sga",
                table: "notebooks",
                column: "ManagingDepartmentId",
                principalSchema: "sga",
                principalTable: "departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_notebooks_users_AssetOwnerUserId",
                schema: "sga",
                table: "notebooks",
                column: "AssetOwnerUserId",
                principalSchema: "sga",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_notebooks_departments_ManagingDepartmentId",
                schema: "sga",
                table: "notebooks");

            migrationBuilder.DropForeignKey(
                name: "FK_notebooks_users_AssetOwnerUserId",
                schema: "sga",
                table: "notebooks");

            migrationBuilder.DropIndex(
                name: "IX_notebooks_AssetOwnerUserId",
                schema: "sga",
                table: "notebooks");

            migrationBuilder.DropIndex(
                name: "IX_notebooks_ManagingDepartmentId",
                schema: "sga",
                table: "notebooks");

            migrationBuilder.DropCheckConstraint(
                name: "CK_notebook_classification",
                schema: "sga",
                table: "notebooks");

            migrationBuilder.DropCheckConstraint(
                name: "CK_notebook_criticality",
                schema: "sga",
                table: "notebooks");

            migrationBuilder.DropColumn(
                name: "AssetOwnerUserId",
                schema: "sga",
                table: "notebooks");

            migrationBuilder.DropColumn(
                name: "Criticality",
                schema: "sga",
                table: "notebooks");

            migrationBuilder.DropColumn(
                name: "InformationClassification",
                schema: "sga",
                table: "notebooks");

            migrationBuilder.DropColumn(
                name: "ManagingDepartmentId",
                schema: "sga",
                table: "notebooks");
        }
    }
}
