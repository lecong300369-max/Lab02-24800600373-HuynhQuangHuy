using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab02_04
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblTieuDe;
        private TextBox txtTieuDe;
        private Label lblUuTien;
        private ComboBox cboUuTien;
        private Button btnThem;
        private TableLayoutPanel tlpBangKanban;
        private Panel pnlCotCanLam;
        private Label lblHeaderCanLam;
        private FlowLayoutPanel flpCanLam;
        private Panel pnlCotDangLam;
        private Label lblHeaderDangLam;
        private FlowLayoutPanel flpDangLam;
        private Panel pnlCotHoanThanh;
        private Label lblHeaderHoanThanh;
        private FlowLayoutPanel flpHoanThanh;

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
            lblTieuDe = new Label();
            txtTieuDe = new TextBox();
            lblUuTien = new Label();
            cboUuTien = new ComboBox();
            btnThem = new Button();
            tlpBangKanban = new TableLayoutPanel();
            pnlCotCanLam = new Panel();
            flpCanLam = new FlowLayoutPanel();
            lblHeaderCanLam = new Label();
            pnlCotDangLam = new Panel();
            flpDangLam = new FlowLayoutPanel();
            lblHeaderDangLam = new Label();
            pnlCotHoanThanh = new Panel();
            flpHoanThanh = new FlowLayoutPanel();
            lblHeaderHoanThanh = new Label();
            tlpBangKanban.SuspendLayout();
            pnlCotCanLam.SuspendLayout();
            pnlCotDangLam.SuspendLayout();
            pnlCotHoanThanh.SuspendLayout();
            SuspendLayout();

            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblTieuDe.Location = new Point(20, 22);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(56, 17);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Tiêu đề:";

            txtTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTieuDe.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtTieuDe.Location = new Point(82, 19);
            txtTieuDe.Name = "txtTieuDe";
            txtTieuDe.Size = new Size(280, 24);
            txtTieuDe.TabIndex = 1;

            lblUuTien.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUuTien.AutoSize = true;
            lblUuTien.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            lblUuTien.Location = new Point(378, 22);
            lblUuTien.Name = "lblUuTien";
            lblUuTien.Size = new Size(56, 17);
            lblUuTien.TabIndex = 2;
            lblUuTien.Text = "Ưu tiên:";

            cboUuTien.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboUuTien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUuTien.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cboUuTien.FormattingEnabled = true;
            cboUuTien.Location = new Point(440, 18);
            cboUuTien.Name = "cboUuTien";
            cboUuTien.Size = new Size(155, 25);
            cboUuTien.TabIndex = 3;

            btnThem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThem.BackColor = Color.FromArgb(13, 110, 253);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(610, 15);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(150, 32);
            btnThem.TabIndex = 4;
            btnThem.Text = "+ Thêm công việc";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;

            tlpBangKanban.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tlpBangKanban.ColumnCount = 3;
            tlpBangKanban.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tlpBangKanban.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tlpBangKanban.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tlpBangKanban.Controls.Add(pnlCotCanLam, 0, 0);
            tlpBangKanban.Controls.Add(pnlCotDangLam, 1, 0);
            tlpBangKanban.Controls.Add(pnlCotHoanThanh, 2, 0);
            tlpBangKanban.Location = new Point(16, 60);
            tlpBangKanban.Name = "tlpBangKanban";
            tlpBangKanban.RowCount = 1;
            tlpBangKanban.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBangKanban.Size = new Size(748, 460);
            tlpBangKanban.TabIndex = 5;

            pnlCotCanLam.BackColor = Color.FromArgb(245, 246, 248);
            pnlCotCanLam.BorderStyle = BorderStyle.FixedSingle;
            pnlCotCanLam.Controls.Add(flpCanLam);
            pnlCotCanLam.Controls.Add(lblHeaderCanLam);
            pnlCotCanLam.Dock = DockStyle.Fill;
            pnlCotCanLam.Location = new Point(6, 6);
            pnlCotCanLam.Margin = new Padding(6);
            pnlCotCanLam.Name = "pnlCotCanLam";
            pnlCotCanLam.Size = new Size(237, 448);
            pnlCotCanLam.TabIndex = 0;

            lblHeaderCanLam.BackColor = Color.FromArgb(108, 117, 125);
            lblHeaderCanLam.Dock = DockStyle.Top;
            lblHeaderCanLam.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHeaderCanLam.ForeColor = Color.White;
            lblHeaderCanLam.Location = new Point(0, 0);
            lblHeaderCanLam.Name = "lblHeaderCanLam";
            lblHeaderCanLam.Size = new Size(235, 36);
            lblHeaderCanLam.TabIndex = 0;
            lblHeaderCanLam.Text = "Cần làm (0)";
            lblHeaderCanLam.TextAlign = ContentAlignment.MiddleCenter;

            flpCanLam.AllowDrop = true;
            flpCanLam.AutoScroll = true;
            flpCanLam.Dock = DockStyle.Fill;
            flpCanLam.FlowDirection = FlowDirection.TopDown;
            flpCanLam.Location = new Point(0, 36);
            flpCanLam.Name = "flpCanLam";
            flpCanLam.Padding = new Padding(8);
            flpCanLam.Size = new Size(235, 410);
            flpCanLam.TabIndex = 1;
            flpCanLam.WrapContents = false;
            flpCanLam.DragEnter += Cot_DragEnter;
            flpCanLam.DragDrop += Cot_DragDrop;
            flpCanLam.SizeChanged += Cot_SizeChanged;

            pnlCotDangLam.BackColor = Color.FromArgb(245, 246, 248);
            pnlCotDangLam.BorderStyle = BorderStyle.FixedSingle;
            pnlCotDangLam.Controls.Add(flpDangLam);
            pnlCotDangLam.Controls.Add(lblHeaderDangLam);
            pnlCotDangLam.Dock = DockStyle.Fill;
            pnlCotDangLam.Location = new Point(255, 6);
            pnlCotDangLam.Margin = new Padding(6);
            pnlCotDangLam.Name = "pnlCotDangLam";
            pnlCotDangLam.Size = new Size(237, 448);
            pnlCotDangLam.TabIndex = 1;

            lblHeaderDangLam.BackColor = Color.FromArgb(13, 110, 253);
            lblHeaderDangLam.Dock = DockStyle.Top;
            lblHeaderDangLam.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHeaderDangLam.ForeColor = Color.White;
            lblHeaderDangLam.Location = new Point(0, 0);
            lblHeaderDangLam.Name = "lblHeaderDangLam";
            lblHeaderDangLam.Size = new Size(235, 36);
            lblHeaderDangLam.TabIndex = 0;
            lblHeaderDangLam.Text = "Đang làm (0)";
            lblHeaderDangLam.TextAlign = ContentAlignment.MiddleCenter;

            flpDangLam.AllowDrop = true;
            flpDangLam.AutoScroll = true;
            flpDangLam.Dock = DockStyle.Fill;
            flpDangLam.FlowDirection = FlowDirection.TopDown;
            flpDangLam.Location = new Point(0, 36);
            flpDangLam.Name = "flpDangLam";
            flpDangLam.Padding = new Padding(8);
            flpDangLam.Size = new Size(235, 410);
            flpDangLam.TabIndex = 1;
            flpDangLam.WrapContents = false;
            flpDangLam.DragEnter += Cot_DragEnter;
            flpDangLam.DragDrop += Cot_DragDrop;
            flpDangLam.SizeChanged += Cot_SizeChanged;

            pnlCotHoanThanh.BackColor = Color.FromArgb(245, 246, 248);
            pnlCotHoanThanh.BorderStyle = BorderStyle.FixedSingle;
            pnlCotHoanThanh.Controls.Add(flpHoanThanh);
            pnlCotHoanThanh.Controls.Add(lblHeaderHoanThanh);
            pnlCotHoanThanh.Dock = DockStyle.Fill;
            pnlCotHoanThanh.Location = new Point(504, 6);
            pnlCotHoanThanh.Margin = new Padding(6);
            pnlCotHoanThanh.Name = "pnlCotHoanThanh";
            pnlCotHoanThanh.Size = new Size(238, 448);
            pnlCotHoanThanh.TabIndex = 2;

            lblHeaderHoanThanh.BackColor = Color.FromArgb(25, 135, 84);
            lblHeaderHoanThanh.Dock = DockStyle.Top;
            lblHeaderHoanThanh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHeaderHoanThanh.ForeColor = Color.White;
            lblHeaderHoanThanh.Location = new Point(0, 0);
            lblHeaderHoanThanh.Name = "lblHeaderHoanThanh";
            lblHeaderHoanThanh.Size = new Size(236, 36);
            lblHeaderHoanThanh.TabIndex = 0;
            lblHeaderHoanThanh.Text = "Hoàn thành (0)";
            lblHeaderHoanThanh.TextAlign = ContentAlignment.MiddleCenter;

            flpHoanThanh.AllowDrop = true;
            flpHoanThanh.AutoScroll = true;
            flpHoanThanh.Dock = DockStyle.Fill;
            flpHoanThanh.FlowDirection = FlowDirection.TopDown;
            flpHoanThanh.Location = new Point(0, 36);
            flpHoanThanh.Name = "flpHoanThanh";
            flpHoanThanh.Padding = new Padding(8);
            flpHoanThanh.Size = new Size(236, 410);
            flpHoanThanh.TabIndex = 1;
            flpHoanThanh.WrapContents = false;
            flpHoanThanh.DragEnter += Cot_DragEnter;
            flpHoanThanh.DragDrop += Cot_DragDrop;
            flpHoanThanh.SizeChanged += Cot_SizeChanged;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(780, 535);
            Controls.Add(tlpBangKanban);
            Controls.Add(btnThem);
            Controls.Add(cboUuTien);
            Controls.Add(lblUuTien);
            Controls.Add(txtTieuDe);
            Controls.Add(lblTieuDe);
            MinimumSize = new Size(680, 440);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bảng Công Việc Kanban";
            Load += Form1_Load;
            tlpBangKanban.ResumeLayout(false);
            pnlCotCanLam.ResumeLayout(false);
            pnlCotDangLam.ResumeLayout(false);
            pnlCotHoanThanh.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
