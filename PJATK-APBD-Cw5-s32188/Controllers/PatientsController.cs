using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw5_s32188.DTOs;
using PJATK_APBD_Cw5_s32188.Exceptions;
using PJATK_APBD_Cw5_s32188.Services;

namespace PJATK_APBD_Cw5_s32188.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController(IPatientService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string search = null)
    {
        return Ok(await service.GetAllAsync(search));
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> AssignBed([FromRoute] string pesel, [FromBody] BedAssignmentRequestDTO request)
    {
        if (request.To.HasValue && request.From >= request.To.Value)
        {
            return BadRequest("From date needs to be greater than To");
        }

        try
        {
            await service.AssignBedAsync(pesel, request);
        
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}