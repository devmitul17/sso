using System.Web;
using System.Web.Mvc;

namespace ClientMVCApp4_7_1
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
