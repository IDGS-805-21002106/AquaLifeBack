namespace AquaLifeBack.Models
{
    public class DetalleCompra
    {
        public int Id { get; set; }

        public int CompraId { get; set; }

        public Compra Compra { get; set; }

        public int InsumoId { get; set; }

        public Insumo Insumo { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }
    }

}
