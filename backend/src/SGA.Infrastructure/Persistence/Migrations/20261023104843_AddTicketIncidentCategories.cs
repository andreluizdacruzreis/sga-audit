using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGA.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketIncidentCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CategoryId",
                schema: "sga",
                table: "service_tickets",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClientRequestHash",
                schema: "sga",
                table: "service_tickets",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "ClientRequestId",
                schema: "sga",
                table: "service_tickets",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourceCategorySnapshot",
                schema: "sga",
                table: "security_incidents",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "SourceTicketId",
                schema: "sga",
                table: "security_incidents",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ticket_categories",
                schema: "sga",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    NameKey = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Active = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                    CreatesIncident = table.Column<bool>(type: "boolean", nullable: false),
                    IncidentCategory = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    IncidentSeverity = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    IncidentOwnerUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Revision = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    UpdatedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_categories", x => x.Id);
                    table.CheckConstraint("CK_ticket_category_automation", "NOT \"CreatesIncident\" OR \"IncidentOwnerUserId\" IS NOT NULL");
                    table.CheckConstraint("CK_ticket_category_order", "\"DisplayOrder\" >= 0 AND \"DisplayOrder\" <= 9999");
                    table.ForeignKey(
                        name: "FK_ticket_categories_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "sga",
                        principalTable: "departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ticket_categories_users_IncidentOwnerUserId",
                        column: x => x.IncidentOwnerUserId,
                        principalSchema: "sga",
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_service_tickets_CategoryId",
                schema: "sga",
                table: "service_tickets",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_service_tickets_RequesterUserId_ClientRequestId",
                schema: "sga",
                table: "service_tickets",
                columns: new[] { "RequesterUserId", "ClientRequestId" },
                unique: true,
                filter: "\"ClientRequestId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_security_incidents_SourceTicketId",
                schema: "sga",
                table: "security_incidents",
                column: "SourceTicketId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ticket_categories_DepartmentId",
                schema: "sga",
                table: "ticket_categories",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_categories_IncidentOwnerUserId",
                schema: "sga",
                table: "ticket_categories",
                column: "IncidentOwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ticket_categories_NameKey",
                schema: "sga",
                table: "ticket_categories",
                column: "NameKey",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_security_incidents_service_tickets_SourceTicketId",
                schema: "sga",
                table: "security_incidents",
                column: "SourceTicketId",
                principalSchema: "sga",
                principalTable: "service_tickets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_service_tickets_ticket_categories_CategoryId",
                schema: "sga",
                table: "service_tickets",
                column: "CategoryId",
                principalSchema: "sga",
                principalTable: "ticket_categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // Preserve the six existing choices as an editable catalogue. Historical tickets keep their name snapshot.
            migrationBuilder.InsertData(schema:"sga",table:"ticket_categories",
                columns:new[]{"Id","Name","NameKey","Description","DepartmentId","Active","DisplayOrder","CreatesIncident","IncidentCategory","IncidentSeverity","IncidentOwnerUserId","Revision","CreatedAt","CreatedBy"},
                values:new object[]{new Guid("55551111-0000-4000-8000-000000000001"),"Suporte técnico","SUPORTE TÉCNICO","",null,true,10,false,"Other","Medium",null,new Guid("55552222-0000-4000-8000-000000000001"),new DateTimeOffset(2026,10,23,0,0,0,TimeSpan.Zero),"migration"});
            migrationBuilder.InsertData(schema:"sga",table:"ticket_categories",
                columns:new[]{"Id","Name","NameKey","Description","DepartmentId","Active","DisplayOrder","CreatesIncident","IncidentCategory","IncidentSeverity","IncidentOwnerUserId","Revision","CreatedAt","CreatedBy"},
                values:new object[]{new Guid("55551111-0000-4000-8000-000000000002"),"Acessos","ACESSOS","",null,true,20,false,"Other","Medium",null,new Guid("55552222-0000-4000-8000-000000000002"),new DateTimeOffset(2026,10,23,0,0,0,TimeSpan.Zero),"migration"});
            migrationBuilder.InsertData(schema:"sga",table:"ticket_categories",
                columns:new[]{"Id","Name","NameKey","Description","DepartmentId","Active","DisplayOrder","CreatesIncident","IncidentCategory","IncidentSeverity","IncidentOwnerUserId","Revision","CreatedAt","CreatedBy"},
                values:new object[]{new Guid("55551111-0000-4000-8000-000000000003"),"Equipamentos","EQUIPAMENTOS","",null,true,30,false,"Other","Medium",null,new Guid("55552222-0000-4000-8000-000000000003"),new DateTimeOffset(2026,10,23,0,0,0,TimeSpan.Zero),"migration"});
            migrationBuilder.InsertData(schema:"sga",table:"ticket_categories",
                columns:new[]{"Id","Name","NameKey","Description","DepartmentId","Active","DisplayOrder","CreatesIncident","IncidentCategory","IncidentSeverity","IncidentOwnerUserId","Revision","CreatedAt","CreatedBy"},
                values:new object[]{new Guid("55551111-0000-4000-8000-000000000004"),"Sistemas","SISTEMAS","",null,true,40,false,"Other","Medium",null,new Guid("55552222-0000-4000-8000-000000000004"),new DateTimeOffset(2026,10,23,0,0,0,TimeSpan.Zero),"migration"});
            migrationBuilder.InsertData(schema:"sga",table:"ticket_categories",
                columns:new[]{"Id","Name","NameKey","Description","DepartmentId","Active","DisplayOrder","CreatesIncident","IncidentCategory","IncidentSeverity","IncidentOwnerUserId","Revision","CreatedAt","CreatedBy"},
                values:new object[]{new Guid("55551111-0000-4000-8000-000000000005"),"Administrativo","ADMINISTRATIVO","",null,true,50,false,"Other","Medium",null,new Guid("55552222-0000-4000-8000-000000000005"),new DateTimeOffset(2026,10,23,0,0,0,TimeSpan.Zero),"migration"});
            migrationBuilder.InsertData(schema:"sga",table:"ticket_categories",
                columns:new[]{"Id","Name","NameKey","Description","DepartmentId","Active","DisplayOrder","CreatesIncident","IncidentCategory","IncidentSeverity","IncidentOwnerUserId","Revision","CreatedAt","CreatedBy"},
                values:new object[]{new Guid("55551111-0000-4000-8000-000000000006"),"Outros","OUTROS","",null,true,60,false,"Other","Medium",null,new Guid("55552222-0000-4000-8000-000000000006"),new DateTimeOffset(2026,10,23,0,0,0,TimeSpan.Zero),"migration"});

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_security_incidents_service_tickets_SourceTicketId",
                schema: "sga",
                table: "security_incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_service_tickets_ticket_categories_CategoryId",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropTable(
                name: "ticket_categories",
                schema: "sga");

            migrationBuilder.DropIndex(
                name: "IX_service_tickets_CategoryId",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropIndex(
                name: "IX_service_tickets_RequesterUserId_ClientRequestId",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropIndex(
                name: "IX_security_incidents_SourceTicketId",
                schema: "sga",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "ClientRequestHash",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "ClientRequestId",
                schema: "sga",
                table: "service_tickets");

            migrationBuilder.DropColumn(
                name: "SourceCategorySnapshot",
                schema: "sga",
                table: "security_incidents");

            migrationBuilder.DropColumn(
                name: "SourceTicketId",
                schema: "sga",
                table: "security_incidents");
        }
    }
}
