using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SmartClinic.DAL.Entities;

namespace SmartClinic.DAL.Data
{
    public class ClinicDbContext : DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Doctor> Doctors { get; set; } 
        
        protected override void OnModelCreating (ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasIndex(user => user.Email).IsUnique();

            modelBuilder.Entity<Patient>().HasIndex(patient => patient.UserId).IsUnique();

            modelBuilder.Entity<Patient>().HasOne(patient => patient.User).WithOne(user => user.Patient)
                .HasForeignKey<Patient>(patient => patient.UserId);

            modelBuilder.Entity<Department>().HasIndex(department => department.Name).IsUnique();

            modelBuilder.Entity<Doctor>().HasIndex(doctor => doctor.UserId).IsUnique();

            modelBuilder.Entity<Doctor>().HasOne(doctor => doctor.User).WithOne(user => user.Doctor)
                .HasForeignKey<Doctor>(doctor => doctor.UserId);

            modelBuilder.Entity<Doctor>().HasOne(doctor => doctor.Department).WithMany(department => department.Doctors)
                .HasForeignKey(doctor => doctor.DepartmentId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Doctor>().Property(doctor => doctor.ConsultationFee).HasPrecision(10, 2);
        }
    }
}
