using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using PagedList;
using _24dh111896_Nike.Models;
using _24dh111896_Nike.Models.ViewModel;

namespace _24dh111896_Nike.Areas.Admin.Controllers
{
    public class CustomersController : Controller
    {
        private NikeEntities db = new NikeEntities();

        // GET: Admin/Customers (Tích hợp Tìm kiếm, Sắp xếp, Phân trang)
        public ActionResult Index(string searchTerm, string sortOrder, int? page)
        {
            // --- 1. KHỞI TẠO VÀ TRUY VẤN ---
            var model = new CustomerSearchVM();
            int pageSize = 10; // Đặt kích thước trang mặc định

            // Đặt các giá trị View/Model cần thiết cho View
            ViewBag.CurrentSort = sortOrder;
            ViewBag.CurrentFilter = searchTerm;

            // Thiết lập các tùy chọn sắp xếp cho View
            ViewBag.NameSortParm = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewBag.EmailSortParm = sortOrder == "email_asc" ? "email_desc" : "email_asc";

            var customers = db.Customers.AsQueryable();

            // --- 2. LỌC THEO TIÊU CHÍ (Tìm kiếm) ---
            if (!string.IsNullOrEmpty(searchTerm))
            {
                customers = customers.Where(c =>
                    c.CustomerName.Contains(searchTerm) ||
                    c.CustomerEmail.Contains(searchTerm) ||
                    c.CustomerPhone.Contains(searchTerm) ||
                    c.Username.Contains(searchTerm));
            }

            // --- 3. SẮP XẾP KẾT QUẢ ---
            switch (sortOrder)
            {
                case "name_desc":
                    customers = customers.OrderByDescending(c => c.CustomerName);
                    break;
                case "email_asc":
                    customers = customers.OrderBy(c => c.CustomerEmail);
                    break;
                case "email_desc":
                    customers = customers.OrderByDescending(c => c.CustomerEmail);
                    break;
                default:
                    customers = customers.OrderBy(c => c.CustomerName); // Mặc định sắp xếp theo Tên (tăng dần)
                    break;
            }

            // --- 4. PHÂN TRANG ---
            int pageNumber = (page ?? 1);

            // Gán kết quả đã phân trang vào ViewModel
            model.Customers = customers.ToPagedList(pageNumber, pageSize);

            // Gán lại các giá trị Search/Sort vào Model để sử dụng cho Pagination Links
            model.SearchTerm = searchTerm;
            model.SortOrder = sortOrder;
            model.PageNumber = pageNumber;
            model.PageSize = pageSize;

            return View(model);
        }

        // GET: Admin/Customers/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
        }

        // GET: Admin/Customers/Create
        public ActionResult Create()
        {
            // SỬA LỖI CS0533: Đổi tên thuộc tính thành Value và DisplayText để tránh trùng lặp
            ViewBag.Username = new SelectList(
                db.Users.Select(u => new { Value = u.Username, DisplayText = u.Username }),
                "Value",
                "DisplayText"
            );
            return View();
        }

        // POST: Admin/Customers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CustomerID,CustomerName,CustomerPhone,CustomerEmail,CustomerAddress,Username")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                db.Customers.Add(customer);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            // SỬA LỖI CS0533
            ViewBag.Username = new SelectList(
                db.Users.Select(u => new { Value = u.Username, DisplayText = u.Username }),
                "Value",
                "DisplayText",
                customer.Username
            );
            return View(customer);
        }

        // GET: Admin/Customers/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            // SỬA LỖI CS0533
            ViewBag.Username = new SelectList(
                db.Users.Select(u => new { Value = u.Username, DisplayText = u.Username }),
                "Value",
                "DisplayText",
                customer.Username
            );
            return View(customer);
        }

        // POST: Admin/Customers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CustomerID,CustomerName,CustomerPhone,CustomerEmail,CustomerAddress,Username")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                db.Entry(customer).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            // SỬA LỖI CS0533
            ViewBag.Username = new SelectList(
                db.Users.Select(u => new { Value = u.Username, DisplayText = u.Username }),
                "Value",
                "DisplayText",
                customer.Username
            );
            return View(customer);
        }

        // GET: Admin/Customers/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
        }

        // POST: Admin/Customers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                Customer customer = db.Customers.Find(id);
                if (customer == null)
                {
                    return HttpNotFound();
                }

                db.Customers.Remove(customer);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Khách hàng đã được xóa thành công.";
                return RedirectToAction("Index");
            }
            catch (Exception ex) // <-- Khắc phục lỗi CS0168
            {
                // Ghi log lỗi để sử dụng biến 'ex'
                System.Diagnostics.Debug.WriteLine(ex.Message);
                TempData["ErrorMessage"] = "Lỗi khi xóa dữ liệu. Vui lòng thử lại.";
                return RedirectToAction("Delete", new { id = id });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}