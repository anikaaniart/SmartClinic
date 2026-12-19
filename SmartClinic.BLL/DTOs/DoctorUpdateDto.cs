using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SmartClinic.BLL.DTOs;

public class DoctorUpdateDto
{
    [Range(1, int.MaxValue)]
    public int DepartmentId { get; set; }

    [Required]
    [StringLength(100)]
    public string Specialization { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Qualification { get; set; }

    [Range(typeof(decimal), "0", "1000000")]
    public decimal ConsultationFee { get; set; }
}