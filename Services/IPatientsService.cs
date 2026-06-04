using DatabaseFirst.Models.Dtos;

namespace DatabaseFirst.Services;

public interface IPatientsService
{
    public Task<ICollection<PatientDto>> FindPatientsAsync(string? search);
    public Task AssignBedToPatient(string pesel, AssignBedDto assignBedDto);
}