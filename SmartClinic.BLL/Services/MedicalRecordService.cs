using AutoMapper;
using SmartClinic.BLL.DTOs;
using SmartClinic.DAL.Entities;
using SmartClinic.DAL.Repositories;

namespace SmartClinic.BLL.Services;

public interface IMedicalRecordService
{
    Task<MedicalRecordResponseDto> CreateAsync(int doctorUserId, MedicalRecordCreateDto dto);
    Task<List<MedicalRecordResponseDto>> GetForPatientAsync(int patientUserId);
    Task<List<MedicalRecordResponseDto>> GetForDoctorAsync(int doctorUserId);
}

public class MedicalRecordService(
    IPatientRepository patients,
    IAppointmentRepository appointments,
    IMedicalRecordRepository records,
    IMapper mapper) : IMedicalRecordService
{
    public async Task<MedicalRecordResponseDto> CreateAsync(
        int doctorUserId,
        MedicalRecordCreateDto dto)
    {
        var appointment = await appointments.FindAsync(dto.AppointmentId)
            ?? throw new KeyNotFoundException("Appointment not found.");

        if (appointment.Doctor.UserId != doctorUserId)
            throw new UnauthorizedAccessException("This appointment belongs to another doctor.");

        if (appointment.Status != AppointmentStatus.Booked)
            throw new InvalidOperationException("Only booked appointments can be completed.");

        if (appointment.AppointmentDate > DateTime.UtcNow)
            throw new InvalidOperationException("The appointment date is still in the future.");

        if (appointment.MedicalRecord is not null)
            throw new InvalidOperationException("A medical record already exists for this appointment.");

        var record = mapper.Map<MedicalRecord>(dto);
        record.AppointmentId = appointment.Id;
        record.Appointment = appointment;
        appointment.Status = AppointmentStatus.Completed;

        await records.AddAsync(record);
        return mapper.Map<MedicalRecordResponseDto>(record);
    }

    public async Task<List<MedicalRecordResponseDto>> GetForPatientAsync(int patientUserId)
    {
        var patient = await patients.FindByUserIdAsync(patientUserId)
            ?? throw new KeyNotFoundException("Patient profile not found.");

        return mapper.Map<List<MedicalRecordResponseDto>>(
            await records.GetForPatientAsync(patient.Id));
    }

    public async Task<List<MedicalRecordResponseDto>> GetForDoctorAsync(int doctorUserId)
    {
        return mapper.Map<List<MedicalRecordResponseDto>>(
            await records.GetForDoctorAsync(doctorUserId));
    }
}