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

        CreateMap<DoctorCreateDto, User>()
            .ForMember(user => user.PasswordHash, option => option.Ignore())
            .ForMember(user => user.Role, option => option.Ignore())
            .ForMember(user => user.Patient, option => option.Ignore())
            .ForMember(user => user.Doctor, option => option.Ignore());

        CreateMap<DoctorCreateDto, Doctor>()
            .ForMember(doctor => doctor.UserId, option => option.Ignore())
            .ForMember(doctor => doctor.User, option => option.Ignore())
            .ForMember(doctor => doctor.Department, option => option.Ignore());

        CreateMap<Doctor, DoctorResponseDto>()
            .ForMember(dto => dto.FullName, option => option.MapFrom(doctor => doctor.User.FullName))
            .ForMember(dto => dto.Email, option => option.MapFrom(doctor => doctor.User.Email))
            .ForMember(dto => dto.DepartmentName, option => option.MapFrom(doctor => doctor.Department.Name));

        CreateMap<DoctorUpdateDto, Doctor>()
            .ForMember(doctor => doctor.Id, option => option.Ignore())
            .ForMember(doctor => doctor.UserId, option => option.Ignore())
            .ForMember(doctor => doctor.User, option => option.Ignore())
            .ForMember(doctor => doctor.Department, option => option.Ignore());

        CreateMap<AppointmentCreateDto, Appointment>()
            .ForMember(appointment => appointment.Id, option => option.Ignore())
            .ForMember(appointment => appointment.PatientId, option => option.Ignore())
            .ForMember(appointment => appointment.Status, option => option.Ignore())
            .ForMember(appointment => appointment.Patient, option => option.Ignore())
            .ForMember(appointment => appointment.Doctor, option => option.Ignore());

        CreateMap<Appointment, AppointmentResponseDto>()
            .ForMember(dto => dto.PatientName,
                option => option.MapFrom(appointment => appointment.Patient.User.FullName))
            .ForMember(dto => dto.DoctorName,
                option => option.MapFrom(appointment => appointment.Doctor.User.FullName))
            .ForMember(dto => dto.DepartmentName,
                option => option.MapFrom(appointment => appointment.Doctor.Department.Name));

        CreateMap<MedicalRecordCreateDto, MedicalRecord>()
            .ForMember(record => record.Id, option => option.Ignore())
            .ForMember(record => record.CreatedAt, option => option.Ignore())
            .ForMember(record => record.Appointment, option => option.Ignore());

        CreateMap<MedicalRecord, MedicalRecordResponseDto>()
            .ForMember(dto => dto.PatientName,
                option => option.MapFrom(record => record.Appointment.Patient.User.FullName))
            .ForMember(dto => dto.DoctorName,
                option => option.MapFrom(record => record.Appointment.Doctor.User.FullName))
            .ForMember(dto => dto.AppointmentDate,
                option => option.MapFrom(record => record.Appointment.AppointmentDate));

        CreateMap<PrescriptionItemCreateDto, PrescriptionItem>()
            .ForMember(item => item.Id, option => option.Ignore())
            .ForMember(item => item.PrescriptionId, option => option.Ignore())
            .ForMember(item => item.Prescription, option => option.Ignore());
        
        CreateMap<PrescriptionCreateDto, Prescription>()
            .ForMember(prescription => prescription.Id, option => option.Ignore())
            .ForMember(prescription => prescription.CreatedAt, option => option.Ignore())
            .ForMember(prescription => prescription.MedicalRecord, option => option.Ignore());

        CreateMap<Prescription, PrescriptionResponseDto>()
            .ForMember(dto => dto.PatientName,
                option => option.MapFrom(prescription =>
                    prescription.MedicalRecord.Appointment.Patient.User.FullName))
            .ForMember(dto => dto.DoctorName,
                option => option.MapFrom(prescription =>
                    prescription.MedicalRecord.Appointment.Doctor.User.FullName));


    }
}
