using System;
using System.Collections.Generic;
using System.Text;

namespace SmartClinic.DAL.Entities
{
    public enum UserRole
    {
        Admin = 1,
        Doctor = 2,
        Patient = 3,
    }

    public enum AppointmentStatus
    {
        Booked = 1,
        Cancelled = 2,
        Completed = 3
    }
}
