using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

public static class dbhelper
{
    private static readonly string connString = @"Data Source=DESKTOP-IU534U3\SQLEXPRESS;Initial catalog-latihan1;Integrated Security= True; TrustServerCerificate=True";

    public static SqlConnection GetConnection()
    {
        SqlConnection conn = new SqlConnection(connString);
        try
        {
            conn.Open();
            return conn;
        }
        catch (Exception ex)
        {
            throw new Exception("Gagal koneksi ke database: " + ex.Message);
        }
    }
    public static DataTable ExecuteQuery(string query)
    {
        using (SqlConnection conn = GetConnection())
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
    public static int ExecuteNonQuery(string query)
    {
        using (SqlConnection conn = GetConnection())
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))

            {
                return cmd.ExecuteNonQuery();
            }

        }

    }
    public static object ExecuteScalar(string query)

    {
        using (SqlConnection conn = GetConnection())

        {
            using (SqlCommand cmd = new SqlCommand(query, conn))

            {
                return cmd.ExecuteScalar();

            }

        }

    }
}
