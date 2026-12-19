using AutoMapper;
using SmartClinic.BLL.DTOs;
using SmartClinic.DAL.Entities;
using SmartClinic.DAL.Repositories;

namespace SmartClinic.BLL.Services;

public interface IPrescriptionService
{
    Task<PrescriptionResponseDto> CreateAsync(int doctorUserId, PrescriptionCreateDto dto);
    Task<List<PrescriptionResponseDto>> GetForPatientAsync(int patientUserId);
    Task<List<PrescriptionResponseDto>> GetForDoctorAsync(int doctorUserId);
}

public class PrescriptionService(
    IMedicalRecordRepository medicalRecords,
    IPrescriptionRepository prescriptions,
    IPatientRepository patients,
    IMapper mapper) : IPrescriptionService
{
    public async Task<PrescriptionResponseDto> CreateAsync(
        int doctorUserId,
        PrescriptionCreateDto dto)
    {
        var record = await medicalRecords.FindAsync(dto.MedicalRecordId)
            ?? throw new KeyNotFoundException("Medical record not found.");

        if (record.Appointment.Doctor.UserId != doctorUserId)
            throw new UnauthorizedAccessException("This record belongs to another doctor.");

        if (record.Appointment.Status != AppointmentStatus.Completed)
            throw new InvalidOperationException("Prescription requires a completed appointment.");

        if (record.PrescriptionOrder is not null)
            throw new InvalidOperationException("A prescription already exists for this record.");

        var prescription = mapper.Map<Prescription>(dto);
        prescription.MedicalRecordId = record.Id;
        prescription.MedicalRecord = record;

        await prescriptions.AddAsync(prescription);
        return mapper.Map<PrescriptionResponseDto>(prescription);
    }

    public async Task<List<PrescriptionResponseDto>> GetForPatientAsync(int patientUserId)
    {
        var patient = await patients.FindByUserIdAsync(patientUserId)
            ?? throw new KeyNotFoundException("Patient profile not found.");

        return mapper.Map<List<PrescriptionResponseDto>>(
            await prescriptions.GetForPatientAsync(patient.Id));
    }

    public async Task<List<PrescriptionResponseDto>> GetForDoctorAsync(int doctorUserId)
    {
        return mapper.Map<List<PrescriptionResponseDto>>(
            await prescriptions.GetForDoctorAsync(doctorUserId));
    }
}