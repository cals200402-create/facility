using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestoria.Model
{
    public class FactPagoGrl
    {
        //[Required(ErrorMessage = "Agregue número de operación")]
        //[Display(Name = "Número de operación")]
        //[MaxLength(100, ErrorMessage = " ")]
        public Int64 IdPago { get; set; }
        public Int64 IdFactura { get; set; }
        public Int64 Id;

        [Display(Name = "Observación")]
        [Required(ErrorMessage = "Agregue observación")]
        public string Observaciones { get; set; }   //longtext

        [DataType(DataType.Currency), DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
        public double Importe { get; set; }

        [DataType(DataType.Currency), DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
        public double IVA { get; set; }

        public DateTime Fecha { get; set; }
        public int Origen { get; set; }  // '0: Dylsa; 1:Colliers',
        public int Status { get; set; }

        [Display(Name = "Motivo de cancelacion")]
        [Required(ErrorMessage = "Agregue motivo de cancelacion")]
        [MaxLength(2000)]
        public string MotivoCancelacion { get; set; }  //longtext

        public int IdCartera { get; set; }
    }
}
