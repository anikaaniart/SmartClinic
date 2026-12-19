using System;
using System.Collections.Generic;
using System.Text;

namespace SmartClinic.BLL.DTOs;

public class DoctorResponseDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string? Qualification { get; set; }
    public decimal ConsultationFee { get; set; }
}