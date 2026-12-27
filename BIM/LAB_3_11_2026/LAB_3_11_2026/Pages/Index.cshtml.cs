using LAB_3_11_2026.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LAB_3_11_2026.Pages
{
    public class IndexModel : PageModel
    {
        private static readonly List<SinhVien> _danhSach = new List<SinhVien>();

        [BindProperty]
        public SinhVien SinhVienMoi { get; set; } = new SinhVien();

        public List<SinhVien> DSSV => _danhSach;

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var sv = new SinhVien(
                SinhVienMoi.HoTen,
                SinhVienMoi.Que,
                SinhVienMoi.Toan,
                SinhVienMoi.Ly,
                SinhVienMoi.Hoa
            );
            _danhSach.Add(sv);

            return RedirectToPage();
        }

        public IActionResult OnPostXoa(int index)
        {
            if (index >= 0 && index < _danhSach.Count)
            {
                _danhSach.RemoveAt(index);
            }
            return RedirectToPage();
        }

        public IActionResult OnPostXoaTatCa()
        {
            _danhSach.Clear();
            return RedirectToPage();
        }
    }
}
