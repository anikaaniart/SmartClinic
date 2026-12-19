using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SmartClinic.DAL.Data;
using SmartClinic.DAL.Entities;

namespace SmartClinic.DAL.Repositories;

public interface IDoctorRepository
{
    Task<List<Doctor>> GetAllAsync();
    Task<Doctor?> FindAsync(int id);
    Task AddAsync(Doctor doctor);
    Task DeleteAsync(Doctor doctor);
    Task SaveChangesAsync();
}

public class DoctorRepository(ClinicDbContext context) : IDoctorRepository
{
    public Task<List<Doctor>> GetAllAsync() =>
        context.Doctors
            .Include(doctor => doctor.User)
            .Include(doctor => doctor.Department)
            .OrderBy(doctor => doctor.User.FullName)
            .ToListAsync();

    public Task<Doctor?> FindAsync(int id) =>
        context.Doctors
            .Include(doctor => doctor.User)
            .Include(doctor => doctor.Department)
            .FirstOrDefaultAsync(doctor => doctor.Id == id);

    public async Task AddAsync(Doctor doctor)
    {
        await context.Doctors.AddAsync(doctor);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Doctor doctor)
    {
        context.Doctors.Remove(doctor);
        context.Users.Remove(doctor.User);
        await context.SaveChangesAsync();
    }

    public Task SaveChangesAsync() => context.SaveChangesAsync();
}