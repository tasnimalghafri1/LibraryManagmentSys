using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace project01.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Author",
                columns: table => new
                {
                    authorCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    authorName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    authorSubject = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    authorQualification = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Author", x => x.authorCode);
                });

            migrationBuilder.CreateTable(
                name: "Employee",
                columns: table => new
                {
                    empId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    empName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    designation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    mobileNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employee", x => x.empId);
                });

            migrationBuilder.CreateTable(
                name: "Library",
                columns: table => new
                {
                    libraryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    libraryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    libraryAddress = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    contactNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Library", x => x.libraryId);
                });

            migrationBuilder.CreateTable(
                name: "Member",
                columns: table => new
                {
                    memId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    fName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    lName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    address = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    city = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    state = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    pinCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    contactNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    memType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Member", x => x.memId);
                });

            migrationBuilder.CreateTable(
                name: "Publisher",
                columns: table => new
                {
                    publisherCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    publisherName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    publisherCountry = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Publisher", x => x.publisherCode);
                });

            migrationBuilder.CreateTable(
                name: "Vendor",
                columns: table => new
                {
                    vendorCode = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    contactNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vendor", x => x.vendorCode);
                });

            migrationBuilder.CreateTable(
                name: "Admin",
                columns: table => new
                {
                    adminId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    adminName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    contactNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    empId = table.Column<int>(type: "int", nullable: false),
                    EmployeeempId = table.Column<int>(type: "int", nullable: true),
                    libraryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admin", x => x.adminId);
                    table.ForeignKey(
                        name: "FK_Admin_Employee_EmployeeempId",
                        column: x => x.EmployeeempId,
                        principalTable: "Employee",
                        principalColumn: "empId");
                    table.ForeignKey(
                        name: "FK_Admin_Library_libraryId",
                        column: x => x.libraryId,
                        principalTable: "Library",
                        principalColumn: "libraryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeMember",
                columns: table => new
                {
                    EmployeesempId = table.Column<int>(type: "int", nullable: false),
                    MembersmemId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeMember", x => new { x.EmployeesempId, x.MembersmemId });
                    table.ForeignKey(
                        name: "FK_EmployeeMember_Employee_EmployeesempId",
                        column: x => x.EmployeesempId,
                        principalTable: "Employee",
                        principalColumn: "empId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeMember_Member_MembersmemId",
                        column: x => x.MembersmemId,
                        principalTable: "Member",
                        principalColumn: "memId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Book",
                columns: table => new
                {
                    bookId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    bookPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    bookStatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    authorCode = table.Column<int>(type: "int", nullable: false),
                    authorCode1 = table.Column<int>(type: "int", nullable: true),
                    publisherCode = table.Column<int>(type: "int", nullable: false),
                    publisherCode1 = table.Column<int>(type: "int", nullable: true),
                    vendorCode = table.Column<int>(type: "int", nullable: false),
                    vendorCode1 = table.Column<int>(type: "int", nullable: true),
                    libraryId = table.Column<int>(type: "int", nullable: false),
                    empId = table.Column<int>(type: "int", nullable: false),
                    EmployeeempId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Book", x => x.bookId);
                    table.ForeignKey(
                        name: "FK_Book_Author_authorCode1",
                        column: x => x.authorCode1,
                        principalTable: "Author",
                        principalColumn: "authorCode");
                    table.ForeignKey(
                        name: "FK_Book_Employee_EmployeeempId",
                        column: x => x.EmployeeempId,
                        principalTable: "Employee",
                        principalColumn: "empId");
                    table.ForeignKey(
                        name: "FK_Book_Library_libraryId",
                        column: x => x.libraryId,
                        principalTable: "Library",
                        principalColumn: "libraryId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Book_Publisher_publisherCode1",
                        column: x => x.publisherCode1,
                        principalTable: "Publisher",
                        principalColumn: "publisherCode");
                    table.ForeignKey(
                        name: "FK_Book_Vendor_vendorCode1",
                        column: x => x.vendorCode1,
                        principalTable: "Vendor",
                        principalColumn: "vendorCode");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Admin_EmployeeempId",
                table: "Admin",
                column: "EmployeeempId");

            migrationBuilder.CreateIndex(
                name: "IX_Admin_libraryId",
                table: "Admin",
                column: "libraryId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Book_authorCode1",
                table: "Book",
                column: "authorCode1");

            migrationBuilder.CreateIndex(
                name: "IX_Book_EmployeeempId",
                table: "Book",
                column: "EmployeeempId");

            migrationBuilder.CreateIndex(
                name: "IX_Book_libraryId",
                table: "Book",
                column: "libraryId");

            migrationBuilder.CreateIndex(
                name: "IX_Book_publisherCode1",
                table: "Book",
                column: "publisherCode1");

            migrationBuilder.CreateIndex(
                name: "IX_Book_vendorCode1",
                table: "Book",
                column: "vendorCode1");

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeMember_MembersmemId",
                table: "EmployeeMember",
                column: "MembersmemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Admin");

            migrationBuilder.DropTable(
                name: "Book");

            migrationBuilder.DropTable(
                name: "EmployeeMember");

            migrationBuilder.DropTable(
                name: "Author");

            migrationBuilder.DropTable(
                name: "Library");

            migrationBuilder.DropTable(
                name: "Publisher");

            migrationBuilder.DropTable(
                name: "Vendor");

            migrationBuilder.DropTable(
                name: "Employee");

            migrationBuilder.DropTable(
                name: "Member");
        }
    }
}
