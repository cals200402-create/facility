using System.ComponentModel.DataAnnotations;

namespace Gestoria.Model
{
    public class FactDetalleGrl
    {
        [Required(ErrorMessage = "Agregue un comprobante")]
        [Display(Name = "Número de factura")]
        //[MaxLength(100, ErrorMessage = " ")]
        public Int64 IdFactDetalle { get; set; }

        [Range(1, Double.MaxValue, ErrorMessage = "Seleccione un inmueble")]
        [Required(ErrorMessage = "Agregue la sucursal")]
        [Display(Name = "Sucursal")]
        public Int64 IdInmueble { get; set; }

        [MaxLength(250)]
        [Required(ErrorMessage = "Agregue un concepto")]
        [MinLength(1, ErrorMessage = "Agregue un concepto")]
        public string Concepto { get; set; }//250    

        //[RegularExpression(@"^(F|R)[0-9]+-[0-9]{4}$", ErrorMessage = "Agregue número de factura valido")]
        [Display(Name = "Núm. Factura")]//Factura/Número de comprobante
        [MaxLength(50)]//250
        [Required(ErrorMessage = "Agregue número de factura")]
        //[Remote(action: "ValidaNoFacturaComprobante", controller: "Honorarios", AdditionalFields = nameof(IdInmueble) + "," + nameof(Periodo) + "," + nameof(editando))]
        public string NoFacturaComprobante { get; set; }

        [RegularExpression(@"^\d+.\d{2}$", ErrorMessage = "Agrega Importe")]
        [DataType(DataType.Currency), DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
        [Display(Name = "Subtotal")]
        [Range(0, Double.MaxValue, ErrorMessage = "Valor fuera de rango")]
        [Required(ErrorMessage = "Agregue subtotal")]
        public double ImporteDylsa { get; set; }

        [DataType(DataType.Currency), DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
        [Display(Name = "IVA")]
        [Range(0, Double.MaxValue, ErrorMessage = "Valor fuera de rango")]
        [Required(ErrorMessage = "Agregue iva")]
        public double IVAImporteDylsa { get; set; }

        [DataType(DataType.Currency), DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
        [Display(Name = "Subtotal")]
        [Range(0, Double.MaxValue, ErrorMessage = "Valor fuera de rango")]
        [Required(ErrorMessage = "Agregue subtotal")]
        public double ImporteGentera { get; set; }

        [DataType(DataType.Currency), DisplayFormat(DataFormatString = "{0:C2}", ApplyFormatInEditMode = false)]
        [Display(Name = "IVA")]
        [Range(0, Double.MaxValue, ErrorMessage = "Valor fuera de rango")]
        [Required(ErrorMessage = "Agregue iva")]
        public double IVAImporteGentera { get; set; }

        [MaxLength(15)]
        public string ReembolsoDylsa { get; set; }

        [MaxLength(15)]
        public string ReembolsoGentera { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime Fecha { get; set; }

        [Range(2000, 2100, ErrorMessage = "Valor fuera de rango")]
        public int Periodo { get; set; }

        public int PagadaDylsa { get; set; }

        public int PagadaGentera { get; set; }

        public int Status { get; set; }

        [Display(Name = "Motivo de cancelacion")]
        [Required(ErrorMessage = "Agregue motivo de cancelacion")]
        [MaxLength(2000)]
        public string MotivoCancelacion { get; set; }

        [MaxLength(250)]
        [Display(Name = "Adic. al cpto.")]
        public string AdicionalDylsa { get; set; }

        [MaxLength(250)]
        [Display(Name = "Adicional al concepto")]
        public string AdicionalGentera { get; set; }

        [MaxLength(50)]
        [RegularExpression(@"^([A-Z]|[A-Z]-)[0-9]+-[0-9]{4}$", ErrorMessage = "Agregue un campo valido")]
        [Display(Name = "Carta factura")]
        [Required(ErrorMessage = "Agregue un campo")]
        public string ClasificacionDylsa { get; set; }

        [MaxLength(50)]
        [RegularExpression(@"^([A-Z]|[A-Z]-)[0-9]+-[0-9]{4}$", ErrorMessage = "Agregue un campo valido")]
        [Display(Name = "Carta factura")]
        [Required(ErrorMessage = "Agregue un campo")]
        public string ClasificacionGentera { get; set; }

        public int IdCartera { get; set; }

        [Display(Name = "Observación")]
        [Required(ErrorMessage = "Agregue observación")]
        public string Observaciones { get; set; }

        //Auxiliares
        [Display(Name = "Concepto")]
        public string Tramite { get; set; }

        [Display(Name = "Inmueble/Surcursal.")]
        public string NombreInmueble { get; set; }

        public int editando { get; set; }

        //public string CentroCostoGentera { get; set; }

        //public string Inmueble { get; set; }

        //public string estado { get; set; }


    }
}
