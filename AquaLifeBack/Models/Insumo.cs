namespace AquaLifeBack.Models
{
    public class Insumo
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string UnidadMedida { get; set; }

        public int CantidadDisponible { get; set; }

        public List<MovimientoInsumo>? Movimientos { get; set; }

        public List<ProductoInsumo>? ProductoInsumos { get; set; }
    }

}
