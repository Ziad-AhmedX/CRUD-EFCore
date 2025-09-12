using CRUD_Project.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_Project.Data
{
   public class AppDbContext : DbContext
    {
        public AppDbContext() { Database.EnsureCreated(); }
      
        public DbSet<Employee> Employees { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<Project> Projects { get; set; }

        public DbSet<ProjectEmployee> projectEmployees { get; set; }    

      
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
                
                optionsBuilder.UseSqlite(@"Data Source = ..\..\..\Data\App.db");
            
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>(a =>
            {
                a.HasKey(s => s.Id);
                a.Property(s => s.Id).ValueGeneratedOnAdd();
                a.Property(s => s.FName).IsRequired().HasMaxLength(15);
                a.Property(s => s.LName).IsRequired().HasMaxLength(15);
                a.Property(s => s.Age).IsRequired();
                a.Property(s => s.DeptId).IsRequired(false);

                a.HasOne(s => s.Department)
                .WithMany(s => s.Employees)
                .HasForeignKey(s => s.DeptId).IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);
                ;
            });

            modelBuilder.Entity<Department>(a =>
            {

                a.HasKey(s => s.Id);
                a.Property(s => s.Id).ValueGeneratedNever();
                a.Property(s => s.Name).IsRequired();   

            });

            modelBuilder.Entity<Project>(a =>
            {
                a.HasKey(s => s.Id);
                a.Property(s => s.Id).IsRequired().ValueGeneratedNever();
                a.Property(s => s.Name).IsRequired().HasMaxLength(20);
                a.Property(s => s.City).IsRequired(false).HasMaxLength(15);
                a.Property(s => s.Location).IsRequired(false).HasMaxLength(30);   
            });

            modelBuilder.Entity<ProjectEmployee>(a => 
            {

                a.HasKey(s => new { s.EmpId, s.ProjId });
                a.Property(s => s.EmpId).IsRequired().ValueGeneratedNever();
                a.Property(s => s.ProjId).IsRequired().ValueGeneratedNever();
                a.Property(s => s.WorkHours).IsRequired(false);

                a.HasOne(s => s.Employee)
                .WithMany(s => s.EmployeeProjects)
                .HasForeignKey(s => s.EmpId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

                a.HasOne(s => s.Project)
               .WithMany(s => s.ProjectEmployees)
               .HasForeignKey(s => s.ProjId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade);


            });
        } 
    }   
}
