namespace AquaLifeBack.Models
{
    public class ProductoInsumo
    {
        public int Id { get; set; }

        public int ProductoId { get; set; }

        public Producto Producto { get; set; }

        public int InsumoId { get; set; }

        public Insumo Insumo { get; set; }

        public int Cantidad { get; set; }
    }

}
