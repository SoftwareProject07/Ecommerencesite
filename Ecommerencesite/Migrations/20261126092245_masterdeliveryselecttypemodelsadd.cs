using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Ecommerencesite.Migrations
{
    /// <inheritdoc />
    public partial class masterdeliveryselecttypemodelsadd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Deliverytype",
                table: "medicinesss",
                newName: "Deliveryselecttype");

            migrationBuilder.CreateTable(
                name: "MasterDeliveryselecttypeModels",
                columns: table => new
                {
                    Deliveryselecttypeid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Deliveryselecttype = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterDeliveryselecttypeModels", x => x.Deliveryselecttypeid);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MasterDeliveryselecttypeModels");

            migrationBuilder.RenameColumn(
                name: "Deliveryselecttype",
                table: "medicinesss",
                newName: "Deliverytype");
        }
    }
}
