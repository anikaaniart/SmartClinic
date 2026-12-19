namespace SmartClinic.DAL.Entities;

public class Appointment
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Booked;

    public Patient Patient { get; set; } = null!;
    public Doctor Doctor { get; set; } = null!;

    public MedicalRecord? MedicalRecord { get; set; }
}