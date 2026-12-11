namespace SICER.EXT.TOSCR.Services_Layer
{
    public class ConfigLogic
    {
        public LoginModelSL GetLoginSL(string company, string user, string pasword)
        {
            var model = new ConfigDataAccess().GetLoginSL(company, user, pasword);
            return model;
        }
    }
}
