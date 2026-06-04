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
}