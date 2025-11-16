using System.Web.Mvc;
using System.Web.Routing;

namespace _24dh111896_Nike
{
    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // ĐÃ SỬA LỖI: Chỉ định NAMESPACE của Customer Site (Controller gốc)
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                // BẮT BUỘC: Chỉ định Namespace gốc để ưu tiên Customer Site Controllers
                namespaces: new[] { "_24dh111896_Nike.Controllers" }
            );
        }
    }
}