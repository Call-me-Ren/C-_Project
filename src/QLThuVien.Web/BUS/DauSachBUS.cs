using System;
using System.Collections.Generic;
using QLThuVien.Web.DAO;
using QLThuVien.Web.DTO;

namespace QLThuVien.Web.BUS
{
    public class DauSachBUS
    {
        private readonly DauSachDAO dao;

        public DauSachBUS(DauSachDAO dao) => this.dao = dao;

        public List<DauSachTraCuu> TraCuu(string? tuKhoa = null) => dao.TraCuu(tuKhoa);

        public List<LookupItemWeb> LayDanhMuc(string loai) => dao.LayDanhMuc(loai);

        public DauSachEditModel? LayTheoMa(string maDauSach) => dao.LayTheoMa(maDauSach);

        public (bool ok, string message) Them(DauSachEditModel ds)
        {
            if (string.IsNullOrWhiteSpace(ds.MaDauSach) || string.IsNullOrWhiteSpace(ds.TenSach))
                return (false, "Mã đầu sách và Tên sách không được để trống.");
            if (ds.DonGia < 0)
                return (false, "Đơn giá không được âm.");
            if (ds.NamXB.HasValue && (ds.NamXB.Value < 1900 || ds.NamXB.Value > DateTime.Now.Year))
                return (false, $"Năm xuất bản phải từ 1900 đến {DateTime.Now.Year}.");

            string ma = ds.MaDauSach.Trim();
            if (dao.KiemTraTonTai(ma))
                return (false, $"Mã đầu sách '{ma}' đã tồn tại!");

            dao.Them(ds);
            return (true, $"Đã thêm đầu sách '{ma}' thành công.");
        }

        public (bool ok, string message) Sua(DauSachEditModel ds)
        {
            if (string.IsNullOrWhiteSpace(ds.MaDauSach) || string.IsNullOrWhiteSpace(ds.TenSach))
                return (false, "Tên sách không được để trống.");
            if (ds.DonGia < 0)
                return (false, "Đơn giá không được âm.");

            return dao.Sua(ds) > 0
                ? (true, $"Đã cập nhật đầu sách '{ds.MaDauSach}'.")
                : (false, "Không tìm thấy đầu sách cần sửa.");
        }

        public (bool ok, string message) Xoa(string maDauSach)
        {
            int? slChoMuon = dao.LaySLChoMuon(maDauSach);
            if (slChoMuon == null)
                return (false, "Không tìm thấy đầu sách.");
            if (slChoMuon > 0)
                return (false, "Không thể xóa đầu sách đang có sách được cho mượn.");

            return dao.XoaCoTransaction(maDauSach);
        }
    }
}
