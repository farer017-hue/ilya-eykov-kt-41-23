using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace ilyaeykov_kt_41_23.Migrations
{
    /// <inheritdoc />
    public partial class CreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "cd_discipline",
                columns: table => new
                {
                    discipline_id = table.Column<int>(type: "int4", nullable: false, comment: "Идентификатор дисциплины")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    c_discipline_name = table.Column<string>(type: "varchar", maxLength: 100, nullable: false, comment: "Название дисциплины"),
                    c_discipline_ishumanitarian = table.Column<bool>(type: "bool", nullable: false, comment: "Признак гуманитарной дисциплины"),
                    c_discipline_istechnical = table.Column<bool>(type: "bool", nullable: false, comment: "Признак технической дисциплины"),
                    c_discipline_isdeleted = table.Column<bool>(type: "bool", nullable: false, comment: "Признак удаления дисциплины")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cd_discipline", x => x.discipline_id);
                });

            migrationBuilder.CreateTable(
                name: "cd_group",
                columns: table => new
                {
                    group_id = table.Column<int>(type: "int4", nullable: false, comment: "Идентификатор группы")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    c_group_name = table.Column<string>(type: "varchar", maxLength: 100, nullable: false, comment: "Название академической группы"),
                    c_group_specialty = table.Column<string>(type: "varchar", maxLength: 100, nullable: false, comment: "Специальность"),
                    c_group_year = table.Column<int>(type: "int4", nullable: false, comment: "Год поступления"),
                    c_group_isdeleted = table.Column<bool>(type: "bool", nullable: false, comment: "Признак удаления группы")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cd_group", x => x.group_id);
                });

            migrationBuilder.CreateTable(
                name: "cd_student",
                columns: table => new
                {
                    student_id = table.Column<int>(type: "int4", nullable: false, comment: "Идентификатор студента")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    c_student_firstname = table.Column<string>(type: "varchar", maxLength: 100, nullable: false, comment: "Имя студента"),
                    c_student_lastname = table.Column<string>(type: "varchar", maxLength: 100, nullable: false, comment: "Фамилия студента"),
                    c_student_middlename = table.Column<string>(type: "varchar", maxLength: 100, nullable: false, comment: "Отчество студента"),
                    group_id = table.Column<int>(type: "int4", nullable: false, comment: "Идентификатор академической группы"),
                    c_student_isdeleted = table.Column<bool>(type: "bool", nullable: false, comment: "Признак удаления студента")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cd_student", x => x.student_id);
                    table.ForeignKey(
                        name: "fk_cd_student_cd_group",
                        column: x => x.group_id,
                        principalTable: "cd_group",
                        principalColumn: "group_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cd_credit",
                columns: table => new
                {
                    credit_id = table.Column<int>(type: "int4", nullable: false, comment: "Идентификатор зачёта")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    student_id = table.Column<int>(type: "int4", nullable: false, comment: "Идентификатор студента"),
                    discipline_id = table.Column<int>(type: "int4", nullable: false, comment: "Идентификатор дисциплины"),
                    c_credit_ispassed = table.Column<bool>(type: "bool", nullable: false, comment: "Признак сдачи зачёта"),
                    c_credit_year = table.Column<int>(type: "int4", nullable: false, comment: "Год получения зачёта")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cd_credit", x => x.credit_id);
                    table.ForeignKey(
                        name: "fk_cd_credit_cd_discipline",
                        column: x => x.discipline_id,
                        principalTable: "cd_discipline",
                        principalColumn: "discipline_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_cd_credit_cd_student",
                        column: x => x.student_id,
                        principalTable: "cd_student",
                        principalColumn: "student_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "cd_grade",
                columns: table => new
                {
                    grade_id = table.Column<int>(type: "int4", nullable: false, comment: "Идентификатор оценки")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    student_id = table.Column<int>(type: "int4", nullable: false, comment: "Идентификатор студента"),
                    discipline_id = table.Column<int>(type: "int4", nullable: false, comment: "Идентификатор дисциплины"),
                    c_grade_value = table.Column<int>(type: "int4", nullable: false, comment: "Значение оценки"),
                    c_grade_year = table.Column<int>(type: "int4", nullable: false, comment: "Год получения оценки")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cd_grade", x => x.grade_id);
                    table.ForeignKey(
                        name: "fk_cd_grade_cd_discipline",
                        column: x => x.discipline_id,
                        principalTable: "cd_discipline",
                        principalColumn: "discipline_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_cd_grade_cd_student",
                        column: x => x.student_id,
                        principalTable: "cd_student",
                        principalColumn: "student_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_cd_credit_discipline_id",
                table: "cd_credit",
                column: "discipline_id");

            migrationBuilder.CreateIndex(
                name: "ix_cd_credit_student_id",
                table: "cd_credit",
                column: "student_id");

            migrationBuilder.CreateIndex(
                name: "ix_cd_grade_discipline_id",
                table: "cd_grade",
                column: "discipline_id");

            migrationBuilder.CreateIndex(
                name: "ix_cd_grade_student_id",
                table: "cd_grade",
                column: "student_id");

            migrationBuilder.CreateIndex(
                name: "ix_cd_student_group_id",
                table: "cd_student",
                column: "group_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cd_credit");

            migrationBuilder.DropTable(
                name: "cd_grade");

            migrationBuilder.DropTable(
                name: "cd_discipline");

            migrationBuilder.DropTable(
                name: "cd_student");

            migrationBuilder.DropTable(
                name: "cd_group");
        }
    }
}
