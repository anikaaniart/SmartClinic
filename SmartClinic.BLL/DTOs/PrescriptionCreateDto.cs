using System.ComponentModel.DataAnnotations;

namespace SmartClinic.BLL.DTOs;

public class PrescriptionCreateDto
{
    [Range(1, int.MaxValue)]
    public int MedicalRecordId { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    [Required]
    [MinLength(1)]
    public List<PrescriptionItemCreateDto> Items { get; set; } = [];
}

public class PrescriptionItemCreateDto
{
    [Required]
    [StringLength(150)]
    public string MedicineName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Dosage { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Frequency { get; set; } = string.Empty;

    [Range(1, 365)]
    public int DurationDays { get; set; }

    [StringLength(500)]
    public string? Instructions { get; set; }
}