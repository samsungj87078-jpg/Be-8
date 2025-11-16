using System.Web.Mvc;

namespace _24dh111896_Nike.Areas.Admin
{
    public class AdminAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "Admin";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Admin_default",
                "Admin/{controller}/{action}/{id}",
                new { controller = "Home", action = "Index", id = UrlParameter.Optional }, // <-- Đã thêm controller mặc định
                                                                                           // THÊM NAMESPACE: Chỉ định rõ ràng Controller Admin nằm ở đâu
                namespaces: new[] { "_24dh111896_Nike.Areas.Admin.Controllers" }
            );
        }
    }
}