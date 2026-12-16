using System;

namespace ClinicApp.Models
{
    public class Patient : Person
    {
        public int Id { get; set; }
        public string NationalId { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string Gender { get; set; } = "Male"; // 'Male', 'Female', 'Other'
        public string Address { get; set; } = string.Empty;
    }
}