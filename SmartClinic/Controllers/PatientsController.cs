using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.BLL.DTOs;
using SmartClinic.BLL.Services;

namespace SmartClinic.Controllers;

[ApiController]
[Route("api/patients")]
[Authorize(Roles = "Patient")]
public class PatientsController(IPatientService patients) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<PatientProfileDto>> GetMyProfile()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(claim, out var userId))
            return Unauthorized();

        try
        {
            return Ok(await patients.GetMyProfileAsync(userId));
        }
        catch (KeyNotFoundException error)
        {
            return NotFound(new { message = error.Message });
        }
    }

    [HttpPut("me")]
    public async Task<ActionResult<PatientProfileDto>> UpdateMyProfile(
    UpdatePatientProfileDto dto)
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(claim, out var userId))
            return Unauthorized();

        try
        {
            return Ok(await patients.UpdateMyProfileAsync(userId, dto));
        }
        catch (KeyNotFoundException error)
        {
            return NotFound(new { message = error.Message });
        }
    }
}