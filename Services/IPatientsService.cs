using DatabaseFirst.Models.Dtos;

namespace DatabaseFirst.Services;

public interface IPatientsService
{
    public Task<ICollection<PatientDto>> FindPatientsAsync(string? search);
}