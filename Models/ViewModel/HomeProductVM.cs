using System.Collections.Generic;
using PagedList;
using _24dh111896_Nike.Models; // Thay bằng Model gốc của bạn

namespace _24dh111896_Nike.Models.ViewModel
{
    public class HomeProductVM
    {
        public string SearchTerm { get; set; } // Cho phép tìm kiếm trên trang chủ
        public List<Product> FeaturedProducts { get; set; }
        public IPagedList<Product> NewProducts { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 6; // Mặc định 6 sản phẩm/trang
    }
}