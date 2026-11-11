namespace QuanLyNhanSu
{
    partial class FormMain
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
            gbThongTin = new GroupBox();
            btnMoBaoCaoLuong = new Button();
            btnMoChamCong = new Button();
            btnReset = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblCCCD = new Label();
            txtCCCD = new TextBox();
            lblPhongBan = new Label();
            cboPhongBan = new ComboBox();
            lblLuongCoBan = new Label();
            txtLuongCoBan = new TextBox();
            lblHeSoLuong = new Label();
            txtHeSoLuong = new TextBox();
            gbTimKiem = new GroupBox();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblTimKiemPB = new Label();
            cboTimKiemPB = new ComboBox();
            btnTimKiem = new Button();
            dgvNhanVien = new DataGridView();
            gbThongTin.SuspendLayout();
            gbTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();
            // 
            // gbThongTin
            // 
            gbThongTin.Controls.Add(btnMoBaoCaoLuong);
            gbThongTin.Controls.Add(btnMoChamCong);
            gbThongTin.Controls.Add(btnReset);
            gbThongTin.Controls.Add(btnXoa);
            gbThongTin.Controls.Add(btnSua);
            gbThongTin.Controls.Add(btnThem);
            gbThongTin.Controls.Add(lblHoTen);
            gbThongTin.Controls.Add(txtHoTen);
            gbThongTin.Controls.Add(lblNgaySinh);
            gbThongTin.Controls.Add(dtpNgaySinh);
            gbThongTin.Controls.Add(lblCCCD);
            gbThongTin.Controls.Add(txtCCCD);
            gbThongTin.Controls.Add(lblPhongBan);
            gbThongTin.Controls.Add(cboPhongBan);
            gbThongTin.Controls.Add(lblLuongCoBan);
            gbThongTin.Controls.Add(txtLuongCoBan);
            gbThongTin.Controls.Add(lblHeSoLuong);
            gbThongTin.Controls.Add(txtHeSoLuong);
            gbThongTin.Location = new Point(12, 12);
            gbThongTin.Name = "gbThongTin";
            gbThongTin.Size = new Size(760, 140);
            gbThongTin.TabIndex = 0;
            gbThongTin.TabStop = false;
            gbThongTin.Text = "Hồ sơ Nhân viên";
            // 
            // btnMoBaoCaoLuong
            // 
            btnMoBaoCaoLuong.BackColor = Color.White;
            btnMoBaoCaoLuong.Location = new Point(593, 97);
            btnMoBaoCaoLuong.Name = "btnMoBaoCaoLuong";
            btnMoBaoCaoLuong.Size = new Size(150, 32);
            btnMoBaoCaoLuong.TabIndex = 0;
            btnMoBaoCaoLuong.Text = "Tính & Chốt Lương (Tx)";
            btnMoBaoCaoLuong.UseVisualStyleBackColor = false;
            btnMoBaoCaoLuong.Click += btnMoBaoCaoLuong_Click;
            // 
            // btnMoChamCong
            // 
            btnMoChamCong.BackColor = Color.White;
            btnMoChamCong.Location = new Point(435, 97);
            btnMoChamCong.Name = "btnMoChamCong";
            btnMoChamCong.Size = new Size(150, 32);
            btnMoChamCong.TabIndex = 1;
            btnMoChamCong.Text = "Bảng Chấm Công (NC)";
            btnMoChamCong.UseVisualStyleBackColor = false;
            btnMoChamCong.Click += btnMoChamCong_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(301, 98);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(80, 30);
            btnReset.TabIndex = 2;
            btnReset.Text = "Làm mới";
            btnReset.Click += btnReset_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(219, 98);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 30);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(102, 98);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(110, 30);
            btnSua.TabIndex = 4;
            btnSua.Text = "Sửa / Chuyển PB";
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(15, 98);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(80, 30);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.Click += btnThem_Click;
            // 
            // lblHoTen
            // 
            lblHoTen.Location = new Point(15, 25);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(65, 20);
            lblHoTen.TabIndex = 6;
            lblHoTen.Text = "Họ tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(85, 22);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(160, 23);
            txtHoTen.TabIndex = 7;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.Location = new Point(265, 25);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(65, 20);
            lblNgaySinh.TabIndex = 8;
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(335, 22);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(140, 23);
            dtpNgaySinh.TabIndex = 9;
            // 
            // lblCCCD
            // 
            lblCCCD.Location = new Point(500, 25);
            lblCCCD.Name = "lblCCCD";
            lblCCCD.Size = new Size(55, 20);
            lblCCCD.TabIndex = 10;
            lblCCCD.Text = "CCCD:";
            // 
            // txtCCCD
            // 
            txtCCCD.Location = new Point(560, 22);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(180, 23);
            txtCCCD.TabIndex = 11;
            // 
            // lblPhongBan
            // 
            lblPhongBan.Location = new Point(15, 65);
            lblPhongBan.Name = "lblPhongBan";
            lblPhongBan.Size = new Size(70, 20);
            lblPhongBan.TabIndex = 12;
            lblPhongBan.Text = "Phòng ban:";
            // 
            // cboPhongBan
            // 
            cboPhongBan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhongBan.Location = new Point(85, 62);
            cboPhongBan.Name = "cboPhongBan";
            cboPhongBan.Size = new Size(160, 23);
            cboPhongBan.TabIndex = 13;
            // 
            // lblLuongCoBan
            // 
            lblLuongCoBan.Location = new Point(265, 65);
            lblLuongCoBan.Name = "lblLuongCoBan";
            lblLuongCoBan.Size = new Size(65, 20);
            lblLuongCoBan.TabIndex = 14;
            lblLuongCoBan.Text = "Lương CB:";
            // 
            // txtLuongCoBan
            // 
            txtLuongCoBan.Location = new Point(335, 62);
            txtLuongCoBan.Name = "txtLuongCoBan";
            txtLuongCoBan.Size = new Size(140, 23);
            txtLuongCoBan.TabIndex = 15;
            // 
            // lblHeSoLuong
            // 
            lblHeSoLuong.Location = new Point(500, 65);
            lblHeSoLuong.Name = "lblHeSoLuong";
            lblHeSoLuong.Size = new Size(55, 20);
            lblHeSoLuong.TabIndex = 16;
            lblHeSoLuong.Text = "Hệ số:";
            // 
            // txtHeSoLuong
            // 
            txtHeSoLuong.Location = new Point(560, 62);
            txtHeSoLuong.Name = "txtHeSoLuong";
            txtHeSoLuong.Size = new Size(180, 23);
            txtHeSoLuong.TabIndex = 17;
            // 
            // gbTimKiem
            // 
            gbTimKiem.Controls.Add(lblTimKiem);
            gbTimKiem.Controls.Add(txtTimKiem);
            gbTimKiem.Controls.Add(lblTimKiemPB);
            gbTimKiem.Controls.Add(cboTimKiemPB);
            gbTimKiem.Controls.Add(btnTimKiem);
            gbTimKiem.Location = new Point(12, 160);
            gbTimKiem.Name = "gbTimKiem";
            gbTimKiem.Size = new Size(760, 60);
            gbTimKiem.TabIndex = 1;
            gbTimKiem.TabStop = false;
            gbTimKiem.Text = "Tìm kiếm nâng cao";
            // 
            // lblTimKiem
            // 
            lblTimKiem.Location = new Point(15, 25);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(65, 20);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Từ khóa:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(85, 22);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(200, 23);
            txtTimKiem.TabIndex = 1;
            // 
            // lblTimKiemPB
            // 
            lblTimKiemPB.Location = new Point(300, 25);
            lblTimKiemPB.Name = "lblTimKiemPB";
            lblTimKiemPB.Size = new Size(70, 20);
            lblTimKiemPB.TabIndex = 2;
            lblTimKiemPB.Text = "Phòng ban:";
            // 
            // cboTimKiemPB
            // 
            cboTimKiemPB.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTimKiemPB.Location = new Point(375, 22);
            cboTimKiemPB.Name = "cboTimKiemPB";
            cboTimKiemPB.Size = new Size(200, 23);
            cboTimKiemPB.TabIndex = 3;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(600, 20);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(140, 27);
            btnTimKiem.TabIndex = 4;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanVien.Location = new Point(12, 230);
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.Size = new Size(760, 320);
            dgvNhanVien.TabIndex = 0;
            dgvNhanVien.CellClick += dgvNhanVien_CellClick;
            // 
            // FormMain
            // 
            ClientSize = new Size(784, 561);
            Controls.Add(dgvNhanVien);
            Controls.Add(gbTimKiem);
            Controls.Add(gbThongTin);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HỆ THỐNG QUẢN LÝ NHÂN SỰ & HỒ SƠ (HRM - MYSQL)";
            Load += FormMain_Load;
            gbThongTin.ResumeLayout(false);
            gbThongTin.PerformLayout();
            gbTimKiem.ResumeLayout(false);
            gbTimKiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox gbThongTin;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblCCCD;
        private System.Windows.Forms.TextBox txtCCCD;
        private System.Windows.Forms.Label lblPhongBan;
        private System.Windows.Forms.ComboBox cboPhongBan;
        private System.Windows.Forms.Label lblLuongCoBan;
        private System.Windows.Forms.TextBox txtLuongCoBan;
        private System.Windows.Forms.Label lblHeSoLuong;
        private System.Windows.Forms.TextBox txtHeSoLuong;

        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnMoChamCong;
        private System.Windows.Forms.Button btnMoBaoCaoLuong;

        private System.Windows.Forms.GroupBox gbTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblTimKiemPB;
        private System.Windows.Forms.ComboBox cboTimKiemPB;
        private System.Windows.Forms.Button btnTimKiem;

        private System.Windows.Forms.DataGridView dgvNhanVien;
    }
}
