using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stusdent_task22.Migrations
{
    public partial class initial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    TaskId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.TaskId);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaskId = table.Column<int>(type: "int", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAdmin = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.StudentId);
                    table.ForeignKey(
                        name: "FK_Students_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "TaskId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "TaskId", "Description", "title" },
                values: new object[,]
                {
                    { 7, "Solve equations", "Math Homework" },
                    { 8, "Write about plants", "Science Report" },
                    { 9, "Read chapter 3", "English Reading" },
                    { 10, "Simple C# program", "Computer" },
                    { 11, "quiz math", "study" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "StudentId", "IsAdmin", "Name", "Password", "TaskId" },
                values: new object[,]
                {
                    { 7, false, "Ahmad", "123", 7 },
                    { 8, false, "Sara", "123", 8 },
                    { 9, false, "Khaled", "123", 9 },
                    { 10, false, "Maya", "123", 11 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_TaskId",
                table: "Students",
                column: "TaskId",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Tasks");
        }
    }
}
