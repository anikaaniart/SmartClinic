using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.BLL.DTOs;
using SmartClinic.BLL.Services;

namespace SmartClinic.Controllers;

[ApiController]
[Route("api/prescriptions")]
public class PrescriptionsController(
    IPrescriptionService prescriptions) : ControllerBase
{
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    [Authorize(Roles = "Doctor")]
    public async Task<ActionResult<PrescriptionResponseDto>> Create(
        PrescriptionCreateDto dto)
    {
        try
        {
            var result = await prescriptions.CreateAsync(CurrentUserId, dto);
            return StatusCode(StatusCodes.Status201Created, result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpGet("my")]
    [Authorize(Roles = "Patient")]
    public async Task<ActionResult<List<PrescriptionResponseDto>>> GetMy()
    {
        try
        {
            return Ok(await prescriptions.GetForPatientAsync(CurrentUserId));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("doctor")]
    [Authorize(Roles = "Doctor")]
    public async Task<ActionResult<List<PrescriptionResponseDto>>> GetForDoctor()
    {
        return Ok(await prescriptions.GetForDoctorAsync(CurrentUserId));
    }
}