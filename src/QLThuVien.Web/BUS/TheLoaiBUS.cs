using System.Collections.Generic;
using QLThuVien.Web.DAO;
using QLThuVien.Web.DTO;

namespace QLThuVien.Web.BUS
{
    public class TheLoaiBUS
    {
        private readonly TheLoaiDAO dao;

        public TheLoaiBUS(TheLoaiDAO dao) => this.dao = dao;

        public List<TheLoaiWebModel> LayDanhSach(string? tuKhoa = null) => dao.LayDanhSach(tuKhoa);

        public (bool ok, string message) Them(TheLoaiWebModel tl)
        {
            if (string.IsNullOrWhiteSpace(tl.MaTL) || string.IsNullOrWhiteSpace(tl.TenTL))
                return (false, "Vui lòng nhập đầy đủ Mã thể loại và Tên thể loại.");

            string ma = tl.MaTL.Trim();
            if (dao.KiemTraTonTai(ma))
                return (false, $"Mã thể loại '{ma}' đã tồn tại!");

            dao.Them(tl);
            return (true, $"Đã thêm thể loại '{ma} - {tl.TenTL.Trim()}' thành công.");
        }

        public (bool ok, string message) Sua(TheLoaiWebModel tl)
        {
            if (string.IsNullOrWhiteSpace(tl.MaTL) || string.IsNullOrWhiteSpace(tl.TenTL))
                return (false, "Mã thể loại và Tên thể loại không được để trống.");

            return dao.Sua(tl) > 0
                ? (true, "Cập nhật thể loại thành công.")
                : (false, "Không tìm thấy thể loại cần sửa.");
        }

        public (bool ok, string message) Xoa(string maTL)
        {
            if (string.IsNullOrWhiteSpace(maTL))
                return (false, "Chưa chọn thể loại cần xóa.");

            int count = dao.DemDauSachDangDung(maTL.Trim());
            if (count > 0)
                return (false, $"Không thể xóa vì đang có {count} đầu sách thuộc thể loại '{maTL}'.");

            return dao.Xoa(maTL) > 0
                ? (true, $"Đã xóa thể loại '{maTL}'.")
                : (false, "Không tìm thấy thể loại cần xóa.");
        }
    }
}
