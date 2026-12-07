using System;

namespace QLThuVien.Web.DTO
{
    public class TheLoaiWebModel
    {
        public string MaTL { get; set; } = string.Empty;
        public string TenTL { get; set; } = string.Empty;
    }

    public class LookupItemWeb
    {
        public string Ma { get; set; } = string.Empty;
        public string Ten { get; set; } = string.Empty;
    }

    public class DauSachEditModel
    {
        public string MaDauSach { get; set; } = string.Empty;
        public string TenSach { get; set; } = string.Empty;
        public string MaTG { get; set; } = string.Empty;
        public string MaTL { get; set; } = string.Empty;
        public string MaNXB { get; set; } = string.Empty;
        public int? NamXB { get; set; } = DateTime.Now.Year;
        public decimal DonGia { get; set; }
    }

    public class DauSachTraCuu
    {
        public string MaDauSach { get; set; } = string.Empty;
        public string TenSach { get; set; } = string.Empty;
        public string TenTacGia { get; set; } = string.Empty;
        public string TenTheLoai { get; set; } = string.Empty;
        public string TenNXB { get; set; } = string.Empty;
        public int NamXB { get; set; }
        public int SoLuong { get; set; }
        public int SLChoMuon { get; set; }
        public int SLConLai { get; set; }
        public decimal DonGia { get; set; }

        public bool ConSach => SLConLai > 0;
    }

    public class YeuCauMuonWeb
    {
        public string MaYeuCau { get; set; } = string.Empty;
        public string MaDocGia { get; set; } = string.Empty;
        public string TenDocGia { get; set; } = string.Empty;
        public string MaDauSach { get; set; } = string.Empty;
        public string TenSach { get; set; } = string.Empty;
        public DateTime NgayYeuCau { get; set; } = DateTime.Now;
        public string GhiChu { get; set; } = string.Empty;
        public string TrangThai { get; set; } = "Chờ duyệt";
        public string? MaPMDaTao { get; set; }
    }
}
