using System.Collections.Generic;
using QLThuVien.Web.DAO;
using QLThuVien.Web.DTO;

namespace QLThuVien.Web.BUS
{
    public class MuonSachBUS
    {
        private readonly MuonSachDAO dao;
        private readonly YeuCauMuonStore store;

        public MuonSachBUS(MuonSachDAO dao, YeuCauMuonStore store)
        {
            this.dao = dao;
            this.store = store;
        }

        public List<YeuCauMuonWeb> LayDanhSachYeuCau() => store.LayTatCa();

        public (bool ok, string message) GuiYeuCau(string maDG, string maDauSach, string ghiChu)
        {
            if (string.IsNullOrWhiteSpace(maDG) || string.IsNullOrWhiteSpace(maDauSach))
                return (false, "Vui lòng chọn Độc giả và Đầu sách muốn mượn.");

            string? tenDG = dao.LayTenDocGia(maDG);
            if (tenDG == null)
                return (false, "Độc giả không tồn tại.");

            var (found, tenSach, slConLai) = dao.LayThongTinDauSach(maDauSach);
            if (!found)
                return (false, "Đầu sách không tồn tại.");
            if (slConLai <= 0)
                return (false, $"Đầu sách '{tenSach}' hiện đã hết sách trên kệ.");

            YeuCauMuonWeb yc = store.Them(maDG, tenDG, maDauSach, tenSach, ghiChu);
            return (true, $"Đã gửi yêu cầu đặt mượn {yc.MaYeuCau} thành công! Vui lòng chờ Thủ thư (Admin) duyệt.");
        }

        public (bool ok, string message) DuyetYeuCau(string maYeuCau, string maNV)
        {
            YeuCauMuonWeb? yc = store.LayTheoMa(maYeuCau);
            if (yc == null) return (false, "Không tìm thấy yêu cầu mượn.");
            if (yc.TrangThai != "Chờ duyệt") return (false, $"Yêu cầu này đang ở trạng thái '{yc.TrangThai}'.");
            if (string.IsNullOrWhiteSpace(maNV)) return (false, "Vui lòng chọn Nhân viên duyệt.");

            var (ok, maPM, maSach, message) = dao.DuyetVaTaoPhieuMuon(yc, maNV);
            if (!ok) return (false, message);

            yc.TrangThai = "Đã duyệt";
            yc.MaPMDaTao = maPM;
            return (true, $"Đã duyệt yêu cầu {yc.MaYeuCau}! Hệ thống đã tạo phiếu mượn '{maPM}' cho cuốn '{maSach}' và trừ tồn kho.");
        }

        public (bool ok, string message) TuChoiYeuCau(string maYeuCau)
        {
            YeuCauMuonWeb? yc = store.LayTheoMa(maYeuCau);
            if (yc == null) return (false, "Không tìm thấy yêu cầu.");
            if (yc.TrangThai != "Chờ duyệt") return (false, "Chỉ có thể từ chối yêu cầu đang chờ duyệt.");
            yc.TrangThai = "Đã từ chối";
            return (true, $"Đã từ chối yêu cầu {maYeuCau}.");
        }
    }
}
