namespace SICER.EXT.TOSAP.Libreria.Enums.UriColl
{
    public enum bUserMethodEnum
    {
        /// <summary>
        /// User/{idCompany}/{id=null}/{employCode=null}/{name=null}/{email=null}
        /// </summary>
        GetUsers = 0,
        /// <summary>
        /// User/Login/{codeOrEmail}
        /// </summary>
        GetUserByCodeOrEmail = 1,
        /// <summary>
        /// User
        /// </summary>
        CreateUser = 2,
        /// <summary>
        /// User
        /// </summary>
        UpdateUser = 3,
        /// <summary>
        /// User
        /// </summary>
        DeleteUser = 4,
        GetUser = 5,
        GetUserByRolCompany = 6,
    }
}
