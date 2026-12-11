namespace Lab02_01
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            lblKetQua = new Label();
            label4 = new Label();
            txtSo1 = new TextBox();
            txtSo2 = new TextBox();
            btnCong = new Button();
            btnNhan = new Button();
            btnTru = new Button();
            btnChia = new Button();
            btnXoaLichSu = new Button();
            lstLichSu = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(55, 38);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 0;
            label1.Text = "Số thứ 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 88);
            label2.Name = "label2";
            label2.Size = new Size(50, 15);
            label2.TabIndex = 0;
            label2.Text = "Số thứ 2";
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Location = new Point(55, 256);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(46, 15);
            lblKetQua.TabIndex = 0;
            lblKetQua.Text = "kết quả";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(55, 311);
            label4.Name = "label4";
            label4.Size = new Size(92, 15);
            label4.TabIndex = 0;
            label4.Text = "lịch sử tính toán";
            // 
            // txtSo1
            // 
            txtSo1.Location = new Point(139, 39);
            txtSo1.Name = "txtSo1";
            txtSo1.Size = new Size(330, 23);
            txtSo1.TabIndex = 1;
            txtSo1.TextChanged += textBox1_TextChanged;
            // 
            // txtSo2
            // 
            txtSo2.Location = new Point(139, 85);
            txtSo2.Name = "txtSo2";
            txtSo2.Size = new Size(330, 23);
            txtSo2.TabIndex = 1;
            txtSo2.TextChanged += textBox1_TextChanged;
            // 
            // btnCong
            // 
            btnCong.Location = new Point(55, 138);
            btnCong.Name = "btnCong";
            btnCong.Size = new Size(65, 65);
            btnCong.TabIndex = 2;
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = true;
            btnCong.Click += btnPhepTinh_Click;
            // 
            // btnNhan
            // 
            btnNhan.Location = new Point(305, 138);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(65, 65);
            btnNhan.TabIndex = 2;
            btnNhan.Text = "x";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnPhepTinh_Click;
            // 
            // btnTru
            // 
            btnTru.Location = new Point(172, 138);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(65, 65);
            btnTru.TabIndex = 2;
            btnTru.Text = "-";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnPhepTinh_Click;
            // 
            // btnChia
            // 
            btnChia.Location = new Point(422, 138);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(65, 65);
            btnChia.TabIndex = 2;
            btnChia.Text = "/";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnPhepTinh_Click;
            // 
            // btnXoaLichSu
            // 
            btnXoaLichSu.Location = new Point(456, 248);
            btnXoaLichSu.Name = "btnXoaLichSu";
            btnXoaLichSu.Size = new Size(75, 30);
            btnXoaLichSu.TabIndex = 3;
            btnXoaLichSu.Text = "Xóa lịch sử";
            btnXoaLichSu.UseVisualStyleBackColor = true;
            btnXoaLichSu.Click += btnXoaLichSu_Click;
            // 
            // lstLichSu
            // 
            lstLichSu.FormattingEnabled = true;
            lstLichSu.Location = new Point(55, 344);
            lstLichSu.Name = "lstLichSu";
            lstLichSu.Size = new Size(432, 94);
            lstLichSu.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 450);
            Controls.Add(lstLichSu);
            Controls.Add(btnXoaLichSu);
            Controls.Add(btnTru);
            Controls.Add(btnChia);
            Controls.Add(btnNhan);
            Controls.Add(btnCong);
            Controls.Add(txtSo2);
            Controls.Add(txtSo1);
            Controls.Add(label4);
            Controls.Add(lblKetQua);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private void btnChia_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label lblKetQua;
        private Label label4;
        private TextBox txtSo1;
        private TextBox txtSo2;
        private Button btnCong;
        private Button btnNhan;
        private Button btnTru;
        private Button btnChia;
        private Button btnXoaLichSu;
        private ListBox lstLichSu;
    }
}
