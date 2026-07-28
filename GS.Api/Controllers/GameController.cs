using GS.Domain.Domain;
using GS.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace GS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameController(IGameService _gameService) : ControllerBase
    {
        [HttpGet]
        public IActionResult GetGame()
        {
            var games = _gameService.GetAll();
            return Ok(games);
        }

        [HttpPost]
        public IActionResult AddGame(Game game)
        {
            _gameService.Add(game);
            return StatusCode(201, "Jogo criado com sucesso");
        }

        //httpput
        //httpdelete
        //httpgetbyid
    }
}
