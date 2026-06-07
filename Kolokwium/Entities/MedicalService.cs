using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Kolokwium.Entities;

[Table("Medical_Service")]
public class MedicalService
{
    [Key]
    public int ServiceId { get; set; }
    
    [MaxLength(50)]
    public string Name { get; set; }
    
    [MaxLength(100)]
    public string Description { get; set; }
    
    [Precision(10, 2)]
    public decimal Price { get; set; }
    
    public int DurationMinutes { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = null!;
}