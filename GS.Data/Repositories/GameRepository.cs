using GS.Domain.Domain;
using GS.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GS.Data.Repository
{
    public class GameRepository : IGameRepository
    {
        private readonly MainContext _db;

        public GameRepository(MainContext db)
        {
            _db = db;
        }

        public void Add(Game game)
        {
            _db.Game.Add(game);
            _db.SaveChanges();
        }

        public void Delete(Guid id)
        {
            Game game = GetById(id);

            if (game != null)
            {
                _db.Game.Remove(game);
                _db.SaveChanges();
            }
        }

        public Game? GetById(Guid id)
        {
            return _db.Game.AsNoTracking().FirstOrDefault(x => x.Id == id);
        }

        public IEnumerable<Game> GetAll()
        {
            return _db.Game;
        }

        public void Update(Guid id, Game gameDTO)
        {
            Game? game = GetById(id);

            if (game != null)
            {
                _db.Game.Update(gameDTO);
                _db.SaveChanges();
            }
        }
    }
}