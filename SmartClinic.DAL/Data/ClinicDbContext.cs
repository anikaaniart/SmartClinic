using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SmartClinic.DAL.Entities;

namespace SmartClinic.DAL.Data
{
    internal class ClinicDbContext : DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Patient> Patients { get; set; }
        
        protected override void OnModelCreating (ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasIndex(user => user.Email).IsUnique();

            modelBuilder.Entity<Patient>().HasIndex(patient => patient.UserId).IsUnique();

            modelBuilder.Entity<Patient>().HasOne(patient => patient.User).WithOne(user => user.Patient).HasForeignKey<Patient>(patient => patient.UserId);
        }
    }
}
