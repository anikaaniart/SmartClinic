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

        public DbSet<Appointment> Appointments { get; set; }

        public DbSet<MedicalRecord> MedicalRecords { get; set; }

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

            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.HasKey(appointment => appointment.Id);

                entity.Property(appointment => appointment.Reason)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.HasIndex(appointment => new
                {
                    appointment.DoctorId,
                    appointment.AppointmentDate
                }).IsUnique().HasFilter("[Status] <> 2");

                entity.HasOne(appointment => appointment.Patient)
                    .WithMany(patient => patient.Appointments)
                    .HasForeignKey(appointment => appointment.PatientId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(appointment => appointment.Doctor)
                    .WithMany(doctor => doctor.Appointments)
                    .HasForeignKey(appointment => appointment.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<MedicalRecord>(entity =>
            {
                entity.HasKey(record => record.Id);

                entity.HasIndex(record => record.AppointmentId)
                    .IsUnique();

                entity.Property(record => record.Diagnosis)
                    .HasMaxLength(300)
                    .IsRequired();

                entity.Property(record => record.TreatmentNotes)
                    .HasMaxLength(2000)
                    .IsRequired();

                entity.Property(record => record.Prescription)
                    .HasMaxLength(2000);

                entity.HasOne(record => record.Appointment)
                    .WithOne(appointment => appointment.MedicalRecord)
                    .HasForeignKey<MedicalRecord>(record => record.AppointmentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
