using System;

namespace SICER.EXT.TOSCR.Libreria.SAP.DIAPI
{
    public class DIAPIConnection : IDisposable
    {
        public SAPbobsCOM.Company oCompany;
        private int errorCode, iResult;
        private string errorMessage;

        public DIAPIConnection(string CompanyDB, string UserB1, string PassB1, string UserDB, string PassDB, int DBType,
                               string Server, string LicenseServer)
        {
            oCompany = new SAPbobsCOM.Company
            {
                DbServerType = (SAPbobsCOM.BoDataServerTypes)DBType,
                Server = Server,
                LicenseServer = LicenseServer,
                language = SAPbobsCOM.BoSuppLangs.ln_Spanish_La,
                UseTrusted = false,
                DbUserName = UserDB,
                DbPassword = PassDB,
                CompanyDB = CompanyDB,
                UserName = UserB1,
                Password = PassB1,
            };

            iResult = oCompany.Connect();

            if (iResult != 0)
            {
                oCompany.GetLastError(out errorCode, out errorMessage);
                throw new System.Exception($"Fail to get DI API connection: [{errorCode}] {errorMessage}");
            }
        }

        public void Dispose()
        {
            if (oCompany != null && oCompany.Connected)
            {
                oCompany.Disconnect();
                ReleaseComObject(oCompany);
                oCompany = null;
            }
        }

        public void ReleaseComObject(object objeto)
        {
            try
            {
                if (objeto != null)
                {
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(objeto);
                    objeto = null;
                }
                GC.Collect();
            }
            catch (System.Exception)
            {
                // Do nothing
            }
        }
    }
}
