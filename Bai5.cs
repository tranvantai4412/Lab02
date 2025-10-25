using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab02
{
    public partial class Bai5 : Form
    {
        public Bai5()
        {
            InitializeComponent();
            progressBar1.Visible = false;
            DocFileInput();
            cboPhim.SelectedIndexChanged += cboPhim_SelectedIndexChanged;
            
        }

        Dictionary<string, (int giaChuan, List<int> phong)> dsPhim = new Dictionary<string, (int, List<int>)>();
            Dictionary<string, int> doanhThuPhim = new Dictionary<string, int>();
            Dictionary<string, int> veBanPhim = new Dictionary<string, int>();
            Dictionary<int, HashSet<string>> gheDaBan = new Dictionary<int, HashSet<string>>();

        int processed = 0;
        private void DocFileInput()
        {
            cboPhim.Items.Clear();
            string[] lines = File.ReadAllLines("input5.txt");
            for (int i = 0; i < lines.Length; i += 3)
            {
                string tenPhim = lines[i];
                int gia = int.Parse(lines[i + 1]);
                List<int> phong = lines[i + 2].Split(',').Select(int.Parse).ToList();
                dsPhim[tenPhim] = (gia, phong);
                doanhThuPhim[tenPhim] = 0;
                veBanPhim[tenPhim] = 0;
            }

           // int processed = 0;
            int total = dsPhim.Count;

            foreach (var phim in dsPhim.Keys)
            {
                cboPhim.Items.Add(phim);
                processed++; // tăng biến đếm mỗi lần thêm phim
                progressBar1.Value = processed * 100 / total; // cập nhật tiến trình
            }

            gheDaBan[1] = new HashSet<string>();
            gheDaBan[2] = new HashSet<string>();
            gheDaBan[3] = new HashSet<string>();
        }



        private int TinhGiaVe(string ghe, int giaChuan)
            {
                if (ghe == "A1" || ghe == "A5" || ghe == "C1" || ghe == "C5")
                    return giaChuan / 4;
                else if (ghe == "B2" || ghe == "B3" || ghe == "B4")
                    return giaChuan * 2;
                else
                    return giaChuan;
            }

            private void btnMua_Click_1(object sender, EventArgs e)
            {
                string tenKhach = txtHoTen.Text.Trim();
                if (string.IsNullOrEmpty(tenKhach))
                {
                    MessageBox.Show("Vui lòng nhập họ tên!");
                    return;
                }

                if (cboPhim.SelectedIndex == -1 || cboPhong.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng chọn phim và phòng chiếu!");
                    return;
                }

                string phim = cboPhim.SelectedItem.ToString();
                int phong = int.Parse(cboPhong.SelectedItem.ToString().Split(' ')[1]);
                int giaChuan = dsPhim[phim].giaChuan;

                List<string> gheChon = new List<string>();
                foreach (var g in clbGhe.CheckedItems)
                    gheChon.Add(g.ToString());

                if (gheChon.Count == 0)
                {
                    MessageBox.Show("Chưa chọn ghế!");
                    return;
                }

                int tongTien = 0;
                foreach (var g in gheChon)
                {
                    if (gheDaBan[phong].Contains(g))
                    {
                        MessageBox.Show($"Ghế {g} đã bán!");
                        return;
                    }
                    gheDaBan[phong].Add(g);
                    tongTien += TinhGiaVe(g, giaChuan);
                }

                veBanPhim[phim] += gheChon.Count;
                doanhThuPhim[phim] += tongTien;

                txtKetQua.AppendText($"Khách hàng: {tenKhach}\r\nPhim: {phim}\r\nPhòng: {phong}\r\nGhế: {string.Join(", ", gheChon)}\r\nTiền: {tongTien:N0}đ\r\n---\r\n");
            }

            private void btnXuatFile_Click_1(object sender, EventArgs e)
            {
            progressBar1.Visible = true;
            string path = "output5.txt";
                int totalPhim = dsPhim.Count;
                int processed = 0;

                progressBar1.Value = 0;
                progressBar1.Maximum = totalPhim;

                var danhSach = new List<(string phim, int veBan, int veTon, double tiLe, int doanhThu)>();

                foreach (var kvp in dsPhim)
                {
                    string phim = kvp.Key;
                    int tongGhe = kvp.Value.phong.Count * 15;
                    int daBan = veBanPhim[phim];
                    int ton = tongGhe - daBan;
                    double tile = tongGhe == 0 ? 0 : (daBan * 100.0 / tongGhe);
                    int doanhThu = doanhThuPhim[phim];

                    danhSach.Add((phim, daBan, ton, tile, doanhThu));
                }

                var xepHang = danhSach.OrderByDescending(x => x.doanhThu).ToList();

                using (StreamWriter sw = new StreamWriter(path))
                {
                    int rank = 1;
                    foreach (var item in xepHang)
                    {
                        sw.WriteLine($"{item.phim} | Vé bán: {item.veBan} | Vé tồn: {item.veTon} | Tỷ lệ: {item.tiLe:F2}% | Doanh thu: {item.doanhThu:N0}đ | Hạng: {rank}");
                        rank++;
                        processed++;
                        progressBar1.Value = processed;
                        Application.DoEvents();
                        System.Threading.Thread.Sleep(300); // mô phỏng quá trình xử lý
                    }
                }
            progressBar1.Visible = false;
            MessageBox.Show("Xuất file output5.txt thành công!");
            }
        private void progressBar1_Click(object sender, EventArgs e)
        {
            progressBar1.Value = 0;
            progressBar1.Maximum = dsPhim.Count;
            progressBar1.Value = processed;
            Application.DoEvents(); // cập nhật giao diện

        }

        private void clbGhe_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void TaoDanhSachGhe()
        {
            clbGhe.Items.Clear();
            string[] hang = { "A", "B", "C" };
            foreach (string h in hang)
            {
                for (int i = 1; i <= 5; i++)
                {
                    clbGhe.Items.Add(h + i);
                }
            }
        }

        private void cboPhim_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Lấy phim được chọn
            string phim = cboPhim.SelectedItem.ToString();
            cboPhong.Items.Clear();

            // Lấy danh sách phòng chiếu của phim
            foreach (int p in dsPhim[phim].phong)
            {
                cboPhong.Items.Add("Phòng " + p);
            }

           
            TaoDanhSachGhe();
        }

        
    }
    }




