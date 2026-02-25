using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyLuanVan
{
    public class TinNhan
    {
        private string maGV;
        private string tieuDe;
        private string noiDung;
        private DateTime thoiGian;
        public string MaGV
        {
            get { return maGV; }
        }
        public string TieuDe
        {
            get { return tieuDe; }
        }
        public string NoiDung
        {
            get { return noiDung; }
        }
        public DateTime ThoiGian
        {
            get { return thoiGian; }
        }

        public TinNhan(string maGV, string tieuDe, string noiDung, DateTime thoiGian)
        {
            this.maGV = maGV;
            this.tieuDe = tieuDe;
            this.noiDung = noiDung;
            this.thoiGian = thoiGian;
        }
    }
}