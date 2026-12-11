using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab02_04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBoxUuTien();
            KhoiTaoDuLieuMau();
            CapNhatSoLuongCot();
        }

        private void KhoiTaoComboBoxUuTien()
        {
            cboUuTien.Items.Clear();
            cboUuTien.Items.Add("Thấp");
            cboUuTien.Items.Add("Bình thường");
            cboUuTien.Items.Add("Cao");
            cboUuTien.SelectedIndex = 0;
        }

        private void KhoiTaoDuLieuMau()
        {
            ThemTheVaoCot(flpCanLam, new CongViec { TieuDe = "Thiết kế giao diện Kanban", UuTien = "Cao", TrangThai = "CanLam" });
            ThemTheVaoCot(flpCanLam, new CongViec { TieuDe = "Học C#", UuTien = "Bình thường", TrangThai = "CanLam" });
            ThemTheVaoCot(flpCanLam, new CongViec { TieuDe = "Học Python", UuTien = "Thấp", TrangThai = "CanLam" });

            ThemTheVaoCot(flpDangLam, new CongViec { TieuDe = "Code chức năng kéo-thả", UuTien = "Bình thường", TrangThai = "DangLam" });

            ThemTheVaoCot(flpHoanThanh, new CongViec { TieuDe = "Viết tài liệu hướng dẫn", UuTien = "Thấp", TrangThai = "HoanThanh" });
        }

        private Panel TaoTheCongViec(CongViec cv, int chieuRong)
        {
            Panel theCard = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(Math.Max(150, chieuRong), 66),
                Margin = new Padding(0, 0, 0, 8),
                Cursor = Cursors.SizeAll,
                Tag = cv
            };

            Label lblTieuDeThe = new Label
            {
                Text = cv.TieuDe,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 37, 41),
                Location = new Point(10, 10),
                Size = new Size(theCard.Width - 42, 22),
                AutoEllipsis = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Cursor = Cursors.SizeAll
            };

            Button btnXoaThe = new Button
            {
                Text = "×",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.Gray,
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(24, 24),
                Location = new Point(theCard.Width - 30, 6),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btnXoaThe.FlatAppearance.BorderSize = 0;
            btnXoaThe.Click += (s, e) =>
            {
                if (theCard.Parent is FlowLayoutPanel cotCha)
                {
                    cotCha.Controls.Remove(theCard);
                    theCard.Dispose();
                    CapNhatSoLuongCot();
                }
            };

            Label lblUuTienThe = new Label
            {
                Text = cv.UuTien,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = LayMauUuTien(cv.UuTien),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(10, 36),
                Size = new Size(88, 20),
                Cursor = Cursors.SizeAll
            };

            theCard.MouseDown += The_MouseDown;
            lblTieuDeThe.MouseDown += The_MouseDown;
            lblUuTienThe.MouseDown += The_MouseDown;

            theCard.Controls.Add(btnXoaThe);
            theCard.Controls.Add(lblTieuDeThe);
            theCard.Controls.Add(lblUuTienThe);

            return theCard;
        }

        private Color LayMauUuTien(string uuTien)
        {
            return uuTien switch
            {
                "Cao" => Color.FromArgb(217, 83, 79),
                "Bình thường" => Color.FromArgb(217, 155, 38),
                _ => Color.FromArgb(40, 167, 69)
            };
        }

        private void ThemTheVaoCot(FlowLayoutPanel cot, CongViec cv)
        {
            int chieuRongThe = cot.ClientSize.Width - cot.Padding.Left - cot.Padding.Right - 4;
            Panel theCard = TaoTheCongViec(cv, chieuRongThe);
            cot.Controls.Add(theCard);
        }

        private void CapNhatSoLuongCot()
        {
            lblHeaderCanLam.Text = $"Cần làm ({flpCanLam.Controls.Count})";
            lblHeaderDangLam.Text = $"Đang làm ({flpDangLam.Controls.Count})";
            lblHeaderHoanThanh.Text = $"Hoàn thành ({flpHoanThanh.Controls.Count})";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string tieuDe = txtTieuDe.Text.Trim();
            if (string.IsNullOrEmpty(tieuDe))
            {
                MessageBox.Show(
                    "Vui lòng nhập tiêu đề công việc!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtTieuDe.Focus();
                return;
            }

            string uuTien = cboUuTien.SelectedItem?.ToString() ?? "Thấp";
            CongViec congViecMoi = new CongViec
            {
                TieuDe = tieuDe,
                UuTien = uuTien,
                TrangThai = "CanLam"
            };

            ThemTheVaoCot(flpCanLam, congViecMoi);
            CapNhatSoLuongCot();

            txtTieuDe.Clear();
            txtTieuDe.Focus();
        }

        private void The_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            Panel? theCard = sender as Panel;
            if (theCard == null && sender is Control ctrl)
            {
                theCard = ctrl.Parent as Panel;
            }

            if (theCard != null)
            {
                theCard.DoDragDrop(theCard, DragDropEffects.Move);
            }
        }

        private void Cot_DragEnter(object? sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(typeof(Panel)))
            {
                e.Effect = DragDropEffects.Move;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void Cot_DragDrop(object? sender, DragEventArgs e)
        {
            if (sender is not FlowLayoutPanel cotDich || e.Data == null)
            {
                return;
            }

            if (e.Data.GetData(typeof(Panel)) is not Panel theCard)
            {
                return;
            }

            if (theCard.Parent != cotDich)
            {
                theCard.Parent?.Controls.Remove(theCard);
                cotDich.Controls.Add(theCard);

                int chieuRongThe = cotDich.ClientSize.Width - cotDich.Padding.Left - cotDich.Padding.Right - 4;
                theCard.Width = Math.Max(150, chieuRongThe);

                if (theCard.Tag is CongViec cv)
                {
                    if (cotDich == flpCanLam)
                    {
                        cv.TrangThai = "CanLam";
                    }
                    else if (cotDich == flpDangLam)
                    {
                        cv.TrangThai = "DangLam";
                    }
                    else if (cotDich == flpHoanThanh)
                    {
                        cv.TrangThai = "HoanThanh";
                    }
                }

                CapNhatSoLuongCot();
            }
        }

        private void Cot_SizeChanged(object? sender, EventArgs e)
        {
            if (sender is not FlowLayoutPanel cot)
            {
                return;
            }

            int chieuRongThe = Math.Max(150, cot.ClientSize.Width - cot.Padding.Left - cot.Padding.Right - 4);
            foreach (Control ctrl in cot.Controls)
            {
                if (ctrl is Panel theCard)
                {
                    theCard.Width = chieuRongThe;
                }
            }
        }
    }
}
