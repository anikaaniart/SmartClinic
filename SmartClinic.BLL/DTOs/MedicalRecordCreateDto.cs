using System.ComponentModel.DataAnnotations;

namespace SmartClinic.BLL.DTOs;

public class MedicalRecordCreateDto
{
    [Range(1, int.MaxValue)]
    public int AppointmentId { get; set; }

    [Required]
    [StringLength(300)]
    public string Diagnosis { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string TreatmentNotes { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Prescription { get; set; }

    public DateOnly? FollowUpDate { get; set; }
}