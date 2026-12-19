using System;
using System.Collections.Generic;
using System.Text;

namespace SmartClinic.DAL.Entities
{
    public class Doctor
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int DepartmentId { get; set; }
        public string Specialization {  get; set; }
        public string? Qualification { get; set; }
        public decimal ConsultationFee { get; set; }

        public User User { get; set; }
        public Department Department { get; set; }

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
