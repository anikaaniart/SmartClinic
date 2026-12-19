using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using SmartClinic.BLL.DTOs;
using SmartClinic.DAL.Entities;

namespace SmartClinic.BLL.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<RegisterPatientDto, User>()
            .ForMember(user => user.PasswordHash, option => option.Ignore())
            .ForMember(user => user.Role, option => option.Ignore())
            .ForMember(user => user.Patient, option => option.Ignore());

        CreateMap<RegisterPatientDto, Patient>()
            .ForMember(patient => patient.UserId, option => option.Ignore())
            .ForMember(patient => patient.User, option => option.Ignore());

        CreateMap<Patient, PatientProfileDto>()
            .ForMember(dto => dto.FullName, option => option.MapFrom(patient => patient.User.FullName))
            .ForMember(dto => dto.Email, option => option.MapFrom(patient => patient.User.Email));

        CreateMap<UpdatePatientProfileDto, Patient>()
            .ForMember(patient => patient.Id, option => option.Ignore())
            .ForMember(patient => patient.UserId, option => option.Ignore())
            .ForMember(patient => patient.User, option => option.Ignore());

        CreateMap<DepartmentCreateDto, Department>();
        CreateMap<DepartmentUpdateDto, Department>();
        CreateMap<Department, DepartmentResponseDto>();
    }
}
