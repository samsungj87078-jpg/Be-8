using _24dh111896_Nike.Models;
using _24dh111896_Nike.Models.ViewModel; // Cần tạo PersonalMenuVM.cs trước
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace _24dh111896_Nike.Controllers
{
    public class MenuController : Controller
    {
        private NikeEntities db = new NikeEntities(); // Thay bằng tên Context của bạn

        // 1. Action cho MENU DANH MỤC
        // Mục đích: Hiển thị danh sách tất cả các Category
        [ChildActionOnly]
        public ActionResult CategoryMenu()
        {
            // Lấy danh sách tất cả Danh mục
            var categories = db.Categories
                               .OrderBy(c => c.CategoryName)
                               .ToList();

            // Trả về Partial View. View này sẽ duyệt qua danh sách Categories.
            return PartialView("CategoryMenuPV", categories);
        }

        // 2. Action cho MENU CÁ NHÂN (Tài khoản, Giỏ hàng)
        // Mục đích: Hiển thị trạng thái đăng nhập, tên người dùng và số lượng sản phẩm trong giỏ hàng
        [ChildActionOnly]
        public ActionResult PersonalMenu()
        {
            var model = new PersonalMenuVM();

            // Lấy trạng thái đăng nhập từ Session
            if (Session["Username"] != null)
            {
                model.IsLoggedIn = true;
                model.Username = Session["Username"].ToString();
            }
            else
            {
                model.IsLoggedIn = false;
                model.Username = "Tài khoản"; // Hiển thị mặc định nếu chưa đăng nhập
            }

            // Lấy số lượng sản phẩm trong giỏ hàng từ Session
            // GIẢ ĐỊNH: Giỏ hàng được lưu trong Session["Cart"] dưới dạng List<CartItem>
            var cart = Session["Cart"] as List<CartItem>;
            if (cart != null)
            {
                model.CartCount = cart.Count;
            }
            else
            {
                model.CartCount = 0;
            }

            // Trả về Partial View. View này sẽ xử lý hiển thị dropdown menu.
            return PartialView("PersonalMenuPV", model);
        }
    }
}