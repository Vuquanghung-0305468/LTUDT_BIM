using System.ComponentModel.DataAnnotations;

namespace LAB_3_11_2026.Models
{
    public class SinhVien
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        public string HoTen { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập quê quán")]
        public string Que { get; set; } = string.Empty;

        [Range(0, 10, ErrorMessage = "Điểm Toán từ 0 đến 10")]
        public double Toan { get; set; }

        [Range(0, 10, ErrorMessage = "Điểm Lý từ 0 đến 10")]
        public double Ly { get; set; }

        [Range(0, 10, ErrorMessage = "Điểm Hóa từ 0 đến 10")]
        public double Hoa { get; set; }

        public double DTB { get; set; }

        public SinhVien()
        {
        }

        public SinhVien(string hoTen, string que, double toan, double ly, double hoa)
        {
            HoTen = hoTen;
            Que = que;
            Toan = toan;
            Ly = ly;
            Hoa = hoa;
            TinhDiemTrungBinh();
        }

        public void TinhDiemTrungBinh()
        {
            DTB = Math.Round((Toan + Ly + Hoa) / 3.0, 2);
        }
    }
}
