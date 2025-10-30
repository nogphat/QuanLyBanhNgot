using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DoAnNhom15.DTO;
using DoAnNhom15.DAL;
using DoAnNhom15.BLL;



namespace DoAnNhom15.GUI
{
 public class ManHinhChinh
    {
        private BanhBLL banhBLL;
        private KhachHangBLL khachHangBLL;
        private NhapLieuHelper nhapLieuHelper;

        public ManHinhChinh()
        {
            banhBLL = new BanhBLL();
            khachHangBLL = new KhachHangBLL(banhBLL);
            nhapLieuHelper = new NhapLieuHelper(banhBLL);
        }

        // 
        public void KhoiTao()
        {
            try
            {
                Console.WriteLine("Đang tải dữ liệu...");
                banhBLL.DocDuLieu();
                khachHangBLL.DocDuLieu();
                Console.WriteLine("Tải dữ liệu thành công!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        // 
        private void HienThiMenu()
        {
            int width = 70;
            string separator = new string('=', width);

            Console.WriteLine(separator);
            Console.WriteLine("QUẢN LÝ TIỆM BÁNH NGỌT".PadLeft(width / 2 + "QUẢN LÝ TIỆM BÁNH NGỌT".Length / 2));
            Console.WriteLine(separator);
            Console.WriteLine("--- CHỨC NĂNG SẢN PHẨM (DSBN) ---".PadLeft(width / 2 + "--- CHỨC NĂNG SẢN PHẨM (DSBN) ---".Length / 2));
            Console.WriteLine(" 1. Xuất toàn bộ danh sách sản phẩm.".PadRight(width));
            Console.WriteLine(" 2. Thêm mới 1 sản phẩm (nhập từ bàn phím).".PadRight(width));
            Console.WriteLine(" 3. Tìm kiếm sản phẩm theo tên.".PadRight(width));
            Console.WriteLine(" 4. Cập nhật giá Bánh Handmade tăng 3%.".PadRight(width));
            Console.WriteLine(" 5. Xuất bánh có giá bán trên 150.000 VND.".PadRight(width));
            Console.WriteLine(" 6. Xuất tất cả Bánh Handmade.".PadRight(width));
            Console.WriteLine(" 7. Xuất bánh sản xuất trên 3 tháng.".PadRight(width));
            Console.WriteLine("----------------------------------------------------------".PadRight(width));
            Console.WriteLine("--- CHỨC NĂNG KHÁCH HÀNG (DSKH) ---".PadLeft(width / 2 + "--- CHỨC NĂNG KHÁCH HÀNG (DSKH) ---".Length / 2));
            Console.WriteLine(" 8. Xuất danh sách thông tin khách hàng.".PadRight(width));
            Console.WriteLine(" 9. Xuất danh sách bánh đã mua theo tên khách hàng.".PadRight(width));
            Console.WriteLine(" 10. Xuất khách hàng đã mua hơn 3 sản phẩm.".PadRight(width));
            Console.WriteLine("----------------------------------------------------------".PadRight(width));
            Console.WriteLine(" 11. THÊM KHÁCH HÀNG MỚI VÀ MUA BÁNH.".PadRight(width));
            Console.WriteLine(" 12. Lưu dữ liệu hiện tại vào file XML.".PadRight(width));
            Console.WriteLine(" 0. Thoát chương trình.".PadRight(width));
            Console.WriteLine(separator);
            Console.Write("Nhập lựa chọn của bạn: ");
        }

        // 
        private void ThucHienMuaBanh(KhachHangDTO khachHang)
        {
            Console.WriteLine($"\nKHÁCH HÀNG: {khachHang.TenKH} - Bắt đầu mua hàng.");

            bool tiepTucMua = true;

            while (tiepTucMua)
            {
                Console.WriteLine("\n--- CHỌN HÀNH ĐỘNG ---");
                Console.WriteLine(" (1) Chọn bánh để mua");
                Console.WriteLine(" (0) Hoàn tất mua hàng");
                Console.Write("Lựa chọn: ");
                string luaChon = Console.ReadLine();

                if (luaChon == "0")
                {
                    tiepTucMua = false;
                    break;
                }
                else if (luaChon == "1")
                {
                    BanhDTO banhDuocChon = nhapLieuHelper.ChonBanhMua();
                    if (banhDuocChon != null)
                    {
                        khachHangBLL.ThemBanhVaoGioHang(khachHang, banhDuocChon);
                        Console.WriteLine($"Đã thêm '{banhDuocChon.TenBanh}' vào giỏ hàng. Tổng số sản phẩm: {khachHang.DanhSachBanhDaMua.Count}");
                    }
                }
                else
                {
                    Console.WriteLine("Lựa chọn không hợp lệ.");
                }
            }

            if (khachHang.DanhSachBanhDaMua.Count > 0)
            {
                Console.WriteLine($"\n--- ĐƠN HÀNG ĐÃ HOÀN TẤT CHO KH: {khachHang.TenKH} ---");
                HienThiHelper.HienThiKhachHangChiTiet(khachHang);
            }
            else
            {
                Console.WriteLine("\nKhách hàng không mua sản phẩm nào.");
            }
        }

        // 
        private void XuLyChucNang(int luaChon)
        {
            Console.WriteLine("\n==========================================================");
            
            try
            {
                switch (luaChon)
                {
                    case 1:
                        Console.WriteLine("[1] XUẤT TOÀN BỘ DANH SÁCH SẢN PHẨM");
                        HienThiHelper.HienThiDanhSachBanh(banhBLL.DanhSachBanh);
                        break;

                    case 2:
                        Console.WriteLine("[2] THÊM MỚI SẢN PHẨM (NHẬP TỪ BÀN PHÍM)");
                        BanhDTO banhMoi = nhapLieuHelper.NhapBanhMoi();
                        if (banhBLL.ThemBanh(banhMoi))
                        {
                            Console.WriteLine($"\nĐã thêm bánh '{banhMoi.TenBanh}' vào danh sách.");
                        }
                        else
                        {
                            Console.WriteLine("\nKhông thể thêm bánh.");
                        }
                        break;

                    case 3:
                        Console.WriteLine("[3] TÌM KIẾM SẢN PHẨM THEO TÊN");
                        Console.Write("   Nhập tên bánh cần tìm: ");
                        string tenCanTim = Console.ReadLine();
                        BanhDTO timThay = banhBLL.TimKiemTheoTen(tenCanTim);
                        if (timThay != null)
                        {
                            Console.WriteLine($"\n--- KẾT QUẢ TÌM KIẾM cho '{tenCanTim}' ---");
                            HienThiHelper.HienThiTieuDeBanh();
                            HienThiHelper.HienThiBanh(timThay);
                            Console.WriteLine("------------------------------------------------------------------------------------------------");
                        }
                        else
                        {
                            Console.WriteLine($"Không tìm thấy sản phẩm nào có tên '{tenCanTim}'.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("[4] CẬP NHẬT GIÁ BÁNH HANDMADE TĂNG 3%");
                        int soLuongCapNhat = banhBLL.CapNhatGiaBanhHandmade();
                        Console.WriteLine($"\nĐã cập nhật giá bán cho {soLuongCapNhat} bánh Handmade (tăng 3%).");
                        break;

                    case 5:
                        Console.WriteLine("[5] XUẤT BÁNH CÓ GIÁ BÁN TRÊN 150.000 VND");
                        var banhGiaCao = banhBLL.LayBanhGiaTren(150000);
                        HienThiHelper.HienThiDanhSachBanh(banhGiaCao);
                        break;

                    case 6:
                        Console.WriteLine("[6] XUẤT TẤT CẢ BÁNH HANDMADE");
                        var banhHandmade = banhBLL.LayTatCaBanhHandmade();
                        HienThiHelper.HienThiDanhSachBanh(banhHandmade, 
                            $"--- DANH SÁCH CÁC SẢN PHẨM THUỘC LOẠI BÁNH HANDMADE ({banhHandmade.Count} sản phẩm) ---");
                        break;

                    case 7:
                        Console.WriteLine("[7] XUẤT BÁNH SẢN XUẤT TRÊN 3 THÁNG");
                        var banhCu = banhBLL.LayBanhSanXuatTren3Thang();
                        DateTime thoiDiem3ThangTruoc = DateTime.Now.AddMonths(-3);
                        HienThiHelper.HienThiDanhSachBanh(banhCu, 
                            $"--- DANH SÁCH BÁNH SẢN XUẤT TRƯỚC {thoiDiem3ThangTruoc:dd/MM/yyyy} (Trên 3 tháng) ---");
                        break;

                    case 8:
                        Console.WriteLine("[8] XUẤT DANH SÁCH THÔNG TIN KHÁCH HÀNG");
                        HienThiHelper.HienThiDanhSachKhachHang(khachHangBLL.DanhSachKhachHang);
                        break;

                    case 9:
                        Console.WriteLine("[9] XUẤT DANH SÁCH BÁNH ĐÃ MUA THEO TÊN KHÁCH HÀNG");
                        Console.Write("   Nhập tên khách hàng: ");
                        string tenKhach = Console.ReadLine();
                        var khachHang = khachHangBLL.TimKhachHangTheoTen(tenKhach);
                        
                        Console.WriteLine($"\n--- KẾT QUẢ TÌM KIẾM CHO KHÁCH HÀNG: '{tenKhach}' ---");
                        if (khachHang != null)
                        {
                            Console.WriteLine($"Mã KH: {khachHang.MaKH} | Tên: {khachHang.TenKH} | SĐT: {khachHang.SDT}");
                            HienThiHelper.HienThiKhachHangChiTiet(khachHang);
                        }
                        else
                        {
                            Console.WriteLine("Không tìm thấy khách hàng có tên này.");
                        }
                        break;

                    case 10:
                        Console.WriteLine("[10] XUẤT KHÁCH HÀNG ĐÃ MUA HƠN 3 SẢN PHẨM");
                        var khachMuaNhieu = khachHangBLL.LayKhachHangMuaNhieuHon(3);
                        Console.WriteLine($"\n--- DANH SÁCH KHÁCH HÀNG ĐÃ MUA HƠN 3 SẢN PHẨM ---");
                        if (khachMuaNhieu.Count == 0)
                        {
                            Console.WriteLine("Không có khách hàng nào thỏa mãn.");
                        }
                        else
                        {
                            HienThiHelper.HienThiDanhSachKhachHang(khachMuaNhieu);
                        }
                        break;

                    case 11:
                        Console.WriteLine("[11] THÊM KHÁCH HÀNG MỚI VÀ MUA BÁNH");
                        KhachHangDTO khachHangMoi = nhapLieuHelper.NhapKhachHangMoi(khachHangBLL);
                        ThucHienMuaBanh(khachHangMoi);
                        
                        if (khachHangMoi.DanhSachBanhDaMua.Count > 0)
                        {
                            khachHangBLL.ThemKhachHang(khachHangMoi);
                            Console.WriteLine("\nĐã thêm khách hàng vào hệ thống.");
                        }
                        break;

                    case 12:
                        Console.WriteLine("[12] LƯU DỮ LIỆU HIỆN TẠI VÀO FILE XML");
                        banhBLL.LuuDuLieu();
                        khachHangBLL.LuuDuLieu();
                        Console.WriteLine("\nĐã lưu dữ liệu thành công!");
                        break;

                    case 0:
                        Console.WriteLine("Cảm ơn đã sử dụng chương trình. Hẹn gặp lại!");
                        Environment.Exit(0);
                        break;

                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng thử lại.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi xảy ra: {ex.Message}");
            }
        }

        // Chạy chương trình chính
        public void ChayUngDung()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            KhoiTao();

            int luaChon = -1;
            while (luaChon != 0)
            {
                HienThiMenu();
                if (int.TryParse(Console.ReadLine(), out luaChon))
                {
                    XuLyChucNang(luaChon);
                }
                else
                {
                    Console.WriteLine("\nVui lòng chỉ nhập số cho lựa chọn.");
                }

                Console.Write("\nNhấn phím bất kỳ để tiếp tục...");
                Console.ReadKey();
                Console.Clear();
            }
}
}
}