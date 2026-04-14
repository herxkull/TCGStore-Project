using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace TcgStore.Api.Entities
{
    public class Inventory
    {
        [Key]
        public int InventoryId { get; set; }

        public int CardId { get; set; }

        [Required]
        [MaxLength(10)]
        public string Condition { get; set; } = "NM"; // NM, LP, MP, etc.

        [MaxLength(50)]
        public string Language { get; set; } = "English";

        public bool IsFoil { get; set; } = false;

        [Precision(18, 2)] 
        public decimal CurrentPrice { get; set; }

        public int StockQuantity { get; set; } = 0;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Relaciones
        public CardCatalog? Card { get; set; }
    }
}