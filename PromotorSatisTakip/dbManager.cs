using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Data;

namespace PromotorSatisTakip
{
    class dbManager
    {

        public void CreateTable()
        {
            string dbPath = Application.StartupPath + "\\PromotorSatisTakip.db";
            string connStr = $"Data Source={dbPath};Version=3;";

            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
                using (var con = new SQLiteConnection(connStr))
                {
                    con.Open();
                    string sql = @"CREATE TABLE IF NOT EXISTS Satislar (
                               Id INTEGER PRIMARY KEY AUTOINCREMENT,
                               Marka TEXT,
                               Model TEXT,
                               Kategori TEXT,
                               Adet INTEGER,
                               Tarih TEXT
                           );";
                    SQLiteCommand cmd = new SQLiteCommand(sql, con);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void InsertSatis(string marka, string model, string kategori, int adet, string tarih)
        {

            marka = marka.ToUpper().Replace(" ", "");
            model = model.ToUpper().Replace(" ", "");
            kategori = kategori.ToUpper().Replace(" ", "");

            string dbPath = Application.StartupPath + "\\PromotorSatisTakip.db";
            string connStr = $"Data Source={dbPath};Version=3;";

            using (var con = new SQLiteConnection(connStr))
            {
                con.Open();
                string query = "INSERT INTO Satislar (Marka, Model, Kategori, Adet, Tarih) VALUES (@marka, @model, @kategori, @adet, @tarih)";
                using (var cmd = new SQLiteCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@marka", marka);
                    cmd.Parameters.AddWithValue("@model", model);
                    cmd.Parameters.AddWithValue("@kategori", kategori);
                    cmd.Parameters.AddWithValue("@adet", adet);
                    cmd.Parameters.AddWithValue("@tarih", tarih);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Satış Kaydedildi");
                }
            }
        }

        public DataTable GetSatislarByDate(string tarih)
        {
            string dbPath = Application.StartupPath + "\\PromotorSatisTakip.db";
            string connStr = $"Data Source={dbPath};Version=3;";

            using (var con = new SQLiteConnection(connStr))
            {
                con.Open();
                string query = "SELECT * FROM Satislar WHERE Tarih = @tarih";
                using (var cmd = new SQLiteCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@tarih", tarih);
                    SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public void GetFilteredSales(string markaBtn,string kategoriBtn, string tarihBtn, DataGridView datagrid)
        {

            string dbPath = Application.StartupPath + "\\PromotorSatisTakip.db";
            string connStr = $"Data Source={dbPath};Version=3;";

            string marka = markaBtn.Trim();

            string kategori = kategoriBtn.Trim();
            
            string tarih = tarihBtn.Trim();

            string query = "SELECT * FROM Satislar WHERE 1=1"; // 1=1, kolay ekleme için

            if (!string.IsNullOrEmpty(marka))
                query += " AND Marka = @marka";

            if (!string.IsNullOrEmpty(kategori))
                query += " AND Kategori = @kategori";

            if (!string.IsNullOrEmpty(tarih))
                query += " AND Tarih = @tarih";

            using (var con = new SQLiteConnection(connStr))
            {
                con.Open();
                using (var cmd = new SQLiteCommand(query, con))
                {
                    if (!string.IsNullOrEmpty(marka))
                        cmd.Parameters.AddWithValue("@marka", marka);

                    if (!string.IsNullOrEmpty(kategori))
                        cmd.Parameters.AddWithValue("@kategori", kategori);

                    if (!string.IsNullOrEmpty(tarih))
                        cmd.Parameters.AddWithValue("@tarih", tarih);

                    SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    datagrid.DataSource = dt;
                }
            }

        }
        public void DeleteSale(int id)
        {
            string dbPath = Application.StartupPath + "\\PromotorSatisTakip.db";
            string connStr = $"Data Source={dbPath};Version=3;";

            using (var con = new SQLiteConnection(connStr))
            {
                con.Open();
                string query = "DELETE FROM Satislar WHERE Id = @id";
                using (var cmd = new SQLiteCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ClearSales()
        {
            string dbPath = Application.StartupPath + "\\PromotorSatisTakip.db";
            string connStr = $"Data Source={dbPath};Version=3;";

            using (var con = new SQLiteConnection(connStr))
            {
                con.Open();
                string query = "DELETE FROM Satislar"; // Tüm satırları siler
                using (var cmd = new SQLiteCommand(query, con))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }



    }
}

