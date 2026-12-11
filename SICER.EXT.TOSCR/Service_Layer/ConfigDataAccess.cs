namespace SICER.EXT.TOSCR.Services_Layer
{
    public class ConfigDataAccess
    {
        public LoginModelSL GetLoginSL(string company, string user, string pasword)
        {
            LoginModelSL model = new LoginModelSL();
            model.CompanyDB = company;// dataContext.context.Config.Where(X => X.C_Key == ConstantHelper.COMPANYDB).FirstOrDefault()?.C_Value;
            model.UserName = user;// dataContext.context.Config.Where(X => X.C_Key == ConstantHelper.USERNAMESL).FirstOrDefault()?.C_Value;
            model.Password = pasword;// dataContext.context.Config.Where(X => X.C_Key == ConstantHelper.PASSSL).FirstOrDefault()?.C_Value;
            return model;
        }
    }
}
