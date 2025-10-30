using System;
using System.Collections.Generic;

namespace DoAnNhom15.DTO
{
public class BanhHandmadeDTO : BanhDTO, ITroGia
    {
        private string dongBanh;

        public string DongBanh
        {
            get { return dongBanh; }
            set { dongBanh = value; }
        }

        public BanhHandmadeDTO() : base()
        {
            DongBanh = "Singapore";
        }

        public BanhHandmadeDTO(string ten, DateTime nsx, int hsd, double gb, string db) : base(ten, nsx, hsd, gb)
        {
            DongBanh = db;
        }

        public override double TinhGiaKhuyenMai(int soLuong)
        {
            if (soLuong >= 5)
            {
                return GiaBan * 0.95; // Giảm 5%
            }
            return GiaBan;
        }

        public double TinhGiaTroGia()
        {
            return 2000;
        }
    }

}