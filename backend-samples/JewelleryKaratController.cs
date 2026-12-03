using CarRent.Api.Repositories.Jewellery;
using Microsoft.AspNetCore.Mvc;

namespace CarRent.Api.Controllers.Jewellery;

[ApiController]
[Route("api/v1/jewellery/karats")]
public class JewelleryKaratController : ControllerBase
{
    private readonly IJewelleryKaratRepository _repository;

    public JewelleryKaratController(
        IJewelleryKaratRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items =
            await _repository.GetAllAsync();

        return Ok(new
        {
            success = true,
            total = items.Count,
            items
        });
    }

    [HttpGet("{karatId}")]
    public async Task<IActionResult> GetById(
        decimal karatId)
    {
        var item =
            await _repository.GetByIdAsync(karatId);

        if (item == null)
        {
            return NotFound(new
            {
                success = false,
                message = "Karat not found."
            });
        }

        return Ok(new
        {
            success = true,
            item
        });
    }
}