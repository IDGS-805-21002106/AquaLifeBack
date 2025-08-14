using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AquaLifeBack.Models
{
    public class MovimientoInsumo
    {
        public int Id { get; set; }

        [Required] 
        public int InsumoId { get; set; }

        [JsonIgnore] 
        public Insumo Insumo { get; set; }

        public DateTime Fecha { get; set; }

        [Required]
        public string Tipo { get; set; }

        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }

        public decimal? CostoUnitario { get; set; }

        public decimal? Promedio { get; set; }
        public decimal? Debe { get; set; }
        public decimal? Haber { get; set; }
        public decimal? Saldo { get; set; }
    }

}
