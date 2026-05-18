using CreatorService.Business.Interfaces;
using CreatorService.Business.Models;
using Microsoft.AspNetCore.Mvc;

namespace CreatorService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CreatorController(ICreatorService creatorService) : ControllerBase
{
    private readonly ICreatorService _creatorService = creatorService;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _creatorService.GetCreatorsAsync();

        return result.Success
            ? Ok(result)
            : StatusCode(500, result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id)
    {
        var result = await _creatorService.GetCreatorAsync(id);

        return result.Success
            ? Ok(result)
            : NotFound(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCreatorRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _creatorService.CreateCreatorAsync(request);

        return result.Success
            ? Ok(result)
            : BadRequest(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, UpdateCreatorRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _creatorService.UpdateCreatorAsync(id, request);

        return result.Success
            ? Ok(result)
            : NotFound(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var result = await _creatorService.DeleteCreatorAsync(id);

        return result.Success
            ? Ok(result)
            : NotFound(result);
    }
}