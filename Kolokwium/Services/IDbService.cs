using Kolokwium.DTO;

namespace Kolokwium.Services;

public interface IDbService
{
    public Task<ICollection<GetPatientsDto>> GetPatients(string? lastName);
}