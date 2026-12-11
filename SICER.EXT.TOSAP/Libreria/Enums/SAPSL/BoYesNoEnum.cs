using SICER.EXT.TOSAP.Libreria.Attributes;

namespace SICER.EXT.TOSAP.Libreria.Enums.SAP.ServiceLayer
{
    public enum BoYesNoEnum
    {
        [StringValue("tNO")]
        tNO = 0,
        [StringValue("tYES")]
        tYES = 1
    }

    // SAP B1 10

    public enum BoYesNoNoneEnum
    {
        [StringValue("boNO")]
        boNO = 0,
        [StringValue("boYES")]
        boYES = 1,
        [StringValue("boNONE")]
        boNONE = -1
    }
}
