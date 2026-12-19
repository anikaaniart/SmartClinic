using System;
using System.Collections.Generic;
using System.Text;

namespace SmartClinic.DAL.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public bool IsActive { get; set; }

        public Patient? Patient { get; set; }

        public Doctor? Doctor { get; set; }
    }
}
