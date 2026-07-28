using GS.Domain.Domain;

namespace GS.Domain.Interfaces.Repositories
{
    public interface IGameRepository
    {
        void Add(Game game);
        IEnumerable<Game> GetAll();
        Game? GetById(Guid id);
        void Update(Guid id, Game game);
        void Delete(Guid id);
    }
}
