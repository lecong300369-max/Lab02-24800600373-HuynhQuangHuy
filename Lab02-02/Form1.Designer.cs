using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab02_02
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private GroupBox grpThongTin;
        private Label lblMaSV;
        private TextBox txtMaSV;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblGioiTinh;
        private RadioButton rdoNam;
        private RadioButton rdoNu;
        private Label lblDiemTB;
        private TextBox txtDiemTB;
        private Label lblKhoa;
        private ComboBox cboKhoa;

        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;

        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private DataGridView dgvSinhVien;
        private Label lblTongSo;
        private Label lblThongKeKhoa;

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
            grpThongTin = new GroupBox();
            cboKhoa = new ComboBox();
            lblKhoa = new Label();
            txtDiemTB = new TextBox();
            lblDiemTB = new Label();
            rdoNu = new RadioButton();
            rdoNam = new RadioButton();
            lblGioiTinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblNgaySinh = new Label();
            txtHoTen = new TextBox();
            lblHoTen = new Label();
            txtMaSV = new TextBox();
            lblMaSV = new Label();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            dgvSinhVien = new DataGridView();
            lblTongSo = new Label();
            lblThongKeKhoa = new Label();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();

            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.Controls.Add(cboKhoa);
            grpThongTin.Controls.Add(lblKhoa);
            grpThongTin.Controls.Add(txtDiemTB);
            grpThongTin.Controls.Add(lblDiemTB);
            grpThongTin.Controls.Add(rdoNu);
            grpThongTin.Controls.Add(rdoNam);
            grpThongTin.Controls.Add(lblGioiTinh);
            grpThongTin.Controls.Add(dtpNgaySinh);
            grpThongTin.Controls.Add(lblNgaySinh);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtMaSV);
            grpThongTin.Controls.Add(lblMaSV);
            grpThongTin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpThongTin.Location = new Point(20, 16);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(740, 165);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin sinh viên";

            lblMaSV.AutoSize = true;
            lblMaSV.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblMaSV.Location = new Point(20, 35);
            lblMaSV.Name = "lblMaSV";
            lblMaSV.Size = new Size(50, 17);
            lblMaSV.TabIndex = 0;
            lblMaSV.Text = "Mã SV:";

            txtMaSV.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtMaSV.Location = new Point(98, 32);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(140, 24);
            txtMaSV.TabIndex = 1;

            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblHoTen.Location = new Point(260, 35);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(68, 17);
            lblHoTen.TabIndex = 2;
            lblHoTen.Text = "Họ và tên:";

            txtHoTen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtHoTen.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtHoTen.Location = new Point(340, 32);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(375, 24);
            txtHoTen.TabIndex = 3;

            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblNgaySinh.Location = new Point(20, 77);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(68, 17);
            lblNgaySinh.TabIndex = 4;
            lblNgaySinh.Text = "Ngày sinh:";

            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(98, 74);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(140, 24);
            dtpNgaySinh.TabIndex = 5;

            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblGioiTinh.Location = new Point(260, 77);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(60, 17);
            lblGioiTinh.TabIndex = 6;
            lblGioiTinh.Text = "Giới tính:";

            rdoNam.AutoSize = true;
            rdoNam.Checked = true;
            rdoNam.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            rdoNam.Location = new Point(340, 75);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(54, 21);
            rdoNam.TabIndex = 7;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;

            rdoNu.AutoSize = true;
            rdoNu.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            rdoNu.Location = new Point(410, 75);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(44, 21);
            rdoNu.TabIndex = 8;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;

            lblDiemTB.AutoSize = true;
            lblDiemTB.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblDiemTB.Location = new Point(485, 77);
            lblDiemTB.Name = "lblDiemTB";
            lblDiemTB.Size = new Size(60, 17);
            lblDiemTB.TabIndex = 9;
            lblDiemTB.Text = "Điểm TB:";

            txtDiemTB.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDiemTB.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtDiemTB.Location = new Point(555, 74);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(160, 24);
            txtDiemTB.TabIndex = 10;

            lblKhoa.AutoSize = true;
            lblKhoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblKhoa.Location = new Point(20, 120);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(40, 17);
            lblKhoa.TabIndex = 11;
            lblKhoa.Text = "Khoa:";

            cboKhoa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Location = new Point(98, 117);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(270, 25);
            cboKhoa.TabIndex = 12;

            btnThem.BackColor = Color.FromArgb(25, 135, 84);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(20, 195);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(110, 36);
            btnThem.TabIndex = 1;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;

            btnSua.BackColor = Color.FromArgb(13, 110, 253);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(140, 195);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(115, 36);
            btnSua.TabIndex = 2;
            btnSua.Text = "✎ Cập nhật";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;

            btnXoa.BackColor = Color.FromArgb(220, 53, 69);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(265, 195);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(105, 36);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "✕ Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;

            btnLamMoi.BackColor = Color.FromArgb(108, 117, 125);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(380, 195);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 36);
            btnLamMoi.TabIndex = 4;
            btnLamMoi.Text = "↺ Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;

            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTimKiem.Location = new Point(20, 248);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(85, 17);
            lblTimKiem.TabIndex = 5;
            lblTimKiem.Text = "🔍 Tìm kiếm:";

            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtTimKiem.Location = new Point(112, 245);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(378, 24);
            txtTimKiem.TabIndex = 6;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;

            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.BackgroundColor = Color.White;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(20, 282);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(740, 220);
            dgvSinhVien.TabIndex = 7;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            dgvSinhVien.CellFormatting += dgvSinhVien_CellFormatting;

            lblTongSo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTongSo.AutoSize = true;
            lblTongSo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTongSo.ForeColor = Color.FromArgb(13, 110, 253);
            lblTongSo.Location = new Point(20, 514);
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(134, 17);
            lblTongSo.TabIndex = 8;
            lblTongSo.Text = "Tổng số sinh viên: 0";

            lblThongKeKhoa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblThongKeKhoa.AutoSize = true;
            lblThongKeKhoa.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblThongKeKhoa.ForeColor = Color.FromArgb(52, 58, 64);
            lblThongKeKhoa.Location = new Point(20, 536);
            lblThongKeKhoa.Name = "lblThongKeKhoa";
            lblThongKeKhoa.Size = new Size(110, 15);
            lblThongKeKhoa.TabIndex = 9;
            lblThongKeKhoa.Text = "Thống kê theo khoa:";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 565);
            Controls.Add(lblThongKeKhoa);
            Controls.Add(lblTongSo);
            Controls.Add(dgvSinhVien);
            Controls.Add(txtTimKiem);
            Controls.Add(lblTimKiem);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(grpThongTin);
            MinimumSize = new Size(720, 520);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Sinh Viên";
            Load += Form1_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
