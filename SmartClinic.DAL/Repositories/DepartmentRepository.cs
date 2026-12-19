using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SmartClinic.DAL.Data;
using SmartClinic.DAL.Entities;

namespace SmartClinic.DAL.Repositories;

public interface IDepartmentRepository
{
    Task<List<Department>> GetAllAsync();
    Task<Department?> FindAsync(int id);
    Task<bool> NameExistsAsync(string name, int? exceptId = null);
    Task AddAsync(Department department);
    Task SaveChangesAsync();
    Task DeleteAsync(Department department);
    Task<bool> HasDoctorsAsync(int departmentId);
}

public class DepartmentRepository(ClinicDbContext context)
    : IDepartmentRepository
{
    public Task<List<Department>> GetAllAsync() =>
        context.Departments
            .OrderBy(department => department.Name)
            .ToListAsync();

    public Task<Department?> FindAsync(int id) =>
        context.Departments.FirstOrDefaultAsync(department => department.Id == id);

    public Task<bool> NameExistsAsync(string name, int? exceptId = null)
    {
        var query = context.Departments.Where(department => department.Name == name);

        if (exceptId.HasValue)
        {
            query = query.Where(department => department.Id != exceptId.Value);
        }
            
        return query.AnyAsync();
    }

    public async Task AddAsync(Department department)
    {
        await context.Departments.AddAsync(department);
        await context.SaveChangesAsync();
    }

    public Task SaveChangesAsync() => context.SaveChangesAsync();

    public async Task DeleteAsync(Department department)
    {
        context.Departments.Remove(department);
        await context.SaveChangesAsync();
    }

    public Task<bool> HasDoctorsAsync(int departmentId) =>
    context.Doctors.AnyAsync(doctor => doctor.DepartmentId == departmentId);
}