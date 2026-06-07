using Kolokwium.Data;
using Kolokwium.DTO;
using Kolokwium.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Kolokwium.Services;

public class DbService : IDbService
{
    private readonly AppDbContext _context;

    public DbService(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<ICollection<GetPatientsDto>> GetPatients(string? lastName = null)
    {
        var query = _context.Patients
            .Include(p => p.Appointments)
            .ThenInclude(a => a.Doctor)
            .Include(p => p.Appointments)
            .ThenInclude(a => a.AppointmentServices)
            .ThenInclude(aps => aps.Service)
            .AsQueryable();
    
        if (!string.IsNullOrWhiteSpace(lastName))
            query = query.Where(p => p.LastName.Contains(lastName));

        if (query is null)
            throw new NotFoundException();
        
        return await query.Select(p => new GetPatientsDto()
        {
            FirstName = p.FirstName,
            LastName = p.LastName,
            DateOfBirth = p.DateOfBirth,
            Phone = p.Phone,
            Appointments = p.Appointments.Select(a => new AppointmentDto
            {
                AppointmentId = a.AppointmentId,
                Doctor = new DoctorDto
                {
                    FirstName = a.Doctor.FirstName,
                    LastName = a.Doctor.LastName,
                    Specialization = a.Doctor.Specialization
                },
                AppointmentDate = a.AppointmentDate,
                Status = a.Status,
                AppointmentServices = a.AppointmentServices.Select(aps => new AppointmentServiceDto()
                {
                    Quantity = aps.Quantity,
                    PerformedAt = aps.PerformedAt,
                    MedicalService = new MedicalServiceDto
                    {
                        ServiceId = aps.Service.ServiceId,
                        Name = aps.Service.Name,
                        Description = aps.Service.Description,
                        Price = aps.Service.Price,
                        DurationMinutes = aps.Service.DurationMinutes
                    }
                }).ToList()
            }).ToList()
        }).ToListAsync();
    }
}


