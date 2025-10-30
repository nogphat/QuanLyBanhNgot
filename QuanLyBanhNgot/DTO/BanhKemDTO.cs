using System;
using System.Collections.Generic;

namespace DoAnNhom15.DTO
{
public class BanhKemDTO : BanhDTO
    {
        private int kichThuoc;

        public int KichThuoc
        {
            get { return kichThuoc; }
            set
            {
                int[] kichThuocHopLe = { 18, 20, 24, 28, 32 };
                if (Array.Exists(kichThuocHopLe, kt => kt == value))
                    kichThuoc = value;
                else
                    kichThuoc = 18; 
            }
        }

        public BanhKemDTO() : base()
        {
            KichThuoc = 20;
        }

        public BanhKemDTO(string ten, DateTime nsx, int hsd, double gb, int kt) : base(ten, nsx, hsd, gb)
        {
            KichThuoc = kt;
        }

        public override double TinhGiaKhuyenMai(int soLuong)
        {
            if (KichThuoc >= 28)
            {
                return GiaBan * 0.93; // Giảm 7%
            }
            return GiaBan;
        }
    }
}