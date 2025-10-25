using System;
using System.IO;
using System.Windows.Forms;

namespace Lab02
{
    public partial class Bai1 : Form
    {
        public Bai1()
        {
            InitializeComponent();
        }

        private void btnDoc_Click(object sender, EventArgs e)
        {
           
            string filePath = "input1.txt";

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Không tìm thấy file input1.txt!",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Đọc toàn bộ nội dung file
                StreamReader sr = new StreamReader(filePath);
                
                    txtHienThi.Text = sr.ReadToEnd();
                

                MessageBox.Show("Đọc file thành công!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc file: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGhi_Click(object sender, EventArgs e)
        {
           
            string filePath = "output1.txt";

            string content = txtHienThi.Text;
            if (string.IsNullOrEmpty(content))
            {
                MessageBox.Show("Nội dung trống, vui lòng đọc file hoặc nhập nội dung!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Chuyển toàn bộ sang chữ in hoa
            string upperCaseContent = content.ToUpper();

            try
            {
                // Ghi vào file output1.txt
                StreamWriter sw = new StreamWriter(filePath);
                
                    sw.Write(upperCaseContent);

                MessageBox.Show("Đã ghi nội dung in hoa vào output1.txt thành công!",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                sw.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi ghi file: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
