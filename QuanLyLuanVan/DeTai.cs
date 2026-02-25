using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace QuanLyLuanVan
{
    public class DeTai
    {
        private string maDeTai;
        private string tenDeTai;
        private string tenGiangVien;
        private string theLoai;
        private string congNghe;
        private string moTa;
        private bool trangThai;
        private string maGV;
        public string MaGV
        {
            get { return maGV; }
        }

        public string MaDeTai
        {
            get { return maDeTai; }
        }

        public string TenDeTai
        {
            get { return tenDeTai; }
        }

        public string TenGiangVien
        {
            get { return tenGiangVien; }
        }

        public string Theloai
        {
            get { return theLoai; }
        }

        public string CongNghe
        {
            get { return congNghe; }
        }
        public string MoTa
        {
            get { return moTa; }
        }

        public bool TrangThai
        {
            get { return trangThai; }
        }
        public DeTai(string maDeTai, string tenDeTai, string tenGiangVien, string theLoai, string congNghe, string moTa, bool trangThai)
        {
            this.maDeTai = maDeTai;
            this.tenDeTai = tenDeTai;
            this.tenGiangVien = tenGiangVien;
            this.theLoai = theLoai;
            this.congNghe = congNghe;
            this.moTa = moTa;
            this.trangThai = trangThai;
        }
        public DeTai(string maGV)
        {
            this.maGV = maGV;
        }
    }
}
