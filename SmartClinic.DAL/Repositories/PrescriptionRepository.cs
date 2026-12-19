using Microsoft.EntityFrameworkCore;
using SmartClinic.DAL.Data;
using SmartClinic.DAL.Entities;

namespace SmartClinic.DAL.Repositories;

public interface IPrescriptionRepository
{
    Task AddAsync(Prescription prescription);
    Task<List<Prescription>> GetForPatientAsync(int patientId);
    Task<List<Prescription>> GetForDoctorAsync(int doctorUserId);
}

public class PrescriptionRepository(ClinicDbContext context) : IPrescriptionRepository
{
    private IQueryable<Prescription> Query() =>
        context.Prescriptions
            .Include(prescription => prescription.Items)
            .Include(prescription => prescription.MedicalRecord)
                .ThenInclude(record => record.Appointment)
                    .ThenInclude(appointment => appointment.Patient)
                        .ThenInclude(patient => patient.User)
            .Include(prescription => prescription.MedicalRecord)
                .ThenInclude(record => record.Appointment)
                    .ThenInclude(appointment => appointment.Doctor)
                        .ThenInclude(doctor => doctor.User);

    public async Task AddAsync(Prescription prescription)
    {
        await context.Prescriptions.AddAsync(prescription);
        await context.SaveChangesAsync();
    }

    public Task<List<Prescription>> GetForPatientAsync(int patientId) =>
        Query()
            .Where(prescription =>
                prescription.MedicalRecord.Appointment.PatientId == patientId)
            .OrderByDescending(prescription => prescription.CreatedAt)
            .ToListAsync();

    public Task<List<Prescription>> GetForDoctorAsync(int doctorUserId) =>
        Query()
            .Where(prescription =>
                prescription.MedicalRecord.Appointment.Doctor.UserId == doctorUserId)
            .OrderByDescending(prescription => prescription.CreatedAt)
            .ToListAsync();
}