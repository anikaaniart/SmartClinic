using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SmartClinic.DAL.Data;
using SmartClinic.DAL.Entities;

namespace SmartClinic.DAL.Repositories;

public interface IPatientRepository
{
    Task<Patient?> FindByUserIdAsync(int userId);
    Task AddAsync(Patient patient);
    Task SaveChangesAsync();
}

public class PatientRepository(ClinicDbContext context) : IPatientRepository
{
    public async Task AddAsync(Patient patient)
    {
        await context.Patients.AddAsync(patient);
        await context.SaveChangesAsync();
    }
    public Task<Patient?> FindByUserIdAsync(int userId) => context.Patients
        .Include(patient => patient.User)
        .FirstOrDefaultAsync(patient => patient.UserId == userId);

    public Task SaveChangesAsync() => context.SaveChangesAsync();
}