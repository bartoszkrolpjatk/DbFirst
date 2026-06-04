using DatabaseFirst.Exceptions;
using DatabaseFirst.Models.Dtos;
using DatabaseFirst.Services;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseFirst.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class PatientsController(IPatientsService patientsService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> FindPatients([FromQuery] string? search)
    {
        return Ok(await patientsService.FindPatientsAsync(search));
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> GetBed([FromRoute] string pesel, [FromBody] AssignBedDto assignBedDto)
    {
        if (assignBedDto.From >= assignBedDto.To)
            return BadRequest("'To' date must be greater than 'From'");
        
        try
        {
            await patientsService.AssignBedToPatient(pesel, assignBedDto);
            return Created();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}