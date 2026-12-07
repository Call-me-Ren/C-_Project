using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using QLThuVien.Web.DTO;

namespace QLThuVien.Web.DAO
{
    public class TheLoaiDAO
    {
        private readonly DbHelper db;

        public TheLoaiDAO(DbHelper db) => this.db = db;

        public List<TheLoaiWebModel> LayDanhSach(string? tuKhoa = null)
        {
            const string sql = @"SELECT MaTL, TenTL FROM TheLoai
                                 WHERE (@TuKhoa IS NULL OR @TuKhoa = ''
                                        OR MaTL LIKE '%' + @TuKhoa + '%'
                                        OR TenTL LIKE '%' + @TuKhoa + '%')
                                 ORDER BY MaTL ASC";

            return db.ExecuteReaderList(
                sql,
                r => new TheLoaiWebModel
                {
                    MaTL = r["MaTL"].ToString() ?? string.Empty,
                    TenTL = r["TenTL"].ToString() ?? string.Empty
                },
                new SqlParameter("@TuKhoa", SqlDbType.NVarChar, 100) { Value = (object?)tuKhoa?.Trim() ?? DBNull.Value }
            );
        }

        public bool KiemTraTonTai(string maTL)
        {
            object? res = db.ExecuteScalar(
                "SELECT COUNT(1) FROM TheLoai WHERE MaTL = @MaTL",
                new SqlParameter("@MaTL", SqlDbType.VarChar, 20) { Value = maTL }
            );
            return Convert.ToInt32(res) > 0;
        }

        public int DemDauSachDangDung(string maTL)
        {
            object? res = db.ExecuteScalar(
                "SELECT COUNT(1) FROM DauSach WHERE MaTL = @MaTL",
                new SqlParameter("@MaTL", SqlDbType.VarChar, 20) { Value = maTL }
            );
            return Convert.ToInt32(res);
        }

        public int Them(TheLoaiWebModel tl)
        {
            return db.ExecuteNonQuery(
                "INSERT INTO TheLoai (MaTL, TenTL) VALUES (@MaTL, @TenTL)",
                new SqlParameter("@MaTL", SqlDbType.VarChar, 20) { Value = tl.MaTL.Trim() },
                new SqlParameter("@TenTL", SqlDbType.NVarChar, 100) { Value = tl.TenTL.Trim() }
            );
        }

        public int Sua(TheLoaiWebModel tl)
        {
            return db.ExecuteNonQuery(
                "UPDATE TheLoai SET TenTL = @TenTL WHERE MaTL = @MaTL",
                new SqlParameter("@MaTL", SqlDbType.VarChar, 20) { Value = tl.MaTL.Trim() },
                new SqlParameter("@TenTL", SqlDbType.NVarChar, 100) { Value = tl.TenTL.Trim() }
            );
        }

        public int Xoa(string maTL)
        {
            return db.ExecuteNonQuery(
                "DELETE FROM TheLoai WHERE MaTL = @MaTL",
                new SqlParameter("@MaTL", SqlDbType.VarChar, 20) { Value = maTL.Trim() }
            );
        }
    }
}
