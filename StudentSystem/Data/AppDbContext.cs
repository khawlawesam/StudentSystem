using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using StudentSystem;
using StudentSystem.Models;

namespace StudentSystem.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string dbPath = Path.Combine(FileSystem.AppDataDirectory, "StudentSystem.db");
                optionsBuilder.UseSqlite($"Filename={dbPath}");
            }

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>()
                .HasMany(d => d.Students)
                .WithOne(s => s.Department)
                .HasForeignKey(s => s.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Department>().HasData(
             new Department { Id = 1, Name = "علوم الحاسوب" },
             new Department { Id = 2, Name = "نظم المعلومات" },
             new Department { Id = 3, Name = "الشبكات" }
             );
        }

    }
}
