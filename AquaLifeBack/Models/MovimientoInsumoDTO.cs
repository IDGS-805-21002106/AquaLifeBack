namespace AquaLifeBack.Models
{
    public class MovimientoInsumoDTO
    {
        public int InsumoId { get; set; }
        public DateTime Fecha { get; set; }
        public string Tipo { get; set; }
        public int Cantidad { get; set; }
        public decimal? CostoUnitario { get; set; }
    }
}
