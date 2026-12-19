using AutoMapper;
using SmartClinic.BLL.DTOs;
using SmartClinic.DAL.Entities;
using SmartClinic.DAL.Repositories;

namespace SmartClinic.BLL.Services;

public interface IAppointmentService
{
    Task<AppointmentResponseDto> CreateAsync(int userId, AppointmentCreateDto dto);
    Task<List<AppointmentResponseDto>> GetMyAsync(int userId);
    Task CancelAsync(int userId, int appointmentId);
}

public class AppointmentService(
    IPatientRepository patients,
    IDoctorRepository doctors,
    IAppointmentRepository appointments,
    IMapper mapper) : IAppointmentService
{
    public async Task<AppointmentResponseDto> CreateAsync(
        int userId,
        AppointmentCreateDto dto)
    {
        if (dto.AppointmentDate <= DateTime.UtcNow)
            throw new InvalidOperationException("Appointment date must be in the future.");

        var patient = await patients.FindByUserIdAsync(userId)
            ?? throw new KeyNotFoundException("Patient profile not found.");

        var doctor = await doctors.FindAsync(dto.DoctorId)
            ?? throw new KeyNotFoundException("Doctor not found.");

        if (await appointments.IsBookedAsync(dto.DoctorId, dto.AppointmentDate))
            throw new InvalidOperationException("Doctor already has an appointment at this time.");

        var appointment = mapper.Map<Appointment>(dto);
        appointment.PatientId = patient.Id;
        appointment.Patient = patient;
        appointment.DoctorId = doctor.Id;
        appointment.Doctor = doctor;
        appointment.Status = AppointmentStatus.Booked;

        await appointments.AddAsync(appointment);

        return mapper.Map<AppointmentResponseDto>(appointment);
    }

    public async Task<List<AppointmentResponseDto>> GetMyAsync(int userId)
    {
        var patient = await patients.FindByUserIdAsync(userId)
            ?? throw new KeyNotFoundException("Patient profile not found.");

        var result = await appointments.GetForPatientAsync(patient.Id);
        return mapper.Map<List<AppointmentResponseDto>>(result);
    }

    public async Task CancelAsync(int userId, int appointmentId)
    {
        var appointment = await appointments.FindAsync(appointmentId)
            ?? throw new KeyNotFoundException("Appointment not found.");

        if (appointment.Patient.UserId != userId)
            throw new UnauthorizedAccessException("You cannot cancel another patient's appointment.");

        if (appointment.Status != AppointmentStatus.Booked)
            throw new InvalidOperationException("Only booked appointments can be cancelled.");

        appointment.Status = AppointmentStatus.Cancelled;
        await appointments.SaveChangesAsync();
    }
}