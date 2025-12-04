using API.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        private readonly MenuRepository _repo;
        public MenuController(MenuRepository repo) => _repo = repo;

        [HttpGet("random")]
        public async Task<IActionResult> GetRandom([FromQuery] int count = 5)
        {
            if (count <= 0) return BadRequest("count must be > 0");
            var items = await _repo.GetRandomAsync(count);
            return Ok(items);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());
    }
}
