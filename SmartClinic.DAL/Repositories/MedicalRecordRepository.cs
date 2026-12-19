using Microsoft.EntityFrameworkCore;
using SmartClinic.DAL.Data;
using SmartClinic.DAL.Entities;

namespace SmartClinic.DAL.Repositories;

public interface IMedicalRecordRepository
{
    Task AddAsync(MedicalRecord record);
    Task<List<MedicalRecord>> GetForPatientAsync(int patientId);
    Task<List<MedicalRecord>> GetForDoctorAsync(int doctorUserId);
    Task<MedicalRecord?> FindAsync(int id);
}

public class MedicalRecordRepository(ClinicDbContext context) : IMedicalRecordRepository
{
    private IQueryable<MedicalRecord> Query() =>
        context.MedicalRecords
            .Include(record => record.Appointment)
                .ThenInclude(appointment => appointment.Patient)
                    .ThenInclude(patient => patient.User)
            .Include(record => record.Appointment)
                .ThenInclude(appointment => appointment.Doctor)
                    .ThenInclude(doctor => doctor.User)
            .Include(record => record.PrescriptionOrder);

    public async Task AddAsync(MedicalRecord record)
    {
        await context.MedicalRecords.AddAsync(record);
        await context.SaveChangesAsync();
    }

    public Task<List<MedicalRecord>> GetForPatientAsync(int patientId) =>
        Query()
            .Where(record => record.Appointment.PatientId == patientId)
            .OrderByDescending(record => record.CreatedAt)
            .ToListAsync();

    public Task<List<MedicalRecord>> GetForDoctorAsync(int doctorUserId) =>
        Query()
            .Where(record => record.Appointment.Doctor.UserId == doctorUserId)
            .OrderByDescending(record => record.CreatedAt)
            .ToListAsync();

    public Task<MedicalRecord?> FindAsync(int id) =>
        Query().FirstOrDefaultAsync(record => record.Id == id);
}