using System.Text.Json;
using TcgStore.Api.Entities;

namespace TcgStore.Api.Data
{
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            // Si ya hay juegos registrados, significa que la base ya tiene datos. Salimos.
            if (context.TcgGames.Any()) return;

            // 1. Crear los Juegos
            var digimon = new TcgGame { Name = "Digimon TCG" };
            var pokemon = new TcgGame { Name = "Pokémon TCG" };
            var magic = new TcgGame { Name = "Magic: The Gathering" };
            var yugioh = new TcgGame { Name = "Yu-Gi-Oh!" };

            context.TcgGames.AddRange(digimon, pokemon, magic, yugioh);
            context.SaveChanges(); // Guardamos para que SQL les asigne un ID

            // 2. Crear las Expansiones (Sets)
            var bt15 = new CardSet { GameId = digimon.GameId, SetCode = "BT15", SetName = "Exceed Apocalypse", TotalCards = 130 };
            var baseSet = new CardSet { GameId = pokemon.GameId, SetCode = "BS", SetName = "Base Set", TotalCards = 102 };

            context.CardSets.AddRange(bt15, baseSet);
            context.SaveChanges();

            // 3. Crear el Catálogo de Cartas (Notarás cómo usamos el JSON para los atributos únicos)
            var wargreymon = new CardCatalog
            {
                
                SetId = bt15.SetId,       // <-- Y esto
                Name = "WarGreymon",
                Rarity = "Super Rare",
                ImageUrl = "https://images.digimoncard.io/images/cards/BT1-084.jpg"
            };

            var charizard = new CardCatalog
            {
               
                SetId = baseSet.SetId,
                Name = "Charizard",
                Rarity = "Rare",
                ImageUrl = "https://images.pokemontcg.io/base1/4_hires.png"
            };


            context.CardCatalogs.AddRange(wargreymon, charizard);
            context.SaveChanges();

            // 4. Ingresar el Inventario Físico (Lo que realmente vendes)
            var inv1 = new Inventory { CardId = wargreymon.CardId, Condition = "NM", Language = "English", CurrentPrice = 15.50m, StockQuantity = 4 };
            var inv2 = new Inventory { CardId = charizard.CardId, Condition = "LP", Language = "English", CurrentPrice = 350.00m, IsFoil = true, StockQuantity = 1 };
            // Agregamos una versión en japonés más barata del WarGreymon
            var inv3 = new Inventory { CardId = wargreymon.CardId, Condition = "NM", Language = "Japanese", CurrentPrice = 8.00m, StockQuantity = 10 };

            context.Inventories.AddRange(inv1, inv2, inv3);
            context.SaveChanges();
        }
    }
}