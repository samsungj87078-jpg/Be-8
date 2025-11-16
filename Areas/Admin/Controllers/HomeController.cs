using System.Linq;
using System.Web.Mvc;
using System.Collections.Generic;
using System;
// Cần thêm System.Data.Entity để sử dụng Include nếu cần
using System.Data.Entity;
using _24dh111896_Nike.Models; // Context và Model gốc
using _24dh111896_Nike.Models.ViewModel; // ViewModel StatiscalVM, CategoryStatistic

namespace _24dh111896_Nike.Areas.Admin.Controllers
{
    // LƯU Ý: Controller này phải nằm trong Areas/Admin/Controllers để xử lý trang thống kê Admin
    public class HomeController : Controller
    {
        private NikeEntities db = new NikeEntities(); // Thay NikeEntities bằng tên Entity Context của bạn

        // GET: Admin/Home 
        public ActionResult Index()
        {
            // 1. KHỞI TẠO MODEL ĐỂ ĐẢM BẢO KHÔNG CÓ LỖI NULLREFERENCEEXCEPTION
            var model = new StatisticalVM();

            try
            {
                // 2. Truy vấn dữ liệu thống kê, nhóm theo Category
                var stats = db.Products
                    // Đảm bảo Include nếu cần dữ liệu từ bảng Category, mặc dù GroupBy thường đã có sẵn Category Name
                    .Include(p => p.Category)
                    .GroupBy(p => p.Category.CategoryName)
                    .Select(g => new CategoryStatistic
                    {
                        CategoryName = g.Key,
                        Quantity = g.Count(),
                        MaxPrice = g.Max(p => p.ProductPrice),
                        MinPrice = g.Min(p => p.ProductPrice),
                        AveragePrice = g.Average(p => p.ProductPrice)
                    })
                    .ToList();

                model.Stats = stats;
            }
            catch (Exception )
            {
                // Nếu có lỗi DB (ví dụ: không có sản phẩm nào), gán List rỗng để View không lỗi
                model.Stats = new List<CategoryStatistic>();
                // Bạn có thể log lỗi ex.Message ở đây để kiểm tra nguyên nhân
            }

            // 3. Trả về Model đã được khởi tạo
            return View(model);
        }

        // ... (Bạn có thể thêm các Action khác ở đây nếu cần)

    }
}