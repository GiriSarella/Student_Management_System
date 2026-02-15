using Microsoft.EntityFrameworkCore;
using Student_Management_System.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Student_Management_System.Data
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> dbContextOptions)
            : base(dbContextOptions) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //  Configure relationship (1 Department → Many Students)
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Department)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.DepartmentId);

            //  Seed Departments
            var departments = new List<Department>()
            {
                new Department()
                {
                    Id = Guid.Parse("0EABF1EF-088D-4698-9377-BCFC49D9227F"),
                    DeptHeadName = "Venkat Akkineni",
                    DeptName = "CSE",
                    CreatedOn = new DateTime(2025, 9, 23, 0, 0, 0, DateTimeKind.Utc),
                    ModifiedOn = new DateTime(2025, 9, 23, 0, 0, 0, DateTimeKind.Utc)
                },
                new Department()
                {
                    Id = Guid.Parse("9E5930E3-D8DF-4D9C-874D-7E31BFAFA944"),
                    DeptHeadName = "Pawan Konidela",
                    DeptName = "MECH",
                    CreatedOn = new DateTime(2025, 9, 23, 0, 0, 0, DateTimeKind.Utc),
                    ModifiedOn = new DateTime(2025, 9, 23, 0, 0, 0, DateTimeKind.Utc)
                }
            };
            modelBuilder.Entity<Department>().HasData(departments);

            //  Seed Students
            var students = new List<Student>()
            {
                new Student()
                {
                    Id = Guid.Parse("88BC472B-4883-40A9-BF9A-2B6062189F10"),
                    FirstName = "Sarella",
                    LastName = "Giri Subhash",
                    Email = "subhash@gmail.com",
                    ContactNo = 12345676890,
                    CreatedOn = new DateTime(2025, 9, 23, 0, 0, 0, DateTimeKind.Utc),
                    ModifiedOn = new DateTime(2025, 9, 23, 0, 0, 0, DateTimeKind.Utc),
                    DepartmentId = Guid.Parse("0EABF1EF-088D-4698-9377-BCFC49D9227F")
                },
                new Student()
                {
                    Id = Guid.Parse("70B5FEEC-4BF4-4412-B208-B2E49BAE8731"),
                    FirstName = "Turala",
                    LastName = "Midhin",
                    Email = "midhin@gmail.com",
                    ContactNo = 80345676890,
                    CreatedOn = new DateTime(2025, 9, 23, 0, 0, 0, DateTimeKind.Utc),
                    ModifiedOn = new DateTime(2025, 9, 23, 0, 0, 0, DateTimeKind.Utc),
                    DepartmentId = Guid.Parse("9E5930E3-D8DF-4D9C-874D-7E31BFAFA944")
                }
            };
            modelBuilder.Entity<Student>().HasData(students);
        }

        // Override SaveChanges to automatically handle timestamps
        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return await base.SaveChangesAsync(cancellationToken);
        }

        // Helper method to update CreatedOn and ModifiedOn
        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => (e.Entity is Student || e.Entity is Department)
                            && (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                if (entry.Entity is Student student)
                {
                    if (entry.State == EntityState.Added)
                        student.CreatedOn = DateTime.UtcNow;

                    student.ModifiedOn = DateTime.UtcNow;
                }
                else if (entry.Entity is Department dept)
                {
                    if (entry.State == EntityState.Added)
                        dept.CreatedOn = DateTime.UtcNow;

                    dept.ModifiedOn = DateTime.UtcNow;
                }
            }
        }
    }
}
