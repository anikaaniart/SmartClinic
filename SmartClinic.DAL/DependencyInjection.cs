using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SmartClinic.DAL.Data;
using SmartClinic.DAL.Repositories;

namespace SmartClinic.DAL;

public static class DependencyInjection
{
    public static IServiceCollection AddDataLayer(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<ClinicDbContext>(options =>  options.UseSqlServer(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPatientRepository, PatientRepository>();

        services.AddScoped<IDepartmentRepository, DepartmentRepository>();

        services.AddScoped<IDoctorRepository, DoctorRepository>();

        services.AddScoped<IAppointmentRepository, AppointmentRepository>();

        services.AddScoped<IMedicalRecordRepository, MedicalRecordRepository>();

        services.AddScoped<IPrescriptionRepository, PrescriptionRepository>();

        return services;
    }
}
