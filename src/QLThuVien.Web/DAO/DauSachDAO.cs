using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using QLThuVien.Web.DTO;

namespace QLThuVien.Web.DAO
{
    public class DauSachDAO
    {
        private readonly DbHelper db;

        public DauSachDAO(DbHelper db) => this.db = db;

        public List<DauSachTraCuu> TraCuu(string? tuKhoa = null)
        {
            const string sql = @"
                SELECT ds.MaDauSach, ds.TenSach,
                       ISNULL(tg.TenTG, N'Chưa rõ') AS TenTacGia,
                       ISNULL(tl.TenTL, N'Chưa rõ') AS TenTheLoai,
                       ISNULL(nxb.TenNXB, N'Chưa rõ') AS TenNXB,
                       ISNULL(ds.NamXB, 0) AS NamXB,
                       ds.SoLuong, ds.SLChoMuon, ds.SLConLai, ds.DonGia
                FROM DauSach ds
                LEFT JOIN TacGia tg ON ds.MaTG = tg.MaTG
                LEFT JOIN TheLoai tl ON ds.MaTL = tl.MaTL
                LEFT JOIN NhaXuatBan nxb ON ds.MaNXB = nxb.MaNXB
                WHERE (@TuKhoa IS NULL OR @TuKhoa = ''
                       OR ds.TenSach LIKE '%' + @TuKhoa + '%'
                       OR tg.TenTG LIKE '%' + @TuKhoa + '%'
                       OR tl.TenTL LIKE '%' + @TuKhoa + '%'
                       OR ds.MaDauSach LIKE '%' + @TuKhoa + '%')
                ORDER BY ds.TenSach ASC";

            return db.ExecuteReaderList(
                sql,
                r => new DauSachTraCuu
                {
                    MaDauSach = r["MaDauSach"].ToString() ?? string.Empty,
                    TenSach = r["TenSach"].ToString() ?? string.Empty,
                    TenTacGia = r["TenTacGia"].ToString() ?? string.Empty,
                    TenTheLoai = r["TenTheLoai"].ToString() ?? string.Empty,
                    TenNXB = r["TenNXB"].ToString() ?? string.Empty,
                    NamXB = r["NamXB"] != DBNull.Value ? Convert.ToInt32(r["NamXB"]) : 0,
                    SoLuong = r["SoLuong"] != DBNull.Value ? Convert.ToInt32(r["SoLuong"]) : 0,
                    SLChoMuon = r["SLChoMuon"] != DBNull.Value ? Convert.ToInt32(r["SLChoMuon"]) : 0,
                    SLConLai = r["SLConLai"] != DBNull.Value ? Convert.ToInt32(r["SLConLai"]) : 0,
                    DonGia = r["DonGia"] != DBNull.Value ? Convert.ToDecimal(r["DonGia"]) : 0
                },
                new SqlParameter("@TuKhoa", SqlDbType.NVarChar, 200) { Value = (object?)tuKhoa?.Trim() ?? DBNull.Value }
            );
        }

        public List<LookupItemWeb> LayDanhMuc(string loai)
        {
            string sql = loai switch
            {
                "TacGia" => "SELECT MaTG AS Ma, CONCAT(MaTG, N' - ', ISNULL(HoLot + N' ', N''), TenTG) AS Ten FROM TacGia ORDER BY MaTG",
                "TheLoai" => "SELECT MaTL AS Ma, CONCAT(MaTL, N' - ', TenTL) AS Ten FROM TheLoai ORDER BY MaTL",
                "NXB" => "SELECT MaNXB AS Ma, CONCAT(MaNXB, N' - ', TenNXB) AS Ten FROM NhaXuatBan ORDER BY MaNXB",
                "DocGia" => "SELECT MaDG AS Ma, CONCAT(MaDG, N' - ', ISNULL(HoLot + N' ', N''), TenDG) AS Ten FROM DocGia ORDER BY MaDG",
                "NhanVien" => "SELECT MaNV AS Ma, CONCAT(MaNV, N' - ', ISNULL(HoLot + N' ', N''), TenNV) AS Ten FROM NhanVien ORDER BY MaNV",
                _ => throw new ArgumentException("Loại danh mục không hợp lệ.")
            };

            return db.ExecuteReaderList(sql, r => new LookupItemWeb
            {
                Ma = r["Ma"].ToString() ?? string.Empty,
                Ten = r["Ten"].ToString() ?? string.Empty
            });
        }

        public DauSachEditModel? LayTheoMa(string maDauSach)
        {
            const string sql = "SELECT MaDauSach, TenSach, MaTG, MaTL, MaNXB, NamXB, DonGia FROM DauSach WHERE MaDauSach = @Ma";
            return db.ExecuteReaderSingle(
                sql,
                r => new DauSachEditModel
                {
                    MaDauSach = r["MaDauSach"].ToString() ?? string.Empty,
                    TenSach = r["TenSach"].ToString() ?? string.Empty,
                    MaTG = r["MaTG"].ToString() ?? string.Empty,
                    MaTL = r["MaTL"].ToString() ?? string.Empty,
                    MaNXB = r["MaNXB"].ToString() ?? string.Empty,
                    NamXB = r["NamXB"] == DBNull.Value ? null : Convert.ToInt32(r["NamXB"]),
                    DonGia = r["DonGia"] == DBNull.Value ? 0 : Convert.ToDecimal(r["DonGia"])
                },
                new SqlParameter("@Ma", SqlDbType.VarChar, 20) { Value = maDauSach }
            );
        }

        public bool KiemTraTonTai(string maDauSach)
        {
            object? res = db.ExecuteScalar(
                "SELECT COUNT(1) FROM DauSach WHERE MaDauSach = @Ma",
                new SqlParameter("@Ma", SqlDbType.VarChar, 20) { Value = maDauSach }
            );
            return Convert.ToInt32(res) > 0;
        }

        public int Them(DauSachEditModel ds)
        {
            const string sql = @"INSERT INTO DauSach (MaDauSach, MaNXB, MaTG, MaTL, TenSach, NamXB, SoLuong, SLChoMuon, SLConLai, DonGia)
                                 VALUES (@MaDauSach, @MaNXB, @MaTG, @MaTL, @TenSach, @NamXB, 0, 0, 0, @DonGia)";
            return db.ExecuteNonQuery(sql, BuildParams(ds));
        }

        public int Sua(DauSachEditModel ds)
        {
            const string sql = @"UPDATE DauSach
                                 SET TenSach = @TenSach, MaTG = @MaTG, MaTL = @MaTL, MaNXB = @MaNXB, NamXB = @NamXB, DonGia = @DonGia
                                 WHERE MaDauSach = @MaDauSach";
            return db.ExecuteNonQuery(sql, BuildParams(ds));
        }

        public int? LaySLChoMuon(string maDauSach)
        {
            object? val = db.ExecuteScalar(
                "SELECT SLChoMuon FROM DauSach WHERE MaDauSach = @Ma",
                new SqlParameter("@Ma", SqlDbType.VarChar, 20) { Value = maDauSach }
            );
            return val == null || val == DBNull.Value ? null : Convert.ToInt32(val);
        }

        public (bool ok, string message) XoaCoTransaction(string maDauSach)
        {
            using SqlConnection conn = db.OpenConnection();
            using SqlTransaction trans = conn.BeginTransaction();
            try
            {
                using (SqlCommand checkRef = new(@"SELECT COUNT(1) FROM Sach s
                                                   WHERE s.MaDauSach = @Ma AND (
                                                       EXISTS (SELECT 1 FROM ChiTietPhieuMuon ct WHERE ct.MaSach = s.MaSach)
                                                       OR EXISTS (SELECT 1 FROM ChiTietPhieuPhat cp WHERE cp.MaSach = s.MaSach))", conn, trans))
                {
                    checkRef.Parameters.Add(new SqlParameter("@Ma", SqlDbType.VarChar, 20) { Value = maDauSach });
                    if (Convert.ToInt32(checkRef.ExecuteScalar()) > 0)
                        return (false, "Đầu sách này đã phát sinh lịch sử mượn/phạt, không thể xóa.");
                }

                using (SqlCommand delSach = new("DELETE FROM Sach WHERE MaDauSach = @Ma", conn, trans))
                {
                    delSach.Parameters.Add(new SqlParameter("@Ma", SqlDbType.VarChar, 20) { Value = maDauSach });
                    delSach.ExecuteNonQuery();
                }

                using (SqlCommand delDS = new("DELETE FROM DauSach WHERE MaDauSach = @Ma", conn, trans))
                {
                    delDS.Parameters.Add(new SqlParameter("@Ma", SqlDbType.VarChar, 20) { Value = maDauSach });
                    delDS.ExecuteNonQuery();
                }

                trans.Commit();
                return (true, $"Đã xóa đầu sách '{maDauSach}'.");
            }
            catch (Exception ex)
            {
                trans.Rollback();
                return (false, "Không thể xóa đầu sách: " + ex.Message);
            }
        }

        private static SqlParameter[] BuildParams(DauSachEditModel ds) => new[]
        {
            new SqlParameter("@MaDauSach", SqlDbType.VarChar, 20) { Value = ds.MaDauSach.Trim() },
            new SqlParameter("@MaNXB", SqlDbType.VarChar, 20) { Value = ds.MaNXB },
            new SqlParameter("@MaTG", SqlDbType.VarChar, 20) { Value = ds.MaTG },
            new SqlParameter("@MaTL", SqlDbType.VarChar, 20) { Value = ds.MaTL },
            new SqlParameter("@TenSach", SqlDbType.NVarChar, 200) { Value = ds.TenSach.Trim() },
            new SqlParameter("@NamXB", SqlDbType.Int) { Value = (object?)ds.NamXB ?? DBNull.Value },
            new SqlParameter("@DonGia", SqlDbType.Decimal) { Value = ds.DonGia }
        };
    }
}
