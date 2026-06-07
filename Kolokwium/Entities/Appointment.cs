using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolokwium.Entities;

[Table("Appointment")]
public class Appointment
{
    [Key]
    public int AppointmentId { get; set; }
    
    [ForeignKey(nameof(Patient))]
    public int PatientId { get; set; }
    
    [ForeignKey(nameof(Doctor))]
    public int DoctorId { get; set; }
    
    [Column(TypeName = "date")]
    public DateTime AppointmentDate { get; set; }
    
    [MaxLength(50)]
    public string Status { get; set; }
    
    public Patient Patient { get; set; }
    public Doctor Doctor { get; set; }
    
    public ICollection<AppointmentService> AppointmentServices { get; set; } = null!;
    
}