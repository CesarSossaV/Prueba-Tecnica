using System;

namespace Prueba.Domain.Messages
{
    public class StockChangedMessage
    {
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public int StockAnterior { get; set; }
        public int StockNuevo { get; set; }
        public string TipoOperacion { get; set; } = string.Empty; // "CREATE", "UPDATE", "DELETE"
        public DateTime FechaHora { get; set; }
        public string Usuario { get; set; } = "Sistema";

        public override string ToString()
        {
            return $"[{FechaHora:yyyy-MM-dd HH:mm:ss}] {TipoOperacion} - {NombreProducto} (ID: {ProductoId}) | Stock: {StockAnterior} → {StockNuevo}";
        }
    }
}