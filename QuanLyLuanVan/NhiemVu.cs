using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyLuanVan
{
    public class NhiemVu
    {
        public string MaGV { get; set; }
        public bool TrangThai { get; set; }
        public string TenTask { get; set; }
        public DateTime ThoiHan { get; set; }
        public string MoTa { get; set; }
        public string MaDeTai { get; set; }

        public NhiemVu(string maGV, bool trangThai, string tenTask, DateTime thoiHan, string moTa, string maDeTai)
        {
            MaGV = maGV;
            TrangThai = trangThai;
            TenTask = tenTask;
            ThoiHan = thoiHan;
            MoTa = moTa;
            MaDeTai = maDeTai;
        }
    }
}
