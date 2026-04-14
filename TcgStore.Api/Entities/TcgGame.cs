using System.ComponentModel.DataAnnotations;

namespace TcgStore.Api.Entities
{
    public class TcgGame
    {
        [Key]
        public int GameId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // Relación: Un juego tiene muchas expansiones (Sets)
        public ICollection<CardSet> Sets { get; set; }
    }
}