using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using SmartClinic.BLL.DTOs;
using SmartClinic.DAL.Entities;
using SmartClinic.DAL.Repositories;

namespace SmartClinic.BLL.Services;

public interface IDoctorService
{
    Task<List<DoctorResponseDto>> GetAllAsync();
    Task<DoctorResponseDto> GetAsync(int id);
    Task<DoctorResponseDto> CreateAsync(DoctorCreateDto dto);
    Task<DoctorResponseDto> UpdateAsync(int id, DoctorUpdateDto dto);
    Task DeleteAsync(int id);
}

public class DoctorService(
    IUserRepository users,
    IDoctorRepository doctors,
    IDepartmentRepository departments,
    IMapper mapper) : IDoctorService
{
    public async Task<List<DoctorResponseDto>> GetAllAsync() =>
        mapper.Map<List<DoctorResponseDto>>(await doctors.GetAllAsync());

    public async Task<DoctorResponseDto> GetAsync(int id)
    {
        var doctor = await doctors.FindAsync(id)
            ?? throw new KeyNotFoundException("Doctor not found.");

        return mapper.Map<DoctorResponseDto>(doctor);
    }

    public async Task<DoctorResponseDto> CreateAsync(DoctorCreateDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await users.EmailExistsAsync(email))
            throw new InvalidOperationException("This email is already registered.");

        if (await departments.FindAsync(dto.DepartmentId) is null)
            throw new KeyNotFoundException("Department not found.");

        var user = mapper.Map<User>(dto);
        user.Email = email;
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        user.Role = UserRole.Doctor;

        await users.AddAsync(user);

        var doctor = mapper.Map<Doctor>(dto);
        doctor.UserId = user.Id;

        await doctors.AddAsync(doctor);

        var savedDoctor = await doctors.FindAsync(doctor.Id)
            ?? throw new InvalidOperationException("Doctor could not be loaded.");

        return mapper.Map<DoctorResponseDto>(savedDoctor);
    }

    public async Task<DoctorResponseDto> UpdateAsync(int id, DoctorUpdateDto dto)
    {
        var doctor = await doctors.FindAsync(id);
        if (doctor is null)
            throw new KeyNotFoundException("Doctor not found.");

        var department = await departments.FindAsync(dto.DepartmentId);
        if (department is null)
            throw new KeyNotFoundException("Department not found.");

        mapper.Map(dto, doctor);
        doctor.Department = department;

        await doctors.SaveChangesAsync();

        return mapper.Map<DoctorResponseDto>(doctor);
    }

    public async Task DeleteAsync(int id)
    {
        var doctor = await doctors.FindAsync(id);
        if (doctor is null)
            throw new KeyNotFoundException("Doctor not found.");

        await doctors.DeleteAsync(doctor);
    }
}