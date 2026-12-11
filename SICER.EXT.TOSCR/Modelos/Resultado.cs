using System;

namespace SICER.EXT.TOSCR.Modelo
{
    public class Resultado
    {
        public int DocEntry { get; set; }
        public string CodigoCliente { get; set; }
        public string NombreCliente { get; set; }
        public string Moneda { get; set; }
        public decimal TipoCambio { get; set; }
        public string Encargo { get; set; }
        public string Abogado { get; set; }
        public string CardNameAbogado { get; set; }
        public string E_Mail { get; set; }

        public decimal Total { get; set; }
        public string Banco { get; set; }

        public DateTime Fecha_Operacion { get; set; }
        public string Glosa_Operacion { get; set; }
        public string planilla_ingreso { get; set; }
        public string planilla_fecha { get; set; }

        public string TransferReference { get; set; }

        public string TransferAccount { get; set; }

        public string Codigoencargo { get; set; }

        public string ControlAccount { get; set; }

        public string Alias { get; set; }

        public Decimal DocRate { get; set; }

        public decimal MontoPagado { get; set; }
        public decimal MontoPagadoFC { get; set; }

        //TransferReference


    }
}
