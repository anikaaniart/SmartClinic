namespace SmartClinic.BLL.DTOs;

public class PrescriptionResponseDto
{
    public int Id { get; set; }
    public int MedicalRecordId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string? Notes { get; set; }
    public List<PrescriptionItemResponseDto> Items { get; set; } = [];
}

public class PrescriptionItemResponseDto
{
    public int Id { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public string Dosage { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public string? Instructions { get; set; }
}