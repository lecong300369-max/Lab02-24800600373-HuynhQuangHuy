using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab02_03
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblPhim;
        private ComboBox cboPhim;
        private Label lblManHinh;
        private Panel panelSoDoGhe;
        private Panel pnlMauTrong;
        private Label lblChuThichTrong;
        private Panel pnlMauDangChon;
        private Label lblChuThichDangChon;
        private Panel pnlMauDaBan;
        private Label lblChuThichDaBan;
        private Label lblTieuDeGhe;
        private Label lblGheDaChon;
        private Label lblTieuDeTongTien;
        private Label lblTongTien;
        private Button btnXacNhan;
        private Button btnHuyChon;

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
            lblPhim = new Label();
            cboPhim = new ComboBox();
            lblManHinh = new Label();
            panelSoDoGhe = new Panel();
            pnlMauTrong = new Panel();
            lblChuThichTrong = new Label();
            pnlMauDangChon = new Panel();
            lblChuThichDangChon = new Label();
            pnlMauDaBan = new Panel();
            lblChuThichDaBan = new Label();
            lblTieuDeGhe = new Label();
            lblGheDaChon = new Label();
            lblTieuDeTongTien = new Label();
            lblTongTien = new Label();
            btnXacNhan = new Button();
            btnHuyChon = new Button();
            SuspendLayout();

            lblPhim.AutoSize = true;
            lblPhim.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPhim.Location = new Point(24, 22);
            lblPhim.Name = "lblPhim";
            lblPhim.Size = new Size(44, 17);
            lblPhim.TabIndex = 0;
            lblPhim.Text = "Phim:";

            cboPhim.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhim.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cboPhim.FormattingEnabled = true;
            cboPhim.Location = new Point(78, 18);
            cboPhim.Name = "cboPhim";
            cboPhim.Size = new Size(340, 25);
            cboPhim.TabIndex = 1;
            cboPhim.SelectedIndexChanged += cboPhim_SelectedIndexChanged;

            lblManHinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblManHinh.ForeColor = Color.Gray;
            lblManHinh.Location = new Point(24, 58);
            lblManHinh.Name = "lblManHinh";
            lblManHinh.Size = new Size(410, 22);
            lblManHinh.TabIndex = 2;
            lblManHinh.Text = "MÀN HÌNH";
            lblManHinh.TextAlign = ContentAlignment.MiddleCenter;

            panelSoDoGhe.Location = new Point(24, 86);
            panelSoDoGhe.Name = "panelSoDoGhe";
            panelSoDoGhe.Size = new Size(416, 224);
            panelSoDoGhe.TabIndex = 3;

            pnlMauTrong.BackColor = Color.White;
            pnlMauTrong.BorderStyle = BorderStyle.FixedSingle;
            pnlMauTrong.Location = new Point(24, 330);
            pnlMauTrong.Name = "pnlMauTrong";
            pnlMauTrong.Size = new Size(18, 18);
            pnlMauTrong.TabIndex = 4;

            lblChuThichTrong.AutoSize = true;
            lblChuThichTrong.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblChuThichTrong.Location = new Point(48, 331);
            lblChuThichTrong.Name = "lblChuThichTrong";
            lblChuThichTrong.Size = new Size(40, 15);
            lblChuThichTrong.TabIndex = 5;
            lblChuThichTrong.Text = "Trống";

            pnlMauDangChon.BackColor = Color.Gold;
            pnlMauDangChon.BorderStyle = BorderStyle.FixedSingle;
            pnlMauDangChon.Location = new Point(125, 330);
            pnlMauDangChon.Name = "pnlMauDangChon";
            pnlMauDangChon.Size = new Size(18, 18);
            pnlMauDangChon.TabIndex = 6;

            lblChuThichDangChon.AutoSize = true;
            lblChuThichDangChon.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblChuThichDangChon.Location = new Point(149, 331);
            lblChuThichDangChon.Name = "lblChuThichDangChon";
            lblChuThichDangChon.Size = new Size(65, 15);
            lblChuThichDangChon.TabIndex = 7;
            lblChuThichDangChon.Text = "Đang chọn";

            pnlMauDaBan.BackColor = Color.IndianRed;
            pnlMauDaBan.BorderStyle = BorderStyle.FixedSingle;
            pnlMauDaBan.Location = new Point(245, 330);
            pnlMauDaBan.Name = "pnlMauDaBan";
            pnlMauDaBan.Size = new Size(18, 18);
            pnlMauDaBan.TabIndex = 8;

            lblChuThichDaBan.AutoSize = true;
            lblChuThichDaBan.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblChuThichDaBan.Location = new Point(269, 331);
            lblChuThichDaBan.Name = "lblChuThichDaBan";
            lblChuThichDaBan.Size = new Size(46, 15);
            lblChuThichDaBan.TabIndex = 9;
            lblChuThichDaBan.Text = "Đã bán";

            lblTieuDeGhe.AutoSize = true;
            lblTieuDeGhe.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTieuDeGhe.Location = new Point(470, 86);
            lblTieuDeGhe.Name = "lblTieuDeGhe";
            lblTieuDeGhe.Size = new Size(92, 17);
            lblTieuDeGhe.TabIndex = 10;
            lblTieuDeGhe.Text = "Ghế đã chọn:";

            lblGheDaChon.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblGheDaChon.Location = new Point(470, 110);
            lblGheDaChon.Name = "lblGheDaChon";
            lblGheDaChon.Size = new Size(210, 48);
            lblGheDaChon.TabIndex = 11;
            lblGheDaChon.Text = "(chưa chọn ghế nào)";

            lblTieuDeTongTien.AutoSize = true;
            lblTieuDeTongTien.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTieuDeTongTien.Location = new Point(470, 176);
            lblTieuDeTongTien.Name = "lblTieuDeTongTien";
            lblTieuDeTongTien.Size = new Size(73, 17);
            lblTieuDeTongTien.TabIndex = 12;
            lblTieuDeTongTien.Text = "Tổng tiền:";

            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.Crimson;
            lblTongTien.Location = new Point(468, 200);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(44, 30);
            lblTongTien.TabIndex = 13;
            lblTongTien.Text = "0đ";

            btnXacNhan.BackColor = Color.FromArgb(25, 135, 84);
            btnXacNhan.Cursor = Cursors.Hand;
            btnXacNhan.FlatAppearance.BorderSize = 0;
            btnXacNhan.FlatStyle = FlatStyle.Flat;
            btnXacNhan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXacNhan.ForeColor = Color.White;
            btnXacNhan.Location = new Point(470, 260);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(200, 38);
            btnXacNhan.TabIndex = 14;
            btnXacNhan.Text = "Xác nhận đặt vé";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;

            btnHuyChon.BackColor = Color.FromArgb(108, 117, 125);
            btnHuyChon.Cursor = Cursors.Hand;
            btnHuyChon.FlatAppearance.BorderSize = 0;
            btnHuyChon.FlatStyle = FlatStyle.Flat;
            btnHuyChon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnHuyChon.ForeColor = Color.White;
            btnHuyChon.Location = new Point(470, 306);
            btnHuyChon.Name = "btnHuyChon";
            btnHuyChon.Size = new Size(200, 38);
            btnHuyChon.TabIndex = 15;
            btnHuyChon.Text = "Hủy chọn ghế";
            btnHuyChon.UseVisualStyleBackColor = false;
            btnHuyChon.Click += btnHuyChon_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 375);
            Controls.Add(btnHuyChon);
            Controls.Add(btnXacNhan);
            Controls.Add(lblTongTien);
            Controls.Add(lblTieuDeTongTien);
            Controls.Add(lblGheDaChon);
            Controls.Add(lblTieuDeGhe);
            Controls.Add(lblChuThichDaBan);
            Controls.Add(pnlMauDaBan);
            Controls.Add(lblChuThichDangChon);
            Controls.Add(pnlMauDangChon);
            Controls.Add(lblChuThichTrong);
            Controls.Add(pnlMauTrong);
            Controls.Add(panelSoDoGhe);
            Controls.Add(lblManHinh);
            Controls.Add(cboPhim);
            Controls.Add(lblPhim);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đặt Vé Xem Phim";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
