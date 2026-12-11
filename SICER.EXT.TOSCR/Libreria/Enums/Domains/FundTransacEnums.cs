namespace SICER.EXT.TOSCR.Libreria.Enums.Domains
{
    public enum FundTransTypeEnum
    {
        Abono = 1,
        //Abono_automatico = 2,
        Cargo = 3,
        //Cargo_por_devolución = 4
    }

    public enum FundTransSubTypeEnum
    {
        /// <summary>
        /// TransTypeEnum: Abono, Cargo
        /// </summary>
        Ninguno = 0,
        /// <summary>
        /// TransType: Abono
        /// </summary>
        Apertura = 1,
        /// <summary>
        /// TransType: Abono
        /// </summary>
        Abono_automático = 2,
        /// <summary>
        /// TransType: Cargo
        /// </summary>
        Devolución = 3,
        /// <summary>
        /// TransType: Cargo, Abono
        /// </summary>
        Rendición = 4,
        /// <summary>
        /// TransType: Cargo
        /// </summary>
        Clausura = 5,
    }

    public enum FundTransPaymentMethodEnum
    {
        Ninguno = 0,
        Transferencia = 1,
        Efectivo = 2,
        //Cheque = 3
        Deposito = 3
    }

    public enum FundTransIntegrationTypeEnum
    {
        Pago_efectuado = 1,
        Pago_recibido = 2,
        Factura_de_proveedor = 3,
        Nota_de_crédito_de_clientes = 4,
        Registro_en_el_diario = 5
    }

    public enum FundRefundStatusSAPEnum
    {
        No_Migrado = 0,
        Migrado = 1,
    }
}
