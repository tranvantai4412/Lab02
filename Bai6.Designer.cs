using System.Drawing;
using System.Windows.Forms;

namespace Lab02
{
    partial class Bai6
    {
        private System.ComponentModel.IContainer components = null;
        private ListView lvMonAn;
        private Button btnRandom;
        private PictureBox picMonAn;
        private Label lblTenMon;
        private Label lblNguoiDongGop;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lvMonAn = new System.Windows.Forms.ListView();
            this.btnRandom = new System.Windows.Forms.Button();
            this.picMonAn = new System.Windows.Forms.PictureBox();
            this.lblTenMon = new System.Windows.Forms.Label();
            this.lblNguoiDongGop = new System.Windows.Forms.Label();
            this.btnthemmon = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picMonAn)).BeginInit();
            this.SuspendLayout();
            // 
            // lvMonAn
            // 
            this.lvMonAn.BackColor = System.Drawing.Color.Olive;
            this.lvMonAn.HideSelection = false;
            this.lvMonAn.Location = new System.Drawing.Point(20, 20);
            this.lvMonAn.Name = "lvMonAn";
            this.lvMonAn.Size = new System.Drawing.Size(250, 400);
            this.lvMonAn.TabIndex = 0;
            this.lvMonAn.UseCompatibleStateImageBehavior = false;
            this.lvMonAn.View = System.Windows.Forms.View.List;
            // 
            // btnRandom
            // 
            this.btnRandom.BackColor = System.Drawing.Color.Red;
            this.btnRandom.Location = new System.Drawing.Point(300, 315);
            this.btnRandom.Name = "btnRandom";
            this.btnRandom.Size = new System.Drawing.Size(150, 40);
            this.btnRandom.TabIndex = 1;
            this.btnRandom.Text = "🎲 Random Món Ăn";
            this.btnRandom.UseVisualStyleBackColor = false;
            this.btnRandom.Click += new System.EventHandler(this.BtnRandom_Click);
            // 
            // picMonAn
            // 
            this.picMonAn.BackColor = System.Drawing.Color.White;
            this.picMonAn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picMonAn.Location = new System.Drawing.Point(300, 20);
            this.picMonAn.Name = "picMonAn";
            this.picMonAn.Size = new System.Drawing.Size(350, 250);
            this.picMonAn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picMonAn.TabIndex = 2;
            this.picMonAn.TabStop = false;
            // 
            // lblTenMon
            // 
            this.lblTenMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblTenMon.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTenMon.Location = new System.Drawing.Point(295, 366);
            this.lblTenMon.Name = "lblTenMon";
            this.lblTenMon.Size = new System.Drawing.Size(350, 44);
            this.lblTenMon.TabIndex = 3;
            // 
            // lblNguoiDongGop
            // 
            this.lblNguoiDongGop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.lblNguoiDongGop.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNguoiDongGop.Location = new System.Drawing.Point(295, 420);
            this.lblNguoiDongGop.Name = "lblNguoiDongGop";
            this.lblNguoiDongGop.Size = new System.Drawing.Size(350, 44);
            this.lblNguoiDongGop.TabIndex = 4;
            // 
            // btnthemmon
            // 
            this.btnthemmon.BackColor = System.Drawing.Color.Red;
            this.btnthemmon.Location = new System.Drawing.Point(522, 315);
            this.btnthemmon.Name = "btnthemmon";
            this.btnthemmon.Size = new System.Drawing.Size(128, 40);
            this.btnthemmon.TabIndex = 5;
            this.btnthemmon.Text = "Thêm món";
            this.btnthemmon.UseVisualStyleBackColor = false;
            this.btnthemmon.Click += new System.EventHandler(this.btnthemmon_Click);
            // 
            // Bai6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(700, 500);
            this.Controls.Add(this.btnthemmon);
            this.Controls.Add(this.lvMonAn);
            this.Controls.Add(this.btnRandom);
            this.Controls.Add(this.picMonAn);
            this.Controls.Add(this.lblTenMon);
            this.Controls.Add(this.lblNguoiDongGop);
            this.Name = "Bai6";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hôm nay ăn gì?";
            ((System.ComponentModel.ISupportInitialize)(this.picMonAn)).EndInit();
            this.ResumeLayout(false);

        }

        private Button btnthemmon;
    }
}
