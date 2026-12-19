using System;
using System.Collections.Generic;
using System.Text;

using AutoMapper;
using SmartClinic.BLL.DTOs;
using SmartClinic.DAL.Repositories;

namespace SmartClinic.BLL.Services;

public interface IPatientService
{
    Task<PatientProfileDto> GetMyProfileAsync(int userId);

    Task<PatientProfileDto> UpdateMyProfileAsync(int userId, UpdatePatientProfileDto dto);
}

public class PatientService(IPatientRepository patients, IMapper mapper) : IPatientService
{
    public async Task<PatientProfileDto> GetMyProfileAsync(int userId)
    {
        var patient = await patients.FindByUserIdAsync(userId)
            ?? throw new KeyNotFoundException("Patient profile not found.");

        return mapper.Map<PatientProfileDto>(patient);
    }

    public async Task<PatientProfileDto> UpdateMyProfileAsync(int userId, UpdatePatientProfileDto dto)
    {
        var patient = await patients.FindByUserIdAsync(userId)
            ?? throw new KeyNotFoundException("Patient profile not found.");

        mapper.Map(dto, patient);
        await patients.SaveChangesAsync();

        return mapper.Map<PatientProfileDto>(patient);
    }
}