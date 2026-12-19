using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartClinic.BLL.DTOs;
using SmartClinic.BLL.Services;

namespace SmartClinic.Controllers;

[ApiController]
[Route("api/medical-records")]
public class MedicalRecordsController(
    IMedicalRecordService records) : ControllerBase
{
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    [Authorize(Roles = "Doctor")]
    public async Task<ActionResult<MedicalRecordResponseDto>> Create(
        MedicalRecordCreateDto dto)
    {
        try
        {
            var result = await records.CreateAsync(CurrentUserId, dto);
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
    public async Task<ActionResult<List<MedicalRecordResponseDto>>> GetMy()
    {
        try
        {
            return Ok(await records.GetForPatientAsync(CurrentUserId));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("doctor")]
    [Authorize(Roles = "Doctor")]
    public async Task<ActionResult<List<MedicalRecordResponseDto>>> GetForDoctor()
    {
        return Ok(await records.GetForDoctorAsync(CurrentUserId));
    }
}