namespace QuanLyNhanSu
{
    partial class FormChamCong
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
            gbControl = new GroupBox();
            lblThangNam = new Label();
            dtpThangNam = new DateTimePicker();
            btnTaiDuLieu = new Button();
            btnLuuChamCong = new Button();
            dgvChamCong = new DataGridView();
            lblTrangThai = new Label();
            gbControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChamCong).BeginInit();
            SuspendLayout();
            // 
            // gbControl
            // 
            gbControl.Controls.Add(lblThangNam);
            gbControl.Controls.Add(dtpThangNam);
            gbControl.Controls.Add(btnTaiDuLieu);
            gbControl.Controls.Add(btnLuuChamCong);
            gbControl.Location = new Point(12, 12);
            gbControl.Name = "gbControl";
            gbControl.Size = new Size(760, 65);
            gbControl.TabIndex = 0;
            gbControl.TabStop = false;
            gbControl.Text = "Chấm công ngắt kết nối (Disconnected Model - MySqlDataAdapter)";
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
            // btnTaiDuLieu
            // 
            btnTaiDuLieu.Location = new Point(260, 23);
            btnTaiDuLieu.Name = "btnTaiDuLieu";
            btnTaiDuLieu.Size = new Size(160, 27);
            btnTaiDuLieu.TabIndex = 2;
            btnTaiDuLieu.Text = "Tải bảng chấm công";
            btnTaiDuLieu.Click += btnTaiDuLieu_Click;
            // 
            // btnLuuChamCong
            // 
            btnLuuChamCong.BackColor = Color.White;
            btnLuuChamCong.Location = new Point(580, 20);
            btnLuuChamCong.Name = "btnLuuChamCong";
            btnLuuChamCong.Size = new Size(165, 33);
            btnLuuChamCong.TabIndex = 3;
            btnLuuChamCong.Text = "LƯU CHẤM CÔNG";
            btnLuuChamCong.UseVisualStyleBackColor = false;
            btnLuuChamCong.Click += btnLuuChamCong_Click;
            // 
            // dgvChamCong
            // 
            dgvChamCong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChamCong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChamCong.Location = new Point(12, 85);
            dgvChamCong.Name = "dgvChamCong";
            dgvChamCong.Size = new Size(760, 435);
            dgvChamCong.TabIndex = 1;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.ForeColor = Color.Blue;
            lblTrangThai.Location = new Point(12, 530);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(353, 15);
            lblTrangThai.TabIndex = 0;
            lblTrangThai.Text = "Sử dụng MySqlDataAdapter & MySqlCommandBuilder để đồng bộ.";
            // 
            // FormChamCong
            // 
            ClientSize = new Size(784, 561);
            Controls.Add(lblTrangThai);
            Controls.Add(dgvChamCong);
            Controls.Add(gbControl);
            Name = "FormChamCong";
            StartPosition = FormStartPosition.CenterParent;
            Text = "BẢNG CHẤM CÔNG THÁNG (DISCONNECTED MODEL - MYSQL)";
            Load += FormChamCong_Load;
            gbControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChamCong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox gbControl;
        private System.Windows.Forms.Label lblThangNam;
        private System.Windows.Forms.DateTimePicker dtpThangNam;
        private System.Windows.Forms.Button btnTaiDuLieu;
        private System.Windows.Forms.Button btnLuuChamCong;
        private System.Windows.Forms.DataGridView dgvChamCong;
        private System.Windows.Forms.Label lblTrangThai;
    }
}
