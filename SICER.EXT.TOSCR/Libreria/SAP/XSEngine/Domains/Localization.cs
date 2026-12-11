namespace SICER.EXT.TOSCR.Libreria.SAP.XSEngine.Domains
{
    public class LocalizationConfig
    {
        public string message { get; set; }
        public int status { get; set; }
        public bool success { get; set; }
        public LocalizationConfigResult.Datum[] data { get; set; }
        public int size { get; set; }
    }

    namespace LocalizationConfigResult
    {
        public class Datum
        {
            //public string Code { get; set; }
            //public string Name { get; set; }
            //public int DocEntry { get; set; }
            //public string Canceled { get; set; }
            //public string Object { get; set; }
            //public object LogInst { get; set; }
            //public int UserSign { get; set; }
            //public string Transfered { get; set; }
            //public DateTime CreateDate { get; set; }
            //public int CreateTime { get; set; }
            //public DateTime UpdateDate { get; set; }
            //public int UpdateTime { get; set; }
            //public string DataSource { get; set; }
            public string U_MSSL_BAR { get; set; }
            public string U_MSSL_BPH { get; set; }
            public string U_MSSL_BVI { get; set; }
            public string U_MSSL_BBC { get; set; }
            public string U_MSSL_BEP { get; set; }
            public string U_MSSL_VMD { get; set; }
            public string U_MSSL_ADV { get; set; }
            public string U_MSSL_ADC { get; set; }
            public string U_MSSL_MPC { get; set; }
            public string U_MSSL_EXP { get; set; }
            public string U_MSSL_DCE { get; set; }
            public string U_MSSL_DVE { get; set; }
            public object U_MSSL_CPC { get; set; }
            public object U_MSSL_CPV { get; set; }
            public object U_MSSL_BRA { get; set; }
            public object U_MSSL_PRA { get; set; }
            public object U_MSSL_DRC { get; set; }
            public object U_MSSL_DRV { get; set; }
            public object U_MSSL_GBA { get; set; }
            public object U_MSSL_IBA { get; set; }
            public string U_MSSL_CRV { get; set; }
            public string U_MSSL_GAP { get; set; }
            public string U_MSSL_ARF { get; set; }
            public object U_MSSL_GRF { get; set; }
            public object U_MSSL_IRF { get; set; }
            public string U_MSSL_DEV { get; set; }
            public string U_MSSL_AII { get; set; }
            public string U_MSSL_ARE { get; set; }
            public string U_MSSL_AGX { get; set; }
            public object U_MSSL_RDA { get; set; }
            public string U_MSSL_RCD { get; set; }
            public string U_MSSL_RCR { get; set; }
            public string U_MSSL_PRT { get; set; }
        }
    }

}
