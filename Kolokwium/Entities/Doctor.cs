using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium.Entities;

[Table("Doctor")]
public class Doctor
{
    [Key]
    public int DoctorID { get; set; }
    
    [MaxLength(50)]
    public string FirstName { get; set; }
    
    [MaxLength(100)]
    public string LastName { get; set; }
    
    [MaxLength(100)]
    public string Specialization { get; set; }
    
    [MaxLength(9)]
    public string Phone { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = null!;
}