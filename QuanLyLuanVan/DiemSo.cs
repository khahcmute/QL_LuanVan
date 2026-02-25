using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyLuanVan
{
    public class DiemSo
    {
        private string mssv;
        private string maDT;
        private float diemso;
        private string nhanXet;
        public string MSSV
        {
            get { return mssv; }
        }
        public string MaDT
        {
            get { return maDT; }
        }

        public float Diem
        {
            get { return diemso; }
        }

        public string NhanXet
        {
            get { return nhanXet; }
        }

        public DiemSo(string mssv, string maDT, float diemso, string nhanXet)
        {
            this.mssv = mssv;
            this.maDT = maDT;
            this.diemso = diemso;
            this.nhanXet = nhanXet;
        }
    }
}
