import { useEffect, useState } from 'react';

function App() {
  const [inventory, setInventory] = useState([]);
  const [searchTerm, setSearchTerm] = useState("");
  const [showForm, setShowForm] = useState(false);
  const [formData, setFormData] = useState({
    cardId: "", condition: "NM", language: "English", isFoil: false, currentPrice: "", stockQuantity: 1
  });

  const fetchInventory = () => {
    fetch('http://localhost:5076/api/inventory')
      .then(response => response.json())
      .then(data => setInventory(data))
      .catch(error => console.error("Error cargando el inventario:", error));
  };

  useEffect(() => {
    fetchInventory();
  }, []);

  const handleSubmit = (e) => {
    e.preventDefault();
    fetch('http://localhost:5076/api/inventory', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        cardId: parseInt(formData.cardId),
        condition: formData.condition,
        language: formData.language,
        isFoil: formData.isFoil,
        currentPrice: parseFloat(formData.currentPrice),
        stockQuantity: parseInt(formData.stockQuantity)
      })
    }).then(response => {
      if (response.ok) {
        fetchInventory();
        setShowForm(false);
        setFormData({ cardId: "", condition: "NM", language: "English", isFoil: false, currentPrice: "", stockQuantity: 1 });
      }
    });
  };

  // 1. NUEVA FUNCIÓN: Borrar carta (DELETE)
  const handleDelete = (id) => {
    // Pedimos confirmación para no borrar por accidente
    if (window.confirm("¿Seguro que quieres eliminar esta carta del inventario?")) {
      fetch(`http://localhost:5076/api/inventory/${id}`, {
        method: 'DELETE'
      }).then(() => fetchInventory()); // Recargamos la lista al terminar
    }
  };

  // 2. NUEVA FUNCIÓN: Actualizar precio (PUT)
  const handleUpdatePrice = (item) => {
    // Usamos un prompt nativo del navegador para pedir el nuevo precio rápido
    const newPrice = window.prompt(`Ingresa el nuevo precio para ${item.card?.name}:`, item.currentPrice);
    
    if (newPrice !== null && newPrice !== "") {
      fetch(`http://localhost:5076/api/inventory/${item.inventoryId}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          inventoryId: item.inventoryId,
          cardId: item.cardId,
          condition: item.condition,
          language: item.language,
          isFoil: item.isFoil,
          currentPrice: parseFloat(newPrice),
          stockQuantity: item.stockQuantity
        })
      }).then(() => fetchInventory()); // Recargamos la lista con el nuevo precio
    }
  };

  const filteredInventory = inventory.filter(item => {
    if (!item.card || !item.card.name) return false;
    return item.card.name.toLowerCase().includes(searchTerm.toLowerCase());
  });

  return (
    <div className="min-h-screen bg-gray-900 p-8 text-white font-sans">
      <div className="max-w-6xl mx-auto">
        
        <div className="flex flex-col md:flex-row justify-between items-center mb-10 gap-4">
          <h1 className="text-4xl md:text-5xl font-extrabold text-transparent bg-clip-text bg-gradient-to-r from-blue-400 to-emerald-400">
            Mi TCG Store
          </h1>
          <button onClick={() => setShowForm(!showForm)} className="bg-emerald-500 hover:bg-emerald-400 text-gray-900 font-bold py-3 px-6 rounded-xl shadow-lg transition-transform transform hover:scale-105">
            {showForm ? "✕ Cancelar" : "+ Ingresar Carta"}
          </button>
        </div>

        {showForm && (
          <form onSubmit={handleSubmit} className="bg-gray-800 p-6 rounded-xl border border-emerald-500 shadow-2xl mb-10 transition-all">
            <h2 className="text-2xl font-bold text-white mb-4">Ingresar Nuevo Stock</h2>
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <div>
                <label className="block text-gray-400 text-sm mb-1">ID de la Carta</label>
                <input required type="number" value={formData.cardId} onChange={e => setFormData({...formData, cardId: e.target.value})} className="w-full bg-gray-700 text-white rounded p-2 focus:ring-2 focus:ring-emerald-500 outline-none" />
              </div>
              <div>
                <label className="block text-gray-400 text-sm mb-1">Condición</label>
                <select value={formData.condition} onChange={e => setFormData({...formData, condition: e.target.value})} className="w-full bg-gray-700 text-white rounded p-2 focus:ring-2 focus:ring-emerald-500 outline-none">
                  <option value="NM">Near Mint (NM)</option>
                  <option value="LP">Lightly Played (LP)</option>
                  <option value="HP">Heavily Played (HP)</option>
                </select>
              </div>
              <div>
                <label className="block text-gray-400 text-sm mb-1">Precio ($)</label>
                <input required type="number" step="0.01" value={formData.currentPrice} onChange={e => setFormData({...formData, currentPrice: e.target.value})} className="w-full bg-gray-700 text-white rounded p-2 focus:ring-2 focus:ring-emerald-500 outline-none" />
              </div>
            </div>
            <button type="submit" className="mt-6 w-full bg-blue-600 hover:bg-blue-500 text-white font-bold py-3 rounded-lg shadow-md transition-colors">
              Guardar en Inventario
            </button>
          </form>
        )}

        <div className="mb-10">
          <input type="text" placeholder="🔍 Buscar carta por nombre..." value={searchTerm} onChange={(e) => setSearchTerm(e.target.value)} className="w-full block bg-gray-800 text-white border border-gray-600 rounded-xl p-4 focus:outline-none focus:border-blue-500 transition-all shadow-lg" />
        </div>
        
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {filteredInventory.map(item => (
          <div key={item.inventoryId} className="bg-gray-800 rounded-2xl overflow-hidden border border-gray-700 shadow-lg flex flex-col hover:border-blue-500 transition-all group">
            
            {/* Contenedor de la Imagen */}
            <div className="relative h-64 overflow-hidden bg-gray-900">
              <img 
                src={item.card?.imageUrl || "https://via.placeholder.com/400x600?text=No+Image"} 
                alt={item.card?.name}
                className="w-full h-full object-contain p-2 transition-transform duration-500 group-hover:scale-110"
              />
              <div className="absolute top-2 right-2 bg-black/60 backdrop-blur-md text-xs font-bold px-2 py-1 rounded border border-white/20">
                {item.card?.rarity}
              </div>
            </div>

            {/* Contenido de la Carta */}
            <div className="p-5 flex-1 flex flex-col">
              <h2 className="text-xl font-bold text-white mb-1">{item.card?.name}</h2>
              <p className="text-gray-400 text-xs mb-4 uppercase tracking-wider">
                {item.condition} | {item.language}
              </p>
              
              <div className="mt-auto flex justify-between items-center">
                <span className="text-2xl font-black text-emerald-400">${item.currentPrice}</span>
                <div className="text-right">
                  <p className="text-[10px] text-gray-500 uppercase font-bold">Stock</p>
                  <p className="text-sm font-bold">{item.stockQuantity} un.</p>
                </div>
              </div>

              {/* Botones de acción (ahora más compactos) */}
              <div className="flex gap-2 mt-4 pt-4 border-t border-gray-700">
                <button onClick={() => handleUpdatePrice(item)} className="flex-1 bg-gray-700 hover:bg-blue-600 p-2 rounded text-xs font-bold transition-colors">EDITAR</button>
                <button onClick={() => handleDelete(item.inventoryId)} className="bg-gray-700 hover:bg-red-600 p-2 rounded text-xs transition-colors">🗑️</button>
              </div>
            </div>
          </div>
        ))}
        </div>
        
      </div>
    </div>
  )
}

export default App;