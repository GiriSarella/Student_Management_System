using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Student_Management_System.Migrations
{
    public partial class seeding : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Create Departments table if not exists
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Departments' AND xtype='U')
                BEGIN
                    CREATE TABLE Departments (
                        Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
                        DeptName NVARCHAR(20) NOT NULL,
                        DeptHeadName NVARCHAR(MAX) NOT NULL,
                        CreatedOn DATETIME2 NOT NULL,
                        ModifiedOn DATETIME2 NOT NULL
                    )
                END
            ");

            // Create Students table if not exists
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Students' AND xtype='U')
                BEGIN
                    CREATE TABLE Students (
                        Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
                        FirstName NVARCHAR(30) NOT NULL,
                        LastName NVARCHAR(30) NOT NULL,
                        ContactNo BIGINT NOT NULL,
                        Email NVARCHAR(20) NOT NULL,
                        DepartmentId UNIQUEIDENTIFIER NOT NULL,
                        CreatedOn DATETIME2 NOT NULL,
                        ModifiedOn DATETIME2 NOT NULL,
                        CONSTRAINT FK_Students_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments(Id) ON DELETE CASCADE
                    )
                END
            ");

            // Insert departments if not already present
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM Departments WHERE Id = '0EABF1EF-088D-4698-9377-BCFC49D9227F')
                BEGIN
                    INSERT INTO Departments (Id, DeptName, DeptHeadName, CreatedOn, ModifiedOn)
                    VALUES ('0EABF1EF-088D-4698-9377-BCFC49D9227F', 'CSE', 'Venkat Akkineni', '2025-09-23', '2025-09-23')
                END;

                IF NOT EXISTS (SELECT 1 FROM Departments WHERE Id = '9E5930E3-D8DF-4D9C-874D-7E31BFAFA944')
                BEGIN
                    INSERT INTO Departments (Id, DeptName, DeptHeadName, CreatedOn, ModifiedOn)
                    VALUES ('9E5930E3-D8DF-4D9C-874D-7E31BFAFA944', 'MECH', 'Pawan Konidela', '2025-09-23', '2025-09-23')
                END;
            ");

            //  Insert students if not already present
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM Students WHERE Id = '88BC472B-4883-40A9-BF9A-2B6062189F10')
                BEGIN
                    INSERT INTO Students (Id, FirstName, LastName, ContactNo, Email, DepartmentId, CreatedOn, ModifiedOn)
                    VALUES ('88BC472B-4883-40A9-BF9A-2B6062189F10', 'Sarella', 'Giri Subhash', 12345676890, 'subhash@gmail.com', '0EABF1EF-088D-4698-9377-BCFC49D9227F', '2025-09-23', '2025-09-23')
                END;

                IF NOT EXISTS (SELECT 1 FROM Students WHERE Id = '70B5FEEC-4BF4-4412-B208-B2E49BAE8731')
                BEGIN
                    INSERT INTO Students (Id, FirstName, LastName, ContactNo, Email, DepartmentId, CreatedOn, ModifiedOn)
                    VALUES ('70B5FEEC-4BF4-4412-B208-B2E49BAE8731', 'Turala', 'Midhin', 80345676890, 'midhin@gmail.com', '9E5930E3-D8DF-4D9C-874D-7E31BFAFA944', '2025-09-23', '2025-09-23')
                END;
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TABLE IF EXISTS Students");
            migrationBuilder.Sql("DROP TABLE IF EXISTS Departments");
        }
    }
}
