using GS.Domain.Domain;
using GS.Domain.Interfaces.Repositories;
using GS.Domain.Interfaces.Services;

namespace GS.Service.Service
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _gameRepository;

        public GameService(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }

        public void Add(Game game)
        {
            if (game.Name.Length < 3)
            {
                throw new Exception("O jogo tem que ter no mínimo 3 caracteres");
            }

            _gameRepository.Add(game);
        }

        public void Delete(Guid id)
        {
            _gameRepository.Delete(id);
        }

        public IEnumerable<Game> GetAll()
        {
            var games = _gameRepository.GetAll();
            return games;
        }

        public Game? GetById(Guid id)
        {
            return _gameRepository.GetById(id);
        }

        public void Update(Guid id, Game game)
        {
            _gameRepository.Update(id, game);
        }
    }
}
