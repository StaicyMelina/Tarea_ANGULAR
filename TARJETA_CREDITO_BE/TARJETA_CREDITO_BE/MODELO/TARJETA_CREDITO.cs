using System.ComponentModel.DataAnnotations;

namespace TARJETA_CREDITO_BE.MODELO
{
    public class TARJETA_CREDITO
    {
        [Key]
        public int ID { get; set; }
        [Required]
        public required string TITULAR { get; set; }
        [Required]
        public required string NUMERO_TARJETA { get; set; }
        [Required]
        public required string FECHA_EXPIRACION { get; set; }
        [Required] 
        public required string CVV { get; set; }

    }
}
