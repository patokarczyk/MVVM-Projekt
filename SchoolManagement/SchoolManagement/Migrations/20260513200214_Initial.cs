using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LibraryBooks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    Author = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    CreationDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EditDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__LibraryB__3214EC078B665936", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Parents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    CreationDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EditDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Parents__3214EC07261298B2", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SchoolEvents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventName = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    EventDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CreationDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EditDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__SchoolEv__3214EC077C37EC64", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Subjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubjectName = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    CreationDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EditDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Subjects__3214EC07AE82A9CB", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Teachers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    HireDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CreationDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EditDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Teachers__3214EC0767D5043A", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Gender = table.Column<bool>(type: "bit", nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ParentID = table.Column<int>(type: "int", nullable: true),
                    CreationDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EditDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Students__3214EC072076C7B1", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Students_Parents",
                        column: x => x.ParentID,
                        principalTable: "Parents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Classes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    TeacherID = table.Column<int>(type: "int", nullable: false),
                    CreationDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EditDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Classes__3214EC079AA611A3", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Classes_Teachers",
                        column: x => x.TeacherID,
                        principalTable: "Teachers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TeachersSubjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeacherID = table.Column<int>(type: "int", nullable: false),
                    SubjectID = table.Column<int>(type: "int", nullable: false),
                    CreationDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EditDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Teachers__3214EC0734CB3BD2", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeachersSubjects_Subjects",
                        column: x => x.SubjectID,
                        principalTable: "Subjects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TeachersSubjects_Teachers",
                        column: x => x.TeacherID,
                        principalTable: "Teachers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BorrowedBooks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookID = table.Column<int>(type: "int", nullable: false),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    BorrowDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ReturnDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CreationDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EditDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Borrowed__3214EC070E709B13", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BorrowedBooks_Books",
                        column: x => x.BookID,
                        principalTable: "LibraryBooks",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BorrowedBooks_Students",
                        column: x => x.StudentID,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EventParticipants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventID = table.Column<int>(type: "int", nullable: false),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    CreationDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EditDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__EventPar__3214EC07DC34705C", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventParticipants_Events",
                        column: x => x.EventID,
                        principalTable: "SchoolEvents",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EventParticipants_Students",
                        column: x => x.StudentID,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Grades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    SubjectID = table.Column<int>(type: "int", nullable: false),
                    TeacherID = table.Column<int>(type: "int", nullable: false),
                    GradeValue = table.Column<decimal>(type: "decimal(3,1)", nullable: false),
                    GradeDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CreationDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EditDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Grades__3214EC07757596C3", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Grades_Students",
                        column: x => x.StudentID,
                        principalTable: "Students",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Grades_Subjects",
                        column: x => x.SubjectID,
                        principalTable: "Subjects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Grades_Teachers",
                        column: x => x.TeacherID,
                        principalTable: "Teachers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Attendance",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    ClassID = table.Column<int>(type: "int", nullable: false),
                    Present = table.Column<bool>(type: "bit", nullable: false),
                    AttendanceDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CreationDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EditDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Attendan__3214EC078DAB506B", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attendance_Classes",
                        column: x => x.ClassID,
                        principalTable: "Classes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attendance_Students",
                        column: x => x.StudentID,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ClassSchedules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassID = table.Column<int>(type: "int", nullable: false),
                    SubjectID = table.Column<int>(type: "int", nullable: false),
                    TeacherID = table.Column<int>(type: "int", nullable: false),
                    LessonDay = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    LessonTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    CreationDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EditDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ClassSch__3214EC07EC467833", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClassSchedules_Classes",
                        column: x => x.ClassID,
                        principalTable: "Classes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClassSchedules_Subjects",
                        column: x => x.SubjectID,
                        principalTable: "Subjects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClassSchedules_Teachers",
                        column: x => x.TeacherID,
                        principalTable: "Teachers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Enrollments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    ClassID = table.Column<int>(type: "int", nullable: false),
                    CreationDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EditDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Enrollme__3214EC072C28A1F9", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enrollments_Classes",
                        column: x => x.ClassID,
                        principalTable: "Classes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Enrollments_Students",
                        column: x => x.StudentID,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Exams",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassID = table.Column<int>(type: "int", nullable: false),
                    SubjectID = table.Column<int>(type: "int", nullable: false),
                    ExamDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CreationDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EditDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Exams__3214EC07C8D2F51F", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Exams_Classes",
                        column: x => x.ClassID,
                        principalTable: "Classes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Exams_Subjects",
                        column: x => x.SubjectID,
                        principalTable: "Subjects",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ExamResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamID = table.Column<int>(type: "int", nullable: false),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    CreationDateTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    EditDateTime = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeleteDateTime = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ExamResu__3214EC07F4FFC2C2", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExamResults_Exams",
                        column: x => x.ExamID,
                        principalTable: "Exams",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ExamResults_Students",
                        column: x => x.StudentID,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_ClassID",
                table: "Attendance",
                column: "ClassID");

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_StudentID",
                table: "Attendance",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowedBooks_BookID",
                table: "BorrowedBooks",
                column: "BookID");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowedBooks_StudentID",
                table: "BorrowedBooks",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_Classes_TeacherID",
                table: "Classes",
                column: "TeacherID");

            migrationBuilder.CreateIndex(
                name: "IX_ClassSchedules_ClassID",
                table: "ClassSchedules",
                column: "ClassID");

            migrationBuilder.CreateIndex(
                name: "IX_ClassSchedules_SubjectID",
                table: "ClassSchedules",
                column: "SubjectID");

            migrationBuilder.CreateIndex(
                name: "IX_ClassSchedules_TeacherID",
                table: "ClassSchedules",
                column: "TeacherID");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_ClassID",
                table: "Enrollments",
                column: "ClassID");

            migrationBuilder.CreateIndex(
                name: "IX_Enrollments_StudentID",
                table: "Enrollments",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_EventParticipants_EventID",
                table: "EventParticipants",
                column: "EventID");

            migrationBuilder.CreateIndex(
                name: "IX_EventParticipants_StudentID",
                table: "EventParticipants",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_ExamResults_ExamID",
                table: "ExamResults",
                column: "ExamID");

            migrationBuilder.CreateIndex(
                name: "IX_ExamResults_StudentID",
                table: "ExamResults",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_Exams_ClassID",
                table: "Exams",
                column: "ClassID");

            migrationBuilder.CreateIndex(
                name: "IX_Exams_SubjectID",
                table: "Exams",
                column: "SubjectID");

            migrationBuilder.CreateIndex(
                name: "IX_Grades_StudentID",
                table: "Grades",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_Grades_SubjectID",
                table: "Grades",
                column: "SubjectID");

            migrationBuilder.CreateIndex(
                name: "IX_Grades_TeacherID",
                table: "Grades",
                column: "TeacherID");

            migrationBuilder.CreateIndex(
                name: "IX_Students_ParentID",
                table: "Students",
                column: "ParentID");

            migrationBuilder.CreateIndex(
                name: "IX_TeachersSubjects_SubjectID",
                table: "TeachersSubjects",
                column: "SubjectID");

            migrationBuilder.CreateIndex(
                name: "IX_TeachersSubjects_TeacherID",
                table: "TeachersSubjects",
                column: "TeacherID");
            migrationBuilder.InsertData(
    table: "Parents",
    columns: new[] { "Id", "FirstName", "LastName", "Phone", "Email", "CreationDateTime" },
    values: new object[,]
    {
        { 1, "Anna", "Kowalska", "500100200", "anna@demo.pl", DateTime.Now },
        { 2, "Jan", "Nowak", "600200300", "jan@demo.pl", DateTime.Now }
    });

            migrationBuilder.InsertData(
                table: "Teachers",
                columns: new[] { "Id", "FirstName", "LastName", "HireDate", "CreationDateTime" },
                values: new object[,]
                {
        { 1, "Marek", "Wiśniewski", new DateOnly(2020, 9, 1), DateTime.Now },
        { 2, "Ewa", "Zielińska", new DateOnly(2018, 9, 1), DateTime.Now }
                });

            migrationBuilder.InsertData(
                table: "Subjects",
                columns: new[] { "Id", "SubjectName", "CreationDateTime" },
                values: new object[,]
                {
        { 1, "Matematyka", DateTime.Now },
        { 2, "Polski", DateTime.Now },
        { 3, "Informatyka", DateTime.Now }
                });

            migrationBuilder.InsertData(
                table: "Classes",
                columns: new[] { "Id", "ClassName", "TeacherID", "CreationDateTime" },
                values: new object[,]
                {
        { 1, "1A", 1, DateTime.Now },
        { 2, "2B", 2, DateTime.Now }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "FirstName", "LastName", "Gender", "BirthDate", "ParentID", "CreationDateTime" },
                values: new object[,]
                {
        { 1, "Kacper", "Kowalski", true, new DateOnly(2010, 5, 12), 1, DateTime.Now },
        { 2, "Julia", "Nowak", false, new DateOnly(2011, 3, 22), 2, DateTime.Now }
                });

            migrationBuilder.InsertData(
                table: "Enrollments",
                columns: new[] { "Id", "StudentID", "ClassID", "CreationDateTime" },
                values: new object[,]
                {
        { 1, 1, 1, DateTime.Now },
        { 2, 2, 2, DateTime.Now }
                });

            migrationBuilder.InsertData(
                table: "LibraryBooks",
                columns: new[] { "Id", "Title", "Author", "Year", "CreationDateTime" },
                values: new object[,]
                {
        { 1, "Pan Tadeusz", "Adam Mickiewicz", 1834, DateTime.Now },
        { 2, "Hobbit", "J.R.R. Tolkien", 1937, DateTime.Now },
        { 3, "Clean Code", "Robert C. Martin", 2008, DateTime.Now }
                });

            migrationBuilder.InsertData(
                table: "SchoolEvents",
                columns: new[] { "Id", "EventName", "EventDate", "CreationDateTime" },
                values: new object[,]
                {
        { 1, "Dzień Sportu", new DateOnly(2026, 5, 20), DateTime.Now },
        { 2, "Święto Szkoły", new DateOnly(2026, 6, 10), DateTime.Now }
                });

            migrationBuilder.InsertData(
                table: "EventParticipants",
                columns: new[] { "Id", "EventID", "StudentID", "CreationDateTime" },
                values: new object[,]
                {
        { 1, 1, 1, DateTime.Now },
        { 2, 1, 2, DateTime.Now },
        { 3, 2, 1, DateTime.Now }
                });

            migrationBuilder.InsertData(
                table: "Grades",
                columns: new[] { "Id", "StudentID", "SubjectID", "TeacherID", "GradeValue", "GradeDate", "CreationDateTime" },
                values: new object[,]
                {
        { 1, 1, 1, 1, 5.0m, new DateOnly(2026, 1, 10), DateTime.Now },
        { 2, 2, 2, 2, 4.5m, new DateOnly(2026, 1, 12), DateTime.Now }
                });

            migrationBuilder.InsertData(
                table: "Attendance",
                columns: new[] { "Id", "StudentID", "ClassID", "Present", "AttendanceDate", "CreationDateTime" },
                values: new object[,]
                {
        { 1, 1, 1, true, new DateOnly(2026, 5, 10), DateTime.Now },
        { 2, 2, 2, false, new DateOnly(2026, 5, 10), DateTime.Now }
                });

            migrationBuilder.InsertData(
                table: "ClassSchedules",
                columns: new[] { "Id", "ClassID", "SubjectID", "TeacherID", "LessonDay", "LessonTime", "CreationDateTime" },
                values: new object[,]
                {
        { 1, 1, 1, 1, "Monday", new TimeOnly(8, 0), DateTime.Now },
        { 2, 2, 2, 2, "Tuesday", new TimeOnly(10, 0), DateTime.Now }
                });

            migrationBuilder.InsertData(
                table: "Exams",
                columns: new[] { "Id", "ClassID", "SubjectID", "ExamDate", "CreationDateTime" },
                values: new object[,]
                {
        { 1, 1, 1, new DateOnly(2026, 6, 1), DateTime.Now },
        { 2, 2, 2, new DateOnly(2026, 6, 2), DateTime.Now }
                });

            migrationBuilder.InsertData(
                table: "ExamResults",
                columns: new[] { "Id", "ExamID", "StudentID", "Score", "CreationDateTime" },
                values: new object[,]
                {
        { 1, 1, 1, 85.5m, DateTime.Now },
        { 2, 2, 2, 92.0m, DateTime.Now }
                });

            migrationBuilder.InsertData(
                table: "TeachersSubjects",
                columns: new[] { "Id", "TeacherID", "SubjectID", "CreationDateTime" },
                values: new object[,]
                {
        { 1, 1, 1, DateTime.Now },
        { 2, 2, 2, DateTime.Now },
        { 3, 1, 3, DateTime.Now }
                });
            migrationBuilder.InsertData(
                table: "BorrowedBooks",
                columns: new[] { "Id", "BookID", "StudentID", "BorrowDate", "ReturnDate", "CreationDateTime" },
                values: new object[,]
                {
                    { 1, 1, 1, new DateOnly(2026, 5, 1), null, DateTime.Now },
                    { 2, 2, 2, new DateOnly(2026, 5, 3), new DateOnly(2026, 5, 10), DateTime.Now },
                    { 3, 3, 1, new DateOnly(2026, 5, 5), null, DateTime.Now }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attendance");

            migrationBuilder.DropTable(
                name: "BorrowedBooks");

            migrationBuilder.DropTable(
                name: "ClassSchedules");

            migrationBuilder.DropTable(
                name: "Enrollments");

            migrationBuilder.DropTable(
                name: "EventParticipants");

            migrationBuilder.DropTable(
                name: "ExamResults");

            migrationBuilder.DropTable(
                name: "Grades");

            migrationBuilder.DropTable(
                name: "TeachersSubjects");

            migrationBuilder.DropTable(
                name: "LibraryBooks");

            migrationBuilder.DropTable(
                name: "SchoolEvents");

            migrationBuilder.DropTable(
                name: "Exams");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Classes");

            migrationBuilder.DropTable(
                name: "Subjects");

            migrationBuilder.DropTable(
                name: "Parents");

            migrationBuilder.DropTable(
                name: "Teachers");
        }
    }
}
