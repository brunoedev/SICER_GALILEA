namespace SICER.EXT.TOSCR.Libreria.Enums.Domains
{
    public enum ExpenseStatusEnum
    {
        No_informado = 1,
        En_informe = 2,
        En_revision = 3,
        Aprobado = 4,
        Rechazado = 5,
        Cancelado = 6
    }

    public enum ExpenseDocSubTypeEnum
    {
        Registro_de_compras = 1,
        Gasto_directo = 2,
        Reembolso_a_cliente = 3
    }

    public enum ExpenseDocSubTypeEnum2
    {
        RC = 1,
        GD = 2,
        RB = 3
    }

    //public enum ExpenseIntegStatusEnum
    //{
    //    Pendiente = 0,
    //    Sincronizado = 1,
    //}

    public enum ExpenseIntegrationTypeEnum
    {
        Pago_efectuado = 1,
        Pago_recibido = 2,
        Factura_de_proveedor = 3,
        Nota_de_crédito_de_clientes = 4,
        Registro_en_el_diario = 5
    }
}
