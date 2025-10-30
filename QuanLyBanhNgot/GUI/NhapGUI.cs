using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DoAnNhom15.BLL;
using DoAnNhom15.DTO;
using DoAnNhom15.DAL;

namespace DoAnNhom15.GUI
{
public class NhapLieuHelper
    {
        private BanhBLL banhBLL;

        public NhapLieuHelper(BanhBLL banhBLL)
        {
            this.banhBLL = banhBLL;
        }

        // Nhập thông tin bánh mới
        public BanhDTO NhapBanhMoi()
        {
            Console.WriteLine("--- NHẬP THÔNG TIN SẢN PHẨM MỚI ---");
            Console.Write("Nhập Tên Bánh: ");
            string ten = Console.ReadLine();

            DateTime nsx;
            while (true)
            {
                Console.Write("Nhập Ngày Sản Xuất (dd/MM/yyyy): ");
                if (DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", null, 
                    System.Globalization.DateTimeStyles.None, out nsx))
                    break;
                Console.WriteLine("Ngày không hợp lệ. Vui lòng nhập lại.");
            }

            int hsd;
            while (true)
            {
                Console.Write("Nhập Hạn Sử Dụng (ngày): ");
                if (int.TryParse(Console.ReadLine(), out hsd) && hsd > 0)
                    break;
                Console.WriteLine("HSD không hợp lệ. Vui lòng nhập lại số nguyên dương.");
            }

            double giaban;
            while (true)
            {
                Console.Write("Nhập Giá Bán: ");
                if (double.TryParse(Console.ReadLine(), out giaban) && giaban > 0)
                    break;
                Console.WriteLine("Giá bán không hợp lệ. Vui lòng nhập lại số dương.");
            }

            Console.WriteLine("Chọn loại bánh: (1) Bánh Kem, (2) Bánh Handmade, (3) Bánh Ngọt: ");
            string loai = Console.ReadLine();

            if (loai == "1")
            {
                int kichthuoc;
                while (true)
                {
                    Console.Write("Nhập Kích Thước (18, 20, 24, 28, 32 cm): ");
                    if (int.TryParse(Console.ReadLine(), out kichthuoc))
                        return new BanhKemDTO(ten, nsx, hsd, giaban, kichthuoc);
                    Console.WriteLine("Kích thước không hợp lệ. Vui lòng nhập lại.");
                }
            }
            else if (loai == "2")
            {
                Console.Write("Nhập Dòng Bánh (vd: Singapore, Đài Loan): ");
                string dongbanh = Console.ReadLine();
                return new BanhHandmadeDTO(ten, nsx, hsd, giaban, dongbanh);
            }
            else if (loai == "3")
            {
                Console.Write("Cần bảo quản lạnh? (Y/N): ");
                string cbq = Console.ReadLine().ToUpper() == "Y" ? "Lạnh" : "Không lạnh";
                return new BanhNgotDTO(ten, nsx, hsd, giaban, cbq);
            }

            Console.WriteLine("Loại bánh không hợp lệ, mặc định thêm Bánh Ngọt.");
            return new BanhNgotDTO(ten, nsx, hsd, giaban, "Không lạnh");
        }

        // Nhập thông tin khách hàng mới
        public KhachHangDTO NhapKhachHangMoi(KhachHangBLL khachHangBLL)
        {
            string ma, ten, sdt;

            Console.WriteLine("--- NHẬP THÔNG TIN KHÁCH HÀNG MỚI ---");

            while (true)
            {
                Console.Write("Nhập Mã Khách Hàng (ví dụ: KH004): ");
                ma = Console.ReadLine();
                if (khachHangBLL.KiemTraMaTonTai(ma))
                {
                    Console.WriteLine("Mã Khách Hàng đã tồn tại. Vui lòng nhập mã khác.");
                }
                else
                {
                    break;
                }
            }

            Console.Write("Nhập Tên Khách Hàng: ");
            ten = Console.ReadLine();

            while (true)
            {
                Console.Write("Nhập Số Điện Thoại (10 số, bắt đầu bằng 0): ");
                sdt = Console.ReadLine();
                if (khachHangBLL.KiemTraSDTTonTai(sdt))
                {
                    Console.WriteLine("Số Điện Thoại đã tồn tại. Vui lòng nhập số khác.");
                }
                else
                {
                    break;
                }
            }

            return new KhachHangDTO(ma, ten, sdt, new List<BanhDTO>());
        }

        // Chọn bánh để mua (theo loại)
        public BanhDTO ChonBanhMua()
        {
            Console.WriteLine("\n--- CHỌN LOẠI BÁNH ---");
            Console.WriteLine(" (1) Bánh Kem, (2) Bánh Handmade, (3) Bánh Ngọt");
            Console.Write("Lựa chọn: ");
            string loaiChon = Console.ReadLine();
            string loaiBanh = "";

            if (loaiChon == "1") loaiBanh = "BanhKem";
            else if (loaiChon == "2") loaiBanh = "BanhHandmade";
            else if (loaiChon == "3") loaiBanh = "BanhNgot";
            else
            {
                Console.WriteLine("Lựa chọn loại bánh không hợp lệ.");
                return null;
            }

            List<BanhDTO> banhTheoLoai = banhBLL.LayBanhTheoLoai(loaiBanh);
            if (banhTheoLoai.Count == 0)
            {
                Console.WriteLine($"Hiện không có sản phẩm loại {loaiBanh} nào.");
                return null;
            }

            HienThiHelper.HienThiTieuDeBanh();
            for (int i = 0; i < banhTheoLoai.Count; i++)
            {
                Console.Write($"[{i + 1,2}] ");
                HienThiHelper.HienThiBanh(banhTheoLoai[i]);
            }
            Console.WriteLine("------------------------------------------------------------------------------------------------");

            Console.Write($"Nhập số thứ tự của bánh muốn mua (1-{banhTheoLoai.Count}): ");
            if (int.TryParse(Console.ReadLine(), out int sttBanh))
            {
                if (sttBanh > 0 && sttBanh <= banhTheoLoai.Count)
                {
                    return banhTheoLoai[sttBanh - 1];
                }
            }

            Console.WriteLine("Số thứ tự bánh không hợp lệ.");
            return null;
        }
    }
}