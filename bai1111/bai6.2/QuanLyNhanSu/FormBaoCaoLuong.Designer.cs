namespace QuanLyNhanSu
{
    partial class FormBaoCaoLuong
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            gbHeader = new GroupBox();
            lblThangNam = new Label();
            dtpThangNam = new DateTimePicker();
            btnTinhLuong = new Button();
            btnChotLuong = new Button();
            dgvBangLuong = new DataGridView();
            lblTongQuyLuong = new Label();
            gbHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBangLuong).BeginInit();
            SuspendLayout();
            // 
            // gbHeader
            // 
            gbHeader.Controls.Add(lblThangNam);
            gbHeader.Controls.Add(dtpThangNam);
            gbHeader.Controls.Add(btnTinhLuong);
            gbHeader.Controls.Add(btnChotLuong);
            gbHeader.Location = new Point(12, 12);
            gbHeader.Name = "gbHeader";
            gbHeader.Size = new Size(760, 65);
            gbHeader.TabIndex = 0;
            gbHeader.TabStop = false;
            gbHeader.Text = "Tính & Chốt Lương Chi Tiết (MySqlTransaction)";
            // 
            // lblThangNam
            // 
            lblThangNam.Location = new Point(15, 28);
            lblThangNam.Name = "lblThangNam";
            lblThangNam.Size = new Size(100, 20);
            lblThangNam.TabIndex = 0;
            lblThangNam.Text = "Chọn Tháng/Năm:";
            // 
            // dtpThangNam
            // 
            dtpThangNam.CustomFormat = "MM/yyyy";
            dtpThangNam.Format = DateTimePickerFormat.Custom;
            dtpThangNam.Location = new Point(120, 25);
            dtpThangNam.Name = "dtpThangNam";
            dtpThangNam.Size = new Size(120, 23);
            dtpThangNam.TabIndex = 1;
            // 
            // btnTinhLuong
            // 
            btnTinhLuong.Location = new Point(260, 23);
            btnTinhLuong.Name = "btnTinhLuong";
            btnTinhLuong.Size = new Size(150, 27);
            btnTinhLuong.TabIndex = 2;
            btnTinhLuong.Text = "Tính lương dự kiến";
            btnTinhLuong.Click += btnTinhLuong_Click;
            // 
            // btnChotLuong
            // 
            btnChotLuong.BackColor = Color.White;
            btnChotLuong.Location = new Point(580, 20);
            btnChotLuong.Name = "btnChotLuong";
            btnChotLuong.Size = new Size(165, 33);
            btnChotLuong.TabIndex = 3;
            btnChotLuong.Text = "CHỐT LƯƠNG THÁNG";
            btnChotLuong.UseVisualStyleBackColor = false;
            btnChotLuong.Click += btnChotLuong_Click;
            // 
            // dgvBangLuong
            // 
            dgvBangLuong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBangLuong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBangLuong.Location = new Point(12, 85);
            dgvBangLuong.Name = "dgvBangLuong";
            dgvBangLuong.ReadOnly = true;
            dgvBangLuong.Size = new Size(760, 430);
            dgvBangLuong.TabIndex = 1;
            // 
            // lblTongQuyLuong
            // 
            lblTongQuyLuong.AutoSize = true;
            lblTongQuyLuong.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTongQuyLuong.ForeColor = Color.Red;
            lblTongQuyLuong.Location = new Point(12, 528);
            lblTongQuyLuong.Name = "lblTongQuyLuong";
            lblTongQuyLuong.Size = new Size(174, 20);
            lblTongQuyLuong.TabIndex = 0;
            lblTongQuyLuong.Text = "Tổng quỹ lương: 0 VNĐ";
            // 
            // FormBaoCaoLuong
            // 
            ClientSize = new Size(784, 561);
            Controls.Add(lblTongQuyLuong);
            Controls.Add(dgvBangLuong);
            Controls.Add(gbHeader);
            Name = "FormBaoCaoLuong";
            StartPosition = FormStartPosition.CenterParent;
            Text = "BÁO CÁO & CHỐT LƯƠNG NHÂN VIÊN";
            Load += FormBaoCaoLuong_Load;
            gbHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBangLuong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox gbHeader;
        private System.Windows.Forms.Label lblThangNam;
        private System.Windows.Forms.DateTimePicker dtpThangNam;
        private System.Windows.Forms.Button btnTinhLuong;
        private System.Windows.Forms.Button btnChotLuong;
        private System.Windows.Forms.DataGridView dgvBangLuong;
        private System.Windows.Forms.Label lblTongQuyLuong;
    }
}
