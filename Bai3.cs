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
    public partial class Bai3 : Form
    {
        public Bai3()
        {
            InitializeComponent();
        }


        private void btnTinh_Click(object sender, EventArgs e)
        {
            string inputPath = "input3.txt";
            string outputPath = "output3.txt";
           //string outputPath = Path.Combine(Application.StartupPath, @"..\..\output3.txt");

            if (!File.Exists(inputPath))
            {
                MessageBox.Show("Không tìm thấy file input3.txt!");
                return;
            }

            string[] lines = File.ReadAllLines(inputPath);
            using (StreamWriter sw = new StreamWriter(outputPath))
            {
                foreach (string line in lines)
                {
                    double result = Evaluate(line);
                    sw.WriteLine($"{line} = {result}");
                }
            }

            txtHienThi.Text = File.ReadAllText(outputPath);
            MessageBox.Show("Đã tính xong và ghi vào output3.txt!");
        }

        private double Evaluate(string expr)
        {
            expr = expr.Replace(" ", ""); // loại bỏ toàn bộ khoảng trắng
            Stack<double> nums = new Stack<double>();
            Stack<char> ops = new Stack<char>();

            int i = 0;
            while (i < expr.Length)
            {
                if (char.IsDigit(expr[i]))
                {
                    double num = 0;
                    while (i < expr.Length && char.IsDigit(expr[i]))
                    {
                        num = num * 10 + (expr[i] - '0');
                        i++;
                    }
                    nums.Push(num);
                }
                else if (IsOperator(expr[i]))
                {
                    // tránh lỗi nếu stack rỗng
                    while (ops.Count > 0 && nums.Count >= 2 && Precedence(ops.Peek()) >= Precedence(expr[i]))
                    {
                        double b = nums.Pop();
                        double a = nums.Pop();
                        nums.Push(Apply(ops.Pop(), a, b));
                    }
                    ops.Push(expr[i]);
                    i++;
                }
                else
                {
                    // nếu gặp ký tự lạ, bỏ qua
                    i++;
                }
            }

            while (ops.Count > 0 && nums.Count >= 2)
            {
                double b = nums.Pop();
                double a = nums.Pop();
                nums.Push(Apply(ops.Pop(), a, b));
            }

            return nums.Count > 0 ? nums.Pop() : 0;
        }


        private bool IsOperator(char c) => c == '+' || c == '-' || c == '*' || c == '/';
        private int Precedence(char op) => (op == '+' || op == '-') ? 1 : 2;

        private double Apply(char op, double a, double b)
        {
            switch (op)
            {
                case '+': return a + b;
                case '-': return a - b;
                case '*': return a * b;
                case '/': return a / b;
                default: throw new Exception("Toán tử không hợp lệ");
            }
        }

        private void txtHienThi_TextChanged(object sender, EventArgs e)
        {

        }
    }

}
