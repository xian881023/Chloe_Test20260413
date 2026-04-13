using Chloe_Test20260413.Repositories;
using Chloe_Test20260413.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class MyofficeacpdController : ControllerBase
{
    private readonly AcpdRepository _repo;
    public MyofficeacpdController(AcpdRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _repo.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var item = await _repo.GetByIdAsync(id);
        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Acpd dto)
    {
        if (dto == null) return BadRequest();
        var id = await _repo.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = id }, dto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(string id, [FromBody] Acpd dto)
    {
        var success = await _repo.UpdateAsync(id, dto);
        if (!success) return NotFound();
        return Ok(); 
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var success = await _repo.DeleteAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }
}
