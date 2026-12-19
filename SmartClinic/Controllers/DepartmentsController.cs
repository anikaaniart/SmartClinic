using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SmartClinic.BLL.DTOs;
using SmartClinic.BLL.Services;

namespace SmartClinic.Controllers;

[ApiController]
[Route("api/departments")]
public class DepartmentsController(IDepartmentService departments)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<DepartmentResponseDto>>> GetAll() =>  Ok(await departments.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DepartmentResponseDto>> GetById(int id)
    {
        try
        {
            return Ok(await departments.GetAsync(id));
        }
        catch (KeyNotFoundException error)
        {
            return NotFound(new { message = error.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DepartmentResponseDto>> Create(
        DepartmentCreateDto dto)
    {
        try
        {
            var department = await departments.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = department.Id }, department);
        }
        catch (InvalidOperationException error)
        {
            return Conflict(new { message = error.Message });
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DepartmentResponseDto>> Update(int id, DepartmentUpdateDto dto)
    {
        try
        {
            return Ok(await departments.UpdateAsync(id, dto));
        }
        catch (KeyNotFoundException error)
        {
            return NotFound(new { message = error.Message });
        }
        catch (InvalidOperationException error)
        {
            return Conflict(new { message = error.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await departments.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException error)
        {
            return NotFound(new { message = error.Message });
        }
        catch (InvalidOperationException error)
        {
            return Conflict(new { message = error.Message });
        }
    }
}