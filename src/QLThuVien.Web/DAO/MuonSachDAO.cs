using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using QLThuVien.Web.DTO;

namespace QLThuVien.Web.DAO
{
    public class YeuCauMuonStore
    {
        private readonly ConcurrentDictionary<string, YeuCauMuonWeb> items = new(StringComparer.OrdinalIgnoreCase);
        private int counter = 0;

        public List<YeuCauMuonWeb> LayTatCa() => items.Values.OrderByDescending(x => x.NgayYeuCau).ToList();

        public YeuCauMuonWeb Them(string maDG, string tenDG, string maDauSach, string tenSach, string ghiChu)
        {
            int stt = System.Threading.Interlocked.Increment(ref counter);
            string maYC = $"YC{stt:D3}";
            YeuCauMuonWeb item = new()
            {
                MaYeuCau = maYC,
                MaDocGia = maDG,
                TenDocGia = tenDG,
                MaDauSach = maDauSach,
                TenSach = tenSach,
                NgayYeuCau = DateTime.Now,
                GhiChu = ghiChu ?? string.Empty,
                TrangThai = "Chờ duyệt"
            };
            items[maYC] = item;
            return item;
        }

        public YeuCauMuonWeb? LayTheoMa(string maYeuCau)
        {
            items.TryGetValue(maYeuCau, out var item);
            return item;
        }
    }

    public class MuonSachDAO
    {
        private readonly DbHelper db;

        public MuonSachDAO(DbHelper db) => this.db = db;

        public string? LayTenDocGia(string maDG)
        {
            object? val = db.ExecuteScalar(
                "SELECT CONCAT(ISNULL(HoLot + N' ', N''), TenDG) FROM DocGia WHERE MaDG = @MaDG",
                new SqlParameter("@MaDG", SqlDbType.VarChar, 20) { Value = maDG }
            );
            return val?.ToString();
        }

        public (bool found, string tenSach, int slConLai) LayThongTinDauSach(string maDauSach)
        {
            var info = db.ExecuteReaderSingle(
                "SELECT TenSach, SLConLai FROM DauSach WHERE MaDauSach = @MaDS",
                r => (r["TenSach"].ToString() ?? maDauSach, Convert.ToInt32(r["SLConLai"])),
                new SqlParameter("@MaDS", SqlDbType.VarChar, 20) { Value = maDauSach }
            );
            return info == default ? (false, maDauSach, 0) : (true, info.Item1, info.Item2);
        }

        public (bool ok, string maPM, string maSach, string message) DuyetVaTaoPhieuMuon(YeuCauMuonWeb yc, string maNV)
        {
            using SqlConnection conn = db.OpenConnection();
            using SqlTransaction trans = conn.BeginTransaction();
            try
            {
                int soNgayMuon = 7;
                using (SqlCommand cmdTS = new("SELECT GiaTri FROM ThamSo WHERE MaTS = 'SO_NGAY_MUON_TOI_DA'", conn, trans))
                {
                    object? val = cmdTS.ExecuteScalar();
                    if (val != null && int.TryParse(val.ToString(), out int parsed) && parsed > 0)
                        soNgayMuon = parsed;
                }

                string? maSachSanSang = null;
                using (SqlCommand cmdSach = new(@"SELECT TOP 1 MaSach FROM Sach
                                                   WHERE MaDauSach = @MaDS AND TrangThai = 0 AND ISNULL(TinhTrang, N'') <> N'Mất'
                                                   ORDER BY MaSach", conn, trans))
                {
                    cmdSach.Parameters.Add(new SqlParameter("@MaDS", SqlDbType.VarChar, 20) { Value = yc.MaDauSach });
                    maSachSanSang = cmdSach.ExecuteScalar()?.ToString();
                }

                if (string.IsNullOrEmpty(maSachSanSang))
                {
                    trans.Rollback();
                    return (false, string.Empty, string.Empty, $"Hiện không còn cuốn sách vật lý nào sẵn sàng cho đầu sách '{yc.TenSach}'.");
                }

                string maPM = "PM01";
                using (SqlCommand cmdMax = new("SELECT MaPM FROM PhieuMuon", conn, trans))
                using (SqlDataReader r = cmdMax.ExecuteReader())
                {
                    int max = 0;
                    while (r.Read())
                    {
                        string raw = r["MaPM"].ToString() ?? string.Empty;
                        if (raw.StartsWith("PM", StringComparison.OrdinalIgnoreCase) && int.TryParse(raw.Substring(2), out int n) && n > max)
                            max = n;
                    }
                    maPM = $"PM{(max + 1):D2}";
                }

                DateTime ngayMuon = DateTime.Today;
                DateTime hanTra = ngayMuon.AddDays(soNgayMuon);

                using (SqlCommand insPM = new(@"INSERT INTO PhieuMuon (MaPM, MaDocGia, MaNV, NgayMuon, HanTra)
                                                VALUES (@MaPM, @MaDG, @MaNV, @NgayMuon, @HanTra)", conn, trans))
                {
                    insPM.Parameters.Add(new SqlParameter("@MaPM", SqlDbType.VarChar, 20) { Value = maPM });
                    insPM.Parameters.Add(new SqlParameter("@MaDG", SqlDbType.VarChar, 20) { Value = yc.MaDocGia });
                    insPM.Parameters.Add(new SqlParameter("@MaNV", SqlDbType.VarChar, 20) { Value = maNV });
                    insPM.Parameters.Add(new SqlParameter("@NgayMuon", SqlDbType.Date) { Value = ngayMuon });
                    insPM.Parameters.Add(new SqlParameter("@HanTra", SqlDbType.Date) { Value = hanTra });
                    insPM.ExecuteNonQuery();
                }

                using (SqlCommand insCT = new(@"INSERT INTO ChiTietPhieuMuon (MaPhieuMuon, MaSach, TinhTrang, NgayThucTra)
                                                VALUES (@MaPM, @MaSach, N'Đang mượn', NULL)", conn, trans))
                {
                    insCT.Parameters.Add(new SqlParameter("@MaPM", SqlDbType.VarChar, 20) { Value = maPM });
                    insCT.Parameters.Add(new SqlParameter("@MaSach", SqlDbType.VarChar, 20) { Value = maSachSanSang });
                    insCT.ExecuteNonQuery();
                }

                using (SqlCommand updSach = new("UPDATE Sach SET TrangThai = 1 WHERE MaSach = @MaSach", conn, trans))
                {
                    updSach.Parameters.Add(new SqlParameter("@MaSach", SqlDbType.VarChar, 20) { Value = maSachSanSang });
                    updSach.ExecuteNonQuery();
                }

                using (SqlCommand updDS = new(@"UPDATE DauSach
                                                SET SLChoMuon = SLChoMuon + 1,
                                                    SLConLai = CASE WHEN SLConLai > 0 THEN SLConLai - 1 ELSE 0 END
                                                WHERE MaDauSach = @MaDS", conn, trans))
                {
                    updDS.Parameters.Add(new SqlParameter("@MaDS", SqlDbType.VarChar, 20) { Value = yc.MaDauSach });
                    updDS.ExecuteNonQuery();
                }

                trans.Commit();
                return (true, maPM, maSachSanSang, string.Empty);
            }
            catch (Exception ex)
            {
                trans.Rollback();
                return (false, string.Empty, string.Empty, "Lỗi khi duyệt yêu cầu: " + ex.Message);
            }
        }
    }
}
