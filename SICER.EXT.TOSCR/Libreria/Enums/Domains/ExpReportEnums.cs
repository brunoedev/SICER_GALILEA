namespace SICER.EXT.TOSCR.Libreria.Enums.Domains
{
    public enum ExpReportStatusEnums
    {
        Borrador = 1, // (no enviado)
        En_revisión = 2, //(informe de gastos enviado)
        Cerrado = 3, // Revisión finalizada o finalizar revisión. No se permite la edición posterior por parte del rendidor.
        Devuelto = 4, //Informe devuelto por el aprobador, lo cual permite al rendidor editar y volver a enviar.
        Cancelado = 5 //Informe cancelado (validar que se acceda a la opción antes de ser enviado necesariamente
    }

    public enum ExpReportTypeEnums
    {
        Rendición_de_fondo = 1,
        Reembolso_de_gastos = 2
    }

    public enum ExpReportIntegrationTypeEnum
    {
        Pago_efectuado = 1,
        Pago_recibido = 2,
        Factura_de_proveedor = 3,
        Nota_de_crédito_de_clientes = 4,
        Registro_en_el_diario = 5
    }

    public enum ExpReportPaymentMethodEnum
    {
        Ninguno = 0,
        Transferencia = 1,
        Efectivo = 2,
        //Cheque = 3
    }
}
