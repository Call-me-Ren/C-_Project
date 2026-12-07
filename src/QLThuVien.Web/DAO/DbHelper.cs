using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace QLThuVien.Web.DAO
{
    /// <summary>
    /// Helper tái sử dụng kết nối và thực thi ADO.NET cho toàn bộ tầng DAO.
    /// </summary>
    public class DbHelper
    {
        private const string DefaultFallbackConnectionString =
            @"Server=localhost,1434;Database=QLThuVien;User Id=sa;Password=987654321SSaa;TrustServerCertificate=True;";

        private readonly string connectionString;

        public DbHelper(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? configuration["ConnectionStrings:DefaultConnection"]
                ?? DefaultFallbackConnectionString;
        }

        public SqlConnection OpenConnection()
        {
            SqlConnection conn = new(connectionString);
            conn.Open();
            return conn;
        }

        public object? ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using SqlConnection conn = OpenConnection();
            using SqlCommand cmd = new(sql, conn);
            if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteScalar();
        }

        public int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using SqlConnection conn = OpenConnection();
            using SqlCommand cmd = new(sql, conn);
            if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteNonQuery();
        }

        public List<T> ExecuteReaderList<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] parameters)
        {
            List<T> list = new();
            using SqlConnection conn = OpenConnection();
            using SqlCommand cmd = new(sql, conn);
            if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(map(reader));
            }
            return list;
        }

        public T? ExecuteReaderSingle<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] parameters)
        {
            using SqlConnection conn = OpenConnection();
            using SqlCommand cmd = new(sql, conn);
            if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
            using SqlDataReader reader = cmd.ExecuteReader();
            return reader.Read() ? map(reader) : default;
        }
    }
}
