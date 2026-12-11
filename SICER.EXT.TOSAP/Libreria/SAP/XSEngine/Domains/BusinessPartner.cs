using System.Collections.Generic;

namespace SICER.EXT.TOSAP.Libreria.SAP.XSEngine.Domains
{
    public class GetSAPBPartnerResult
    {
        public string message { get; set; }
        public int status { get; set; }
        public bool success { get; set; }
        public List<GetSAPBPartnerResultDet.Datum> data { get; set; }
        public int size { get; set; }
    }

    namespace GetSAPBPartnerResultDet
    {
        public class Datum
        {
            public string CardCode { get; set; }
            public string CardName { get; set; }
            public string CardType { get; set; }
            public string LicTradNum { get; set; }
            public int EstadoContribuyente { get; set; }
            public int CondicionContribuyente { get; set; }
            public int CondicionDomiciliaria { get; set; }
            public string PoliticaFacturacion { get; set; }
            public string MonedaPoliticaCobro { get; set; }
        }
    }


    public class GetSAPBPartnerInfoResult
    {
        public string message { get; set; }
        public int status { get; set; }
        public bool success { get; set; }
        public GetSAPBPartnerInfoResultDet.Datum[] data { get; set; }
        public int size { get; set; }
    }

    namespace GetSAPBPartnerInfoResultDet
    {
        public class Datum
        {
            public string CardCode { get; set; }
            public string CardName { get; set; }
            public string CardType { get; set; }
            public string LicTradNum { get; set; }
            public string Address { get; set; }
            public string EstadoContribuyente { get; set; }
            public string CondicionContribuyente { get; set; }
            public string CondicionDomiciliaria { get; set; }
            public string AgenteRetencion { get; set; }
            public string AgentePercepcion { get; set; }
            public string BuenContribuyente { get; set; }
            public string PoliticaFacturacion { get; set; }
            public string MonedaPoliticaCobro { get; set; }
            public int Index { get; set; }
        }
    }

    public class GetSAPBPPaymentMethodsInfoResult
    {
        public string message { get; set; }
        public int status { get; set; }
        public bool success { get; set; }
        public GetSAPBPPaymentMethodsInfoResultDet.Datum[] data { get; set; }
        public int size { get; set; }
    }

    namespace GetSAPBPPaymentMethodsInfoResultDet
    {
        public class Datum
        {
            public string PayMethCod { get; set; }
            public string Descript { get; set; }
        }
    }
}
