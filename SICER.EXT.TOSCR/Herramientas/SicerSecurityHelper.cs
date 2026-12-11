using SICER.EXT.TOSCR.Libreria.Domains;

namespace SICER.EXT.TOSCR.Herramientas
{
    public class SicerSecurityHelper
    {
        public static string GenerateKeyCredentials(Company company)
        {
            return SecurityHelper.ComputeSha256Hash(string.Concat(company.CompanyName, company.CompanyCod, company.Id, "SICER.PWA", "2020/02/26 15:19"));
        }
    }
}
