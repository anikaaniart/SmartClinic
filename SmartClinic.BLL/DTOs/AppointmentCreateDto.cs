using System.ComponentModel.DataAnnotations;

namespace SmartClinic.BLL.DTOs;

public class AppointmentCreateDto
{
    [Range(1, int.MaxValue)]
    public int DoctorId { get; set; }

    [Required]
    public DateTime AppointmentDate { get; set; }

    [Required]
    [StringLength(500)]
    public string Reason { get; set; } = string.Empty;
}