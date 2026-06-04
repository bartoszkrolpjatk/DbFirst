namespace DatabaseFirst.Models.Dtos;

public class RoomDto
{
    public string Id { get; set; } = null!;

    public bool HasTv { get; set; }

    public virtual WardDto Ward { get; set; } = null!;
}