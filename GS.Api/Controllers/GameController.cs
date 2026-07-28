using Microsoft.AspNetCore.Mvc;

namespace GS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetGame()
        {
            return Ok("Game");
        }
    }
}
