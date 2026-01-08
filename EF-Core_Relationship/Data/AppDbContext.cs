using EF_Core_Relationships.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_Core_Relationships.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeDetails> EmployeeDetails { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<EmployeeProject> EmployeeProjects { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // -----------------------------
            // Employee
            // -----------------------------
            modelBuilder.Entity<Employee>()
                .HasKey(e => e.EmployeeId);

            modelBuilder.Entity<Employee>()
                .Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Employee>()
                .Property(e => e.LastName)
                .HasMaxLength(50);

            modelBuilder.Entity<Employee>()
                .Property(e => e.Salary);

            // One-to-One: Employee -> EmployeeDetails
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.EmployeeDetails)
                .WithOne(ed => ed.Employee)
                .HasForeignKey<EmployeeDetails>(ed => ed.EmployeeId);

            // One-to-Many: Manager -> Employees
            modelBuilder.Entity<Employee>()
                .HasOne(e => e.Manager)
                .WithMany(m => m.Employees)
                .HasForeignKey(e => e.ManagerId);

            // -----------------------------
            // EmployeeDetails
            // -----------------------------
            modelBuilder.Entity<EmployeeDetails>()
                .HasKey(ed => ed.EmployeeId);

            modelBuilder.Entity<EmployeeDetails>()
                .Property(ed => ed.Address)
                .HasMaxLength(100);

            modelBuilder.Entity<EmployeeDetails>()
                .Property(ed => ed.PhoneNumber);

            // -----------------------------
            // Manager
            // -----------------------------
            modelBuilder.Entity<Manager>()
                .HasKey(m => m.ManagerId);

            modelBuilder.Entity<Manager>()
                .Property(m => m.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            // -----------------------------
            // Project
            // -----------------------------
            modelBuilder.Entity<Project>()
                .HasKey(p => p.ProjectId);

            modelBuilder.Entity<Project>()
                .Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            // -----------------------------
            // EmployeeProject (Many-to-Many)
            // -----------------------------
            modelBuilder.Entity<EmployeeProject>()
                .HasKey(ep => new { ep.EmployeeId, ep.ProjectId });

            modelBuilder.Entity<EmployeeProject>()
                .HasOne(ep => ep.Employee)
                .WithMany(e => e.EmployeeProjects)
                .HasForeignKey(ep => ep.EmployeeId);

            modelBuilder.Entity<EmployeeProject>()
                .HasOne(ep => ep.Project)
                .WithMany(p => p.EmployeeProjects)
                .HasForeignKey(ep => ep.ProjectId);
        }
    }
}
