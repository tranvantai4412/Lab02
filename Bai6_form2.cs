using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Lab02
{
    public partial class Bai6_form2 : Form
    {
        public Bai6_form2()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        string imagePath = "";
        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (open.ShowDialog() == DialogResult.OK)
            {
                imagePath = open.FileName;
                picAnh.Image = Image.FromFile(imagePath);
                picAnh.SizeMode = PictureBoxSizeMode.Zoom;
                picAnh.Refresh();

            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string tenMon = txtTenMon.Text.Trim();
            string nguoiCap = txtNguoiCap.Text.Trim();

            if (tenMon == "" || nguoiCap == "" || imagePath == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin và chọn ảnh!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Dùng lại đường dẫn DB từ Program.cs
                using (SqliteConnection conn = new SqliteConnection(Program.ConnectionString))
                {
                    conn.Open();

                    // Tìm IDNCC từ bảng NguoiDung theo tên người cấp
                    string getIDNCC = "SELECT IDNCC FROM NguoiDung WHERE HoVaTen = @ten";
                    int idNCC = -1;
                    using (SqliteCommand cmd = new SqliteCommand(getIDNCC, conn))
                    {
                        cmd.Parameters.AddWithValue("@ten", nguoiCap);
                        var result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            idNCC = Convert.ToInt32(result);
                        }
                        else
                        {
                            // Nếu chưa có người cấp thì thêm mới
                            string insertNguoi = "INSERT INTO NguoiDung (HoVaTen, QuyenHan) VALUES (@ten, 'User'); SELECT last_insert_rowid();";
                            using (SqliteCommand insertCmd = new SqliteCommand(insertNguoi, conn))
                            {
                                insertCmd.Parameters.AddWithValue("@ten", nguoiCap);
                                idNCC = Convert.ToInt32(insertCmd.ExecuteScalar());
                            }
                        }
                    }

                    // Chép ảnh vào thư mục Images để quản lý dễ hơn
                    string imagesDir = Path.Combine(Application.StartupPath, "Images");
                    if (!Directory.Exists(imagesDir))
                        Directory.CreateDirectory(imagesDir);

                    string fileName = Path.GetFileName(imagePath);
                    string destPath = Path.Combine(imagesDir, fileName);
                    File.Copy(imagePath, destPath, true); // Ghi đè nếu trùng tên

                    // Thêm món ăn
                    string query = "INSERT INTO MonAn (TenMonAn, HinhAnh, IDNCC) VALUES (@ten, @anh, @idncc)";
                    using (SqliteCommand cmd = new SqliteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ten", tenMon);
                        cmd.Parameters.AddWithValue("@anh", $"Images/{fileName}");
                        cmd.Parameters.AddWithValue("@idncc", idNCC);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Thêm món ăn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
    

