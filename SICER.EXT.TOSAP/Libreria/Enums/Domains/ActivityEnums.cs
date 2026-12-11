namespace SICER.EXT.TOSAP.Libreria.Enums.Domains
{
    public enum ActivityTypeEnum
    {
        Ninguno = 0,
        Advertencia = 1,
        Error = 2,
        Éxito = 3,
    }

    public enum ActivityObjectTypeEnum
    {
        General = 0,
        Transacción_de_fondo = 1,
        Transacción_de_fondo_de_tercero = 2,
        Informe_de_gastos = 3,
        Gasto = 4,
        Socio_de_negocio = 5,
        Solicitud_de_fondo = 6,
        Política = 7,
        Numeral_de_serie = 8,
        Otro = 9,
        Fondo_de_cliente = 10,
        Transferencia_de_fondos = 11
    }
}
