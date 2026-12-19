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
}

public class PatientService(
    IPatientRepository patients,
    IMapper mapper) : IPatientService
{
    public async Task<PatientProfileDto> GetMyProfileAsync(int userId)
    {
        var patient = await patients.FindByUserIdAsync(userId)
            ?? throw new KeyNotFoundException("Patient profile not found.");

        return mapper.Map<PatientProfileDto>(patient);
    }
}