using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _24dh111896_Nike.Models.ViewModel
{
    // 1. Lớp định nghĩa cấu trúc dữ liệu cho MỖI DÒNG thống kê
    public class CategoryStatistic
    {
        public string CategoryName { get; set; }
        public int Quantity { get; set; }
        public decimal MaxPrice { get; set; }
        public decimal MinPrice { get; set; }
        public decimal AveragePrice { get; set; }
    }

    // 2. Lớp ViewModel chính chứa danh sách các thống kê
    public class StatisticalVM
    {
        public List<CategoryStatistic> Stats { get; set; }
    }
}