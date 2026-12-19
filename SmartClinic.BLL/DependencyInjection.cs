using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SmartClinic.DAL;
using SmartClinic.BLL.Services;

namespace SmartClinic.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLayer(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDataLayer(connectionString);
        services.AddAutoMapper(_ => { }, typeof(DependencyInjection).Assembly);

        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<IPatientService, PatientService>();

        services.AddScoped<IDepartmentService, DepartmentService>();

        services.AddScoped<IDoctorService, DoctorService>();

        services.AddScoped<IAppointmentService, AppointmentService>();

        services.AddScoped<IMedicalRecordService, MedicalRecordService>();

        services.AddScoped<IPrescriptionService, PrescriptionService>();

        return services;
    }
}
