using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TcgStore.Api.Entities
{
    public class CardCatalog
    {
        [Key]
        public int CardId { get; set; }

        public int SetId { get; set; }

        [Required]
        [MaxLength(20)]
        public string CollectorNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Rarity { get; set; } = string.Empty;

        // Aquí guardaremos el JSON con datos de Digimon, Magic, etc.
        public string Metadata { get; set; } = string.Empty;

        // Relaciones (Navegación)
        public CardSet? Set { get; set; }
        [JsonIgnore] 
        public ICollection<Inventory>? Inventories { get; set; }

        public string? ImageUrl { get; set; }
    }
}