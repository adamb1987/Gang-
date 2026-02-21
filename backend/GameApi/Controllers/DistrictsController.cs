using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Game.Infrastructure.Repositories;

namespace GameApi.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DistrictsController : ControllerBase
{
    private readonly IDistrictRepository _districts;

    public DistrictsController(IDistrictRepository districts)
    {
        _districts = districts;
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var d = await _districts.ListAllAsync();
        return Ok(d);
    }
}
