using System.ComponentModel.DataAnnotations.Schema;

namespace GS.Domain.Domain
{
    public class Game
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public required string Name { get; set; }
        public decimal Price { get; set; }
        public DateTime ReleaseDate { get; private set; } = DateTime.Now.ToUniversalTime();
        public int Inventory { get; set; }
        public DateTime ReturnRentDate { get; private set; } = DateTime.Now.ToUniversalTime().AddDays(5);
    }
}
