using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using DoAnNhom15.DTO;
using System.IO; // thư viện của path.combine . có thể xoá nếu kh dùng path.combine mà dùng  private string duongDanFile = "../../QuanLyBanhNgot.xml";
namespace DoAnNhom15.DAL
{ public class BanhDAL
    {
        private readonly string duongDanFile =
           Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\QuanLyBanhNgot.xml"));


        // Đọc danh sách bánh từ XML
        public List<BanhDTO> DocDanhSachBanh()
        {
            List<BanhDTO> danhSach = new List<BanhDTO>();

            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(duongDanFile);
                XmlNodeList nodeList = doc.SelectNodes("/CuaHangBanh/DanhSachSanPham/SanPham");

                foreach (XmlNode node in nodeList)
                {
                    BanhDTO banh;
                    string ten = node["TenBanh"].InnerText;
                    DateTime nsx = DateTime.Parse(node["NgaySanXuat"].InnerText);
                    int hsd = int.Parse(node["ThoiHanSuDung"].InnerText);
                    double giaban = double.Parse(node["GiaBan"].InnerText);
                    string loai = node.Attributes["Loai"].Value;

                    if (loai.Equals("BanhKem"))
                    {
                        int kichthuoc = int.Parse(node["KichThuoc"].InnerText);
                        banh = new BanhKemDTO(ten, nsx, hsd, giaban, kichthuoc);
                    }
                    else if (loai.Equals("BanhHandmade"))
                    {
                        string dongbanh = node["DongBanh"].InnerText;
                        banh = new BanhHandmadeDTO(ten, nsx, hsd, giaban, dongbanh);
                    }
                    else 
                    {
                        bool cbqBool = bool.Parse(node["CachBaoQuanLanh"].InnerText);
                        string cbq = cbqBool ? "Lạnh" : "Không lạnh";
                        banh = new BanhNgotDTO(ten, nsx, hsd, giaban, cbq);
                    }

                    danhSach.Add(banh);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi đọc file XML: " + ex.Message);
            }

            return danhSach;
        }

        // Lưu danh sách bánh vào XML
        public void LuuDanhSachBanh(List<BanhDTO> danhSach)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(duongDanFile);
                XmlNode rootNode = doc.SelectSingleNode("/CuaHangBanh/DanhSachSanPham");
                rootNode.RemoveAll();

                foreach (BanhDTO banh in danhSach)
                {
                    XmlElement sanPhamNode = doc.CreateElement("SanPham");

                    if (banh is BanhKemDTO)
                    {
                        sanPhamNode.SetAttribute("Loai", "BanhKem");
                        XmlElement ktNode = doc.CreateElement("KichThuoc");
                        ktNode.InnerText = ((BanhKemDTO)banh).KichThuoc.ToString();
                        sanPhamNode.AppendChild(ktNode);
                    }
                    else if (banh is BanhHandmadeDTO)
                    {
                        sanPhamNode.SetAttribute("Loai", "BanhHandmade");
                        XmlElement dbNode = doc.CreateElement("DongBanh");
                        dbNode.InnerText = ((BanhHandmadeDTO)banh).DongBanh;
                        sanPhamNode.AppendChild(dbNode);
                    }
                    else if (banh is BanhNgotDTO)
                    {
                        sanPhamNode.SetAttribute("Loai", "BanhNgot");
                        XmlElement cbqNode = doc.CreateElement("CachBaoQuanLanh");
                        bool cbqBool = ((BanhNgotDTO)banh).CachBaoQuan == "Lạnh";
                        cbqNode.InnerText = cbqBool.ToString().ToLower();
                        sanPhamNode.AppendChild(cbqNode);
                    }

                    XmlElement tenNode = doc.CreateElement("TenBanh");
                    tenNode.InnerText = banh.TenBanh;
                    sanPhamNode.AppendChild(tenNode);

                    XmlElement nsxNode = doc.CreateElement("NgaySanXuat");
                    nsxNode.InnerText = banh.NgaySanXuat.ToString("yyyy-MM-dd");
                    sanPhamNode.AppendChild(nsxNode);

                    XmlElement hsdNode = doc.CreateElement("ThoiHanSuDung");
                    hsdNode.InnerText = banh.HanSuDung.ToString();
                    sanPhamNode.AppendChild(hsdNode);

                    XmlElement gbNode = doc.CreateElement("GiaBan");
                    gbNode.InnerText = banh.GiaBan.ToString();
                    sanPhamNode.AppendChild(gbNode);

                    rootNode.AppendChild(sanPhamNode);
                }

                doc.Save(duongDanFile);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lưu file XML: " + ex.Message);
            }
        }
    }

}