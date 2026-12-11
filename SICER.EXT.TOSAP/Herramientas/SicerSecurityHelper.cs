using SICER.EXT.TOSAP.Libreria.Domains;

namespace SICER.EXT.TOSAP.Herramientas
{
    public class SicerSecurityHelper
    {
        public static string GenerateKeyCredentials(Company company)
        {
            return SICER.EXT.TOSAP.Herramientas.SecurityHelper.ComputeSha256Hash(string.Concat(company.CompanyName, company.CompanyCod, company.Id, "SICER.PWA", "2020/02/26 15:19"));
        }
    }
}
