using System;
using System.Collections.Generic;

namespace DoAnNhom15.DTO
{
public class BanhNgotDTO : BanhDTO, ITroGia
    {
        private string cachBaoQuan;

        public string CachBaoQuan
        {
            get { return cachBaoQuan; }
            set
            {
                if (value == "Lạnh" || value == "Không lạnh")
                    cachBaoQuan = value;
                else
                    cachBaoQuan = "Lạnh";
            }
        }

        public BanhNgotDTO() : base()
        {
            CachBaoQuan = "Lạnh";
        }


        public BanhNgotDTO(string ten, DateTime nsx, int hsd, double gb, string cbq) : base(ten, nsx, hsd, gb)
        {
            CachBaoQuan = cbq;
        }

        public override double TinhGiaKhuyenMai(int soLuong)
        {
            int soNgayConLai = TinhSoNgayConLai();
            if (soNgayConLai <= 2 && soNgayConLai >= 0)
            {
                return GiaBan * 0.7; // Giảm 30%
            }
            return GiaBan;
        }

        public double TinhGiaTroGia()
        {
            return 1000;
        }
    }

}