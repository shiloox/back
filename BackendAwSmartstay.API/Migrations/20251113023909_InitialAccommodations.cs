using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BackendAwSmartstay.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialAccommodations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "accommodation_types",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    code = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "varchar(4000)", maxLength: 4000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_accommodation_types", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "amenities",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "varchar(4000)", maxLength: 4000, nullable: true),
                    active = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_amenities", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "accommodation_sub_types",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    accommodation_type_id = table.Column<int>(type: "int", nullable: false),
                    code = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "varchar(4000)", maxLength: 4000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_accommodation_sub_types", x => x.id);
                    table.ForeignKey(
                        name: "fk_accommodation_sub_types_type",
                        column: x => x.accommodation_type_id,
                        principalTable: "accommodation_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "accommodations",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    host_id = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    location = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
                    base_price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    image_url = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
                    description = table.Column<string>(type: "longtext", nullable: true),
                    status = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    accommodation_type_id = table.Column<int>(type: "int", nullable: false),
                    accommodation_sub_type_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_accommodations", x => x.id);
                    table.ForeignKey(
                        name: "fk_accommodations_sub_type",
                        column: x => x.accommodation_sub_type_id,
                        principalTable: "accommodation_sub_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_accommodations_type",
                        column: x => x.accommodation_type_id,
                        principalTable: "accommodation_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "amenity_accommodation_types",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    amenity_id = table.Column<int>(type: "int", nullable: false),
                    accommodation_type_id = table.Column<int>(type: "int", nullable: false),
                    accommodation_sub_type_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_amenity_accommodation_types", x => x.id);
                    table.ForeignKey(
                        name: "fk_amenity_type_amenity",
                        column: x => x.amenity_id,
                        principalTable: "amenities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_amenity_type_sub_type",
                        column: x => x.accommodation_sub_type_id,
                        principalTable: "accommodation_sub_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_amenity_type_type",
                        column: x => x.accommodation_type_id,
                        principalTable: "accommodation_types",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "amenity_accommodation",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    amenity_id = table.Column<int>(type: "int", nullable: false),
                    accommodation_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_amenity_accommodations", x => x.id);
                    table.ForeignKey(
                        name: "fk_amenity_accommodation_accommodation",
                        column: x => x.accommodation_id,
                        principalTable: "accommodations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_amenity_accommodation_amenity",
                        column: x => x.amenity_id,
                        principalTable: "amenities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.InsertData(
                table: "accommodation_types",
                columns: new[] { "id", "code", "description", "name" },
                values: new object[,]
                {
                    { 1, "hotel", "Full service hotels", "Hotel" },
                    { 2, "cabin", "Nature cabins", "Cabin" },
                    { 3, "room", "Individual rooms inside hotels", "Room" }
                });

            migrationBuilder.InsertData(
                table: "amenities",
                columns: new[] { "id", "active", "description", "name" },
                values: new object[,]
                {
                    { 1, true, "Unlimited fiber connection", "High-speed Wi-Fi" },
                    { 2, true, "Outdoor heated pool", "Heated Pool" },
                    { 3, true, "Daily breakfast included", "Breakfast Buffet" },
                    { 4, true, "Indoor natural fireplace", "Fireplace" },
                    { 5, true, "Premium ocean view", "Ocean View" }
                });

            migrationBuilder.InsertData(
                table: "accommodation_sub_types",
                columns: new[] { "id", "accommodation_type_id", "code", "description", "name" },
                values: new object[,]
                {
                    { 1, 1, "boutique", "Small curated experience", "Boutique Hotel" },
                    { 2, 1, "resort", "Beachfront resort", "Resort Hotel" },
                    { 3, 2, "forest-cabin", "Cabin surrounded by forest", "Forest Cabin" },
                    { 4, 3, "standard-room", "Queen bed room", "Standard Room" },
                    { 5, 3, "deluxe-room", "King bed suite", "Deluxe Room" }
                });

            migrationBuilder.InsertData(
                table: "accommodations",
                columns: new[] { "id", "accommodation_sub_type_id", "accommodation_type_id", "base_price", "description", "host_id", "image_url", "location", "name", "status" },
                values: new object[,]
                {
                    { 1, 1, 1, 250.00m, "Boutique city hotel with curated design.", 100, "https://smartstay.local/img/aurora.jpg", "Lima Downtown", "Aurora Boutique Hotel", "available" },
                    { 2, 2, 1, 320.00m, "Resort with private beach access.", 101, "https://smartstay.local/img/pacifica.jpg", "Máncora Beach", "Pacifica Resort Hotel", "available" },
                    { 3, 3, 2, 180.00m, "Secluded wooden cabin with panoramic views.", 102, "https://smartstay.local/img/luna-cabin.jpg", "Oxapampa Forest", "Luna Forest Cabin", "available" },
                    { 4, 5, 3, 190.00m, "Deluxe suite with king bed and workspace.", 100, "https://smartstay.local/img/aurora-suite501.jpg", "Aurora Boutique Hotel - Floor 5", "Aurora Suite 501", "available" },
                    { 5, 5, 3, 185.00m, "Deluxe suite with lounge area.", 100, "https://smartstay.local/img/aurora-suite502.jpg", "Aurora Boutique Hotel - Floor 5", "Aurora Suite 502", "available" },
                    { 6, 4, 3, 160.00m, "Standard queen room with ocean view.", 101, "https://smartstay.local/img/pacifica-room305.jpg", "Pacifica Resort Hotel - Tower B", "Pacifica Room 305", "available" }
                });

            migrationBuilder.InsertData(
                table: "amenity_accommodation_types",
                columns: new[] { "id", "accommodation_sub_type_id", "accommodation_type_id", "amenity_id" },
                values: new object[,]
                {
                    { 1, 1, 1, 1 },
                    { 2, 2, 1, 2 },
                    { 3, 1, 1, 3 },
                    { 4, 2, 1, 3 },
                    { 5, 2, 1, 5 },
                    { 6, 3, 2, 4 },
                    { 7, 3, 2, 1 },
                    { 8, 4, 3, 1 },
                    { 9, 5, 3, 1 },
                    { 10, 5, 3, 5 }
                });

            migrationBuilder.InsertData(
                table: "amenity_accommodation",
                columns: new[] { "id", "accommodation_id", "amenity_id" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 2 },
                    { 3, 1, 3 },
                    { 4, 2, 1 },
                    { 5, 2, 2 },
                    { 6, 2, 3 },
                    { 7, 2, 5 },
                    { 8, 3, 1 },
                    { 9, 3, 4 },
                    { 10, 4, 1 },
                    { 11, 4, 3 },
                    { 12, 4, 5 },
                    { 13, 5, 1 },
                    { 14, 5, 3 },
                    { 15, 6, 1 },
                    { 16, 6, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "i_x_accommodation_sub_types_accommodation_type_id",
                table: "accommodation_sub_types",
                column: "accommodation_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_accommodation_sub_types_code",
                table: "accommodation_sub_types",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_accommodation_types_code",
                table: "accommodation_types",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "i_x_accommodations_accommodation_sub_type_id",
                table: "accommodations",
                column: "accommodation_sub_type_id");

            migrationBuilder.CreateIndex(
                name: "i_x_accommodations_accommodation_type_id",
                table: "accommodations",
                column: "accommodation_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_amenities_name",
                table: "amenities",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "i_x_amenity_accommodations_accommodation_id",
                table: "amenity_accommodation",
                column: "accommodation_id");

            migrationBuilder.CreateIndex(
                name: "IX_amenity_accommodation_amenity_id_accommodation_id",
                table: "amenity_accommodation",
                columns: new[] { "amenity_id", "accommodation_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "i_x_amenity_accommodation_types_accommodation_sub_type_id",
                table: "amenity_accommodation_types",
                column: "accommodation_sub_type_id");

            migrationBuilder.CreateIndex(
                name: "i_x_amenity_accommodation_types_accommodation_type_id",
                table: "amenity_accommodation_types",
                column: "accommodation_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_amenity_accommodation_types_amenity_id_accommodation_type_id~",
                table: "amenity_accommodation_types",
                columns: new[] { "amenity_id", "accommodation_type_id", "accommodation_sub_type_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "amenity_accommodation");

            migrationBuilder.DropTable(
                name: "amenity_accommodation_types");

            migrationBuilder.DropTable(
                name: "accommodations");

            migrationBuilder.DropTable(
                name: "amenities");

            migrationBuilder.DropTable(
                name: "accommodation_sub_types");

            migrationBuilder.DropTable(
                name: "accommodation_types");
        }
    }
}
