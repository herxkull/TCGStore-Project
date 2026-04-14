using System.ComponentModel.DataAnnotations;

namespace TcgStore.Api.Entities
{
    public class CardSet
    {
        [Key]
        public int SetId { get; set; }

        public int GameId { get; set; }

        [Required]
        [MaxLength(20)]
        public string SetCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string SetName { get; set; } = string.Empty;

        public DateTime? ReleaseDate { get; set; }

        public int TotalCards { get; set; }

        // Relaciones (Navegación)
        public TcgGame Game { get; set; }
        public ICollection<CardCatalog> Cards { get; set; }
    }
}