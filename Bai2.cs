using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab02
{
    public partial class Bai2 : Form
    {
        public Bai2()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Bai2_Load(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            ofd.Title = "Chọn file cần đọc";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Mở file stream
                    FileStream fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read);
                    StreamReader sr = new StreamReader(fs, Encoding.UTF8);

                    // Đọc toàn bộ nội dung
                    string content = sr.ReadToEnd();
                    txtHienThi.Text = content;

                    // Lấy thông tin file
                    string tenFile = ofd.SafeFileName;         
                    string duongDan = fs.Name;              
                    long kichThuoc = fs.Length;              

                    // Thống kê
                    int soDong = content.Split('\n').Length;
                    int soKyTu = content.Length;
                    int soTu = content.Split(new char[] { ' ', '\n', '\r', '\t' },
                                            StringSplitOptions.RemoveEmptyEntries).Length;

                    // Hiển thị ra các TextBox
                    txtFilename.Text = tenFile;
                    txtURL.Text = duongDan;
                    txtSize.Text = kichThuoc + " bytes";
                    txtLinecount.Text = soDong.ToString();
                    txtWordcount.Text = soTu.ToString();
                    txtCharactercount.Text = soKyTu.ToString();

                    // Đóng file
                    sr.Close();
                    fs.Close();

                    MessageBox.Show("Đọc file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi đọc file: " + ex.Message);
                }
            }
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        
    }
}
