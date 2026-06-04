namespace DatabaseFirst.Models.Dtos;

public class PatientDto
{
    public string Pesel { get; set; } = null!;
    
    public string FirstName { get; set; } = null!;
    
    public string LastName { get; set; } = null!;
    
    public int Age { get; set; }
    
    public bool Sex { get; set; }
    
    public ICollection<AdmissionDto> Admissions { get; set; } = [];

    public ICollection<BedAssignmentDto> BedAssignments { get; set; } = [];
}