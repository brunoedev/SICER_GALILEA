namespace SICER.EXT.TONOTICE.Libreria.Enums.Domains
{
    public enum FundStatusEnum
    {
        //Abierto = 1, // Ahora es "Creado"
        Creado = 1,
        Aperturado = 2,
        Cancelado = 3,
        Clausurado = 4,
        //Cerrado = 5 // Ahora es "Bloqueado"
        Bloqueado = 5
    }

    public enum FundTypeEnum
    {
        Caja_chica = 1,
        Entrega_a_rendir = 2,
        Vale_provisional = 3
    }
}
