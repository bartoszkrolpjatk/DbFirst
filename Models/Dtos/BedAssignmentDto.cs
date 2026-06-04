namespace DatabaseFirst.Models.Dtos;

public class BedAssignmentDto
{
    public int Id { get; set; }

    public DateTime From { get; set; }

    public DateTime? To { get; set; }

    public virtual BedDto Bed { get; set; } = null!;
}