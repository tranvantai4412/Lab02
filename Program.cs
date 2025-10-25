using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Windows.Forms;

namespace Lab02
{
    internal static class Program
    {
        // Database path
        public static string DbPath = "homnayan.db";
        public static string ConnectionString = $"Data Source={DbPath}";

        [STAThread]
        static void Main()
        {
            try
            {
                CreateDatabaseAndTables();
                InsertSampleData();

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new Dashboard());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo ứng dụng: {ex.Message}\n\nChi tiết: {ex}");
            }
        }

        static void CreateDatabaseAndTables()
        {
            try
            {
                using (var conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();
                    Console.WriteLine("Kết nối SQLite thành công!");

                    string sqlNguoiDung = @"
                        CREATE TABLE IF NOT EXISTS NguoiDung(
                            IDNCC INTEGER PRIMARY KEY AUTOINCREMENT,
                            HoVaTen TEXT,
                            QuyenHan TEXT
                        );";

                    string sqlMonAn = @"
                        CREATE TABLE IF NOT EXISTS MonAn(
                            IDMA INTEGER PRIMARY KEY AUTOINCREMENT,
                            TenMonAn TEXT,
                            HinhAnh TEXT,
                            IDNCC INTEGER,
                            FOREIGN KEY(IDNCC) REFERENCES NguoiDung(IDNCC)
                        );";

                    using (var cmd = new SqliteCommand(sqlNguoiDung, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new SqliteCommand(sqlMonAn, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tạo cơ sở dữ liệu hoặc bảng: {ex.Message}\n\nChi tiết: {ex}");
            }
        }

        static void InsertSampleData()
        {
            try
            {
                using (var conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();

                    string checkData = "SELECT COUNT(*) FROM NguoiDung;";
                    using (var cmd = new SqliteCommand(checkData, conn))
                    {
                        long count = (long)cmd.ExecuteScalar();

                        if (count == 0)
                        {
                            string insertNguoiDung = @"
                                INSERT INTO NguoiDung (HoVaTen, QuyenHan) VALUES
                                ('Nguyen Van A', 'User'),
                                ('Tran Thi B', 'User'),
                                ('Le Van C', 'Admin');";
                            using (var insertCmd = new SqliteCommand(insertNguoiDung, conn))
                            {
                                insertCmd.ExecuteNonQuery();
                            }

                            string insertMonAn = @"
                                INSERT INTO MonAn (TenMonAn, HinhAnh, IDNCC) VALUES
                                ('Cơm tấm', 'Images/comtam.jpg', 1),
                                ('Bún bò Huế', 'Images/bunbohue.jpg', 2),
                                ('Phở bò', 'Images/pho.jpg', 3),
                                ('Mì xào hải sản', 'Images/mixao.jpg', 1);";
                            using (var insertCmd = new SqliteCommand(insertMonAn, conn))
                            {
                                insertCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chèn dữ liệu mẫu: {ex.Message}\n\nChi tiết: {ex}");
            }
        }
    }
}