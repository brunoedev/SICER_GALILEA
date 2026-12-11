using SICER.COMMON.Enums.UriColl;
using System;


namespace SICER.COMMON.UriColl.BSL
{
    public static class bCategory
    {
        public static Uri GetUriBaseAddress()
        {
            return new Uri($"{Properties.Resources.BSL_UriBaseAddress}CategoryService.svc/");
        }
        public static UriTemplate GetMethodTemplate(bCategoryMethodEnum method, out string requestMethod)
        {
            UriTemplate t = null;
            requestMethod = string.Empty;
            switch (method)
            {
                case bCategoryMethodEnum.GetCategories:
                    t = new UriTemplate("Category/List/?idPolicy={idPolicy}&docSubType={docSubType}&category={category}");
                    requestMethod = "GET";
                    break;
                case bCategoryMethodEnum.GetCategory:
                    t = new UriTemplate("Category/?id={id}");
                    requestMethod = "GET";
                    break;
                case bCategoryMethodEnum.CreateCategory:
                    t = new UriTemplate("Category");
                    requestMethod = "POST";
                    break;
                case bCategoryMethodEnum.UpdateCategory:
                    t = new UriTemplate("Category");
                    requestMethod = "PUT";
                    break;
                case bCategoryMethodEnum.DeleteCategory:
                    t = new UriTemplate("Category");
                    requestMethod = "DELETE";
                    break;
                default:
                    break;
            }
            return t;
        }
    }
}
