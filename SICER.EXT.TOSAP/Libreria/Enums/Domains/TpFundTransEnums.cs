namespace SICER.EXT.TOSAP.Libreria.Enums.Domains
{
    public enum TpFundTransTypeEnum
    {
        Abono = 1,
        //Abono_automatico = 2,
        Cargo = 3,
        //Cargo_por_devolución = 4
    }
    public enum TpFundTransSubTypeEnum
    {
        /// <summary>
        /// TransTypeEnum: Abono, Cargo
        /// </summary>
        Ninguno = 0,
        /// <summary>
        /// TransTypeEnum: Abono
        /// </summary>
        Apertura = 1,
        /// <summary>
        /// TransTypeEnum: Abono, Cargo
        /// </summary>
        Transferencia_de_fondo = 2,
        /// <summary>
        /// TransTypeEnum: Abono, Cargo
        /// </summary>
        Transferencia_entre_fondos = 3,
        /// <summary>
        /// TransTypeEnum: Cargo
        /// </summary>
        Devolución = 4,
        /// <summary>
        /// TransTypeEnum: Cargo
        /// </summary>
        Compensación = 5,
        /// <summary>
        /// TransTypeEnum: Cargo
        /// </summary>
        Gastos_de_clientes = 6,
        /// <summary>
        /// TransTypeEnum: Cargo
        /// </summary>
        Clausura = 7
    }

    public enum TpFundTransPaymentMethodEnum
    {
        Ninguno = 0,
        Transferencia = 1,
        Efectivo = 2,
        //Cheque = 3
    }

    public enum TpFundTransIntegrationTypeEnum
    {
        Pago_efectuado = 1,
        Pago_recibido = 2,
        Factura_de_proveedor = 3,
        Nota_de_crédito_de_clientes = 4,
        Registro_en_el_diario = 5,
        Reconciliación_interna = 6,
    }
}
