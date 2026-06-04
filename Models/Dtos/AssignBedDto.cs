using System.ComponentModel.DataAnnotations;

namespace DatabaseFirst.Models.Dtos;

public class AssignBedDto
{
    [Required] public DateTime From { get; set; }

    public DateTime? To { get; set; }

    [Required] public string BedType { get; set; } = null!;
    
    [Required] public string Ward { get; set; } = null!;
}