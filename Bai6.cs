using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace Lab02
{
    public partial class Bai6 : Form
    {
        public Bai6()
        {
            InitializeComponent();
            LoadMonAn();
        }

        private void LoadMonAn()
        {
            lvMonAn.Items.Clear();

            using (var conn = new SqliteConnection(Program.ConnectionString))
            {
                conn.Open();
                string sql = "SELECT TenMonAn FROM MonAn;";
                var cmd = new SqliteCommand(sql, conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lvMonAn.Items.Add(reader["TenMonAn"].ToString());
                }

                reader.Close();
                conn.Close();
            }
        }

        private void BtnRandom_Click(object sender, EventArgs e)
        {
            using (var conn = new SqliteConnection(Program.ConnectionString))
            {
                conn.Open();

                string sql = @"
                    SELECT MonAn.TenMonAn, MonAn.HinhAnh, NguoiDung.HoVaTen 
                    FROM MonAn
                    INNER JOIN NguoiDung ON MonAn.IDNCC = NguoiDung.IDNCC
                    ORDER BY RANDOM() LIMIT 1;";

                var cmd = new SqliteCommand(sql, conn);
                var reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string tenMon = reader["TenMonAn"].ToString();
                    string hinhAnh = reader["HinhAnh"].ToString();
                    string nguoi = reader["HoVaTen"].ToString();

                    lblTenMon.Text = $"Món ăn: {tenMon}";
                    lblNguoiDongGop.Text = $"Người đóng góp: {nguoi}";

                    string imgPath = hinhAnh;
                    if (!Path.IsPathRooted(imgPath))
                        imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, hinhAnh);

                    if (File.Exists(imgPath))
                        picMonAn.Image = Image.FromFile(imgPath);
                    else
                        picMonAn.Image = null;
                }

                reader.Close();
                conn.Close();
            }
        }

        private void btnthemmon_Click(object sender, EventArgs e)
        { 
        
            Bai6_form2 form2 = new Bai6_form2();
            form2.ShowDialog();
        }
}
}
