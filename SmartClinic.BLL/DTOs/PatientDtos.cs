using System;
using System.Collections.Generic;
using System.Text;

namespace SmartClinic.BLL.DTOs;

public class PatientProfileDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
}
