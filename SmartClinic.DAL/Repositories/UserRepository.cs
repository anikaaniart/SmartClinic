using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using SmartClinic.DAL.Data;
using SmartClinic.DAL.Entities;

namespace SmartClinic.DAL.Repositories;

public interface IUserRepository
{
    Task<User?> FindByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task AddAsync(User user);
    Task SaveChangesAsync();
}

public class UserRepository(ClinicDbContext context) : IUserRepository
{
    public Task<User?> FindByEmailAsync(string email) => context.Users.FirstOrDefaultAsync(userr  => userr.Email == email);

    public Task<bool> EmailExistsAsync(string email) => context.Users.AnyAsync(user => user.Email == email);

    public async Task AddAsync(User user)
    {
        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}
