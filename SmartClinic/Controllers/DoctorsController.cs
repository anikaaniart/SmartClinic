using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SmartClinic.BLL.DTOs;
using SmartClinic.BLL.Services;

namespace SmartClinic.Controllers;

[ApiController]
[Route("api/doctors")]
public class DoctorsController(IDoctorService doctors) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<DoctorResponseDto>>> GetAll() => Ok(await doctors.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DoctorResponseDto>> GetById(int id)
    {
        try
        {
            return Ok(await doctors.GetAsync(id));
        }
        catch (KeyNotFoundException error)
        {
            return NotFound(new { message = error.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DoctorResponseDto>> Create(DoctorCreateDto dto)
    {
        try
        {
            var doctor = await doctors.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = doctor.Id },
                doctor);
        }
        catch (InvalidOperationException error)
        {
            return Conflict(new { message = error.Message });
        }
        catch (KeyNotFoundException error)
        {
            return NotFound(new { message = error.Message });
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DoctorResponseDto>> Update(
    int id,
    DoctorUpdateDto dto)
    {
        try
        {
            var result = await doctors.UpdateAsync(id, dto);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await doctors.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}