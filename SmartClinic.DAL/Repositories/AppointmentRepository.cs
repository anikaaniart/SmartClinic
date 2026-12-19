using Microsoft.EntityFrameworkCore;
using SmartClinic.DAL.Data;
using SmartClinic.DAL.Entities;

namespace SmartClinic.DAL.Repositories;

public interface IAppointmentRepository
{
    Task<bool> IsBookedAsync(int doctorId, DateTime appointmentDate);
    Task AddAsync(Appointment appointment);
    Task<List<Appointment>> GetForPatientAsync(int patientId);
    Task<Appointment?> FindAsync(int id);
    Task SaveChangesAsync();
}

public class AppointmentRepository(ClinicDbContext context) : IAppointmentRepository
{
    public Task<bool> IsBookedAsync(int doctorId, DateTime appointmentDate) =>
        context.Appointments.AnyAsync(appointment =>
            appointment.DoctorId == doctorId &&
            appointment.AppointmentDate == appointmentDate &&
            appointment.Status != AppointmentStatus.Cancelled);

    public async Task AddAsync(Appointment appointment)
    {
        await context.Appointments.AddAsync(appointment);
        await context.SaveChangesAsync();
    }

    public Task<List<Appointment>> GetForPatientAsync(int patientId) =>
        context.Appointments
            .Include(appointment => appointment.Patient)
                .ThenInclude(patient => patient.User)
            .Include(appointment => appointment.Doctor)
                .ThenInclude(doctor => doctor.User)
            .Include(appointment => appointment.Doctor)
                .ThenInclude(doctor => doctor.Department)
            .Where(appointment => appointment.PatientId == patientId)
            .OrderByDescending(appointment => appointment.AppointmentDate)
            .ToListAsync();

    public Task<Appointment?> FindAsync(int id) =>
        context.Appointments
            .Include(appointment => appointment.Patient)
                .ThenInclude(patient => patient.User)
            .Include(appointment => appointment.Doctor)
                .ThenInclude(doctor => doctor.User)
            .Include(appointment => appointment.Doctor)
                .ThenInclude(doctor => doctor.Department)
            .Include(appointment => appointment.MedicalRecord)
            .FirstOrDefaultAsync(appointment => appointment.Id == id);

    public Task SaveChangesAsync() => context.SaveChangesAsync();
}