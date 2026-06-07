using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.InteropServices.JavaScript;
using Microsoft.EntityFrameworkCore;

namespace Kolokwium.Entities;

[PrimaryKey(nameof(AppointmentId), nameof(ServiceId))]
[Table("Appointments")]
public class AppointmentService
{
    public int AppointmentId { get; set; }
    public int ServiceId { get; set; }
    
    public int Quantity { get; set; }
    
    [Column(TypeName = "date")]
    public DateTime PerformedAt { get; set; } 
    
    public Appointment Appointment { get; set; }
    public MedicalService Service { get; set; }
}