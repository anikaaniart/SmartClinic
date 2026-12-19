using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SmartClinic.BLL.DTOs;

public class DoctorCreateDto
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int DepartmentId { get; set; }

    [Required]
    [StringLength(100)]
    public string Specialization { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Qualification { get; set; }

    [Range(typeof(decimal), "0.01", "999999.99")]
    public decimal ConsultationFee { get; set; }
}