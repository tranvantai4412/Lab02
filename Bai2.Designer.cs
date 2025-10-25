namespace Lab02
{
    partial class Bai2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtSize = new System.Windows.Forms.TextBox();
            this.txtURL = new System.Windows.Forms.TextBox();
            this.txtLinecount = new System.Windows.Forms.TextBox();
            this.txtWordcount = new System.Windows.Forms.TextBox();
            this.txtCharactercount = new System.Windows.Forms.TextBox();
            this.txtFilename = new System.Windows.Forms.TextBox();
            this.txtHienThi = new System.Windows.Forms.TextBox();
            this.btnRead = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(72, 107);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Size";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(72, 152);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "URL";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(62, 193);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Line count";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(62, 262);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(99, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Words count";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(38, 355);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(123, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Character count";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(69, 44);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 20);
            this.label6.TabIndex = 5;
            this.label6.Text = "FileName";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // txtSize
            // 
            this.txtSize.Location = new System.Drawing.Point(184, 90);
            this.txtSize.Multiline = true;
            this.txtSize.Name = "txtSize";
            this.txtSize.Size = new System.Drawing.Size(254, 37);
            this.txtSize.TabIndex = 6;
            this.txtSize.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtURL
            // 
            this.txtURL.Location = new System.Drawing.Point(184, 149);
            this.txtURL.Multiline = true;
            this.txtURL.Name = "txtURL";
            this.txtURL.Size = new System.Drawing.Size(254, 37);
            this.txtURL.TabIndex = 7;
            this.txtURL.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txtLinecount
            // 
            this.txtLinecount.Location = new System.Drawing.Point(184, 209);
            this.txtLinecount.Multiline = true;
            this.txtLinecount.Name = "txtLinecount";
            this.txtLinecount.Size = new System.Drawing.Size(254, 37);
            this.txtLinecount.TabIndex = 8;
            this.txtLinecount.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // txtWordcount
            // 
            this.txtWordcount.Location = new System.Drawing.Point(184, 274);
            this.txtWordcount.Multiline = true;
            this.txtWordcount.Name = "txtWordcount";
            this.txtWordcount.Size = new System.Drawing.Size(254, 37);
            this.txtWordcount.TabIndex = 9;
            this.txtWordcount.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // txtCharactercount
            // 
            this.txtCharactercount.Location = new System.Drawing.Point(184, 338);
            this.txtCharactercount.Multiline = true;
            this.txtCharactercount.Name = "txtCharactercount";
            this.txtCharactercount.Size = new System.Drawing.Size(254, 37);
            this.txtCharactercount.TabIndex = 10;
            this.txtCharactercount.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // txtFilename
            // 
            this.txtFilename.Location = new System.Drawing.Point(184, 27);
            this.txtFilename.Multiline = true;
            this.txtFilename.Name = "txtFilename";
            this.txtFilename.Size = new System.Drawing.Size(254, 37);
            this.txtFilename.TabIndex = 11;
            this.txtFilename.TextChanged += new System.EventHandler(this.textBox6_TextChanged);
            // 
            // txtHienThi
            // 
            this.txtHienThi.Location = new System.Drawing.Point(484, 27);
            this.txtHienThi.Multiline = true;
            this.txtHienThi.Name = "txtHienThi";
            this.txtHienThi.Size = new System.Drawing.Size(285, 334);
            this.txtHienThi.TabIndex = 12;
            this.txtHienThi.TextChanged += new System.EventHandler(this.textBox7_TextChanged);
            // 
            // btnRead
            // 
            this.btnRead.Location = new System.Drawing.Point(469, 370);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(131, 48);
            this.btnRead.TabIndex = 13;
            this.btnRead.Text = "Read from file";
            this.btnRead.UseVisualStyleBackColor = true;
            this.btnRead.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(634, 370);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(135, 45);
            this.btnExit.TabIndex = 14;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Bai2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnRead);
            this.Controls.Add(this.txtHienThi);
            this.Controls.Add(this.txtFilename);
            this.Controls.Add(this.txtCharactercount);
            this.Controls.Add(this.txtWordcount);
            this.Controls.Add(this.txtLinecount);
            this.Controls.Add(this.txtURL);
            this.Controls.Add(this.txtSize);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Bai2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bai2";
            this.Load += new System.EventHandler(this.Bai2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtSize;
        private System.Windows.Forms.TextBox txtURL;
        private System.Windows.Forms.TextBox txtLinecount;
        private System.Windows.Forms.TextBox txtWordcount;
        private System.Windows.Forms.TextBox txtCharactercount;
        private System.Windows.Forms.TextBox txtFilename;
        private System.Windows.Forms.TextBox txtHienThi;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Button btnExit;
    }
}