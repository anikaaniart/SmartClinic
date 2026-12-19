using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using SmartClinic.BLL.DTOs;
using SmartClinic.DAL.Entities;
using SmartClinic.DAL.Repositories;

namespace SmartClinic.BLL.Services;

public interface IDepartmentService
{
    Task<List<DepartmentResponseDto>> GetAllAsync();
    Task<DepartmentResponseDto> GetAsync(int id);
    Task<DepartmentResponseDto> CreateAsync(DepartmentCreateDto dto);
    Task<DepartmentResponseDto> UpdateAsync(int id, DepartmentUpdateDto dto);
    Task DeleteAsync(int id);
}

public class DepartmentService(
    IDepartmentRepository departments,
    IMapper mapper) : IDepartmentService
{
    public async Task<List<DepartmentResponseDto>> GetAllAsync() =>
        mapper.Map<List<DepartmentResponseDto>>(
            await departments.GetAllAsync());

    public async Task<DepartmentResponseDto> GetAsync(int id) =>
        mapper.Map<DepartmentResponseDto>(await FindAsync(id));

    public async Task<DepartmentResponseDto> CreateAsync(DepartmentCreateDto dto)
    {
        var name = dto.Name.Trim();

        if (await departments.NameExistsAsync(name))
            throw new InvalidOperationException("Department name already exists.");

        var department = mapper.Map<Department>(dto);
        department.Name = name;

        await departments.AddAsync(department);
        return mapper.Map<DepartmentResponseDto>(department);
    }

    public async Task<DepartmentResponseDto> UpdateAsync(
        int id,
        DepartmentUpdateDto dto)
    {
        var department = await FindAsync(id);
        var name = dto.Name.Trim();

        if (await departments.NameExistsAsync(name, id))
            throw new InvalidOperationException("Department name already exists.");

        mapper.Map(dto, department);
        department.Name = name;

        await departments.SaveChangesAsync();
        return mapper.Map<DepartmentResponseDto>(department);
    }

    public async Task DeleteAsync(int id)
    {
        var department = await FindAsync(id);

        if (await departments.HasDoctorsAsync(id))
            throw new InvalidOperationException(
                "Cannot delete a department that has doctors.");

        await departments.DeleteAsync(department);
    }

    private async Task<Department> FindAsync(int id) =>
        await departments.FindAsync(id)
        ?? throw new KeyNotFoundException("Department not found.");
}