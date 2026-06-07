namespace Kolokwium.DTO;

public class GetPatientsDto
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string Phone { get; set; }
    public List<AppointmentDto> Appointments { get; set; } = null!;
}

public class AppointmentDto
{
    public int AppointmentId { get; set; }
    public DoctorDto Doctor { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; }
    public List<AppointmentServiceDto> AppointmentServices { get; set; } = null!;
}

public class DoctorDto
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Specialization {get; set;}
    public string Phone {get; set;}
}

public class AppointmentServiceDto
{
    public int Quantity { get; set; }
    public DateTime PerformedAt { get; set; }
    public MedicalServiceDto MedicalService { get; set; }
}

public class MedicalServiceDto
{
    public int ServiceId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    
}