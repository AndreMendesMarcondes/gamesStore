using GS.Domain.Domain;

namespace GS.Domain.Interfaces.Services
{
    public interface IGameService
    {
        void Add(Game game);
        IEnumerable<Game> GetAll();
        Game? GetById(Guid id);
        void Update(Guid id, Game game);
        void Delete(Guid id);
    }
}
