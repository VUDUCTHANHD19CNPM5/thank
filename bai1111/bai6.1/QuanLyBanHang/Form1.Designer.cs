namespace QuanLyBanHang
{
    partial class Form1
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
            this.gbSanPham = new System.Windows.Forms.GroupBox();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.nudSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.btnThemGioHang = new System.Windows.Forms.Button();
            
            this.gbGioHang = new System.Windows.Forms.GroupBox();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.lblThuNgan = new System.Windows.Forms.Label();
            this.cboThuNgan = new System.Windows.Forms.ComboBox();
            this.dgvGioHang = new System.Windows.Forms.DataGridView();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.btnXoaMon = new System.Windows.Forms.Button();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.btnMoBaoCao = new System.Windows.Forms.Button();

            this.gbSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            this.gbGioHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).BeginInit();
            this.SuspendLayout();

            // gbSanPham
            this.gbSanPham.Controls.Add(this.btnThemGioHang);
            this.gbSanPham.Controls.Add(this.nudSoLuong);
            this.gbSanPham.Controls.Add(this.lblSoLuong);
            this.gbSanPham.Controls.Add(this.dgvSanPham);
            this.gbSanPham.Controls.Add(this.txtTimKiem);
            this.gbSanPham.Controls.Add(this.lblTimKiem);
            this.gbSanPham.Location = new System.Drawing.Point(12, 12);
            this.gbSanPham.Name = "gbSanPham";
            this.gbSanPham.Size = new System.Drawing.Size(460, 535);
            this.gbSanPham.TabIndex = 0;
            this.gbSanPham.TabStop = false;
            this.gbSanPham.Text = "Danh mục sản phẩm";

            // lblTimKiem
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new System.Drawing.Point(15, 25);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(60, 15);
            this.lblTimKiem.Text = "Tìm kiếm:";

            // txtTimKiem
            this.txtTimKiem.Location = new System.Drawing.Point(80, 22);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(365, 23);
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);

            // dgvSanPham
            this.dgvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSanPham.Location = new System.Drawing.Point(15, 55);
            this.dgvSanPham.Name = "dgvSanPham";
            this.dgvSanPham.ReadOnly = true;
            this.dgvSanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSanPham.Size = new System.Drawing.Size(430, 430);

            // lblSoLuong
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Location = new System.Drawing.Point(15, 498);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(57, 15);
            this.lblSoLuong.Text = "Số lượng:";

            // nudSoLuong
            this.nudSoLuong.Location = new System.Drawing.Point(80, 495);
            this.nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoLuong.Name = "nudSoLuong";
            this.nudSoLuong.Size = new System.Drawing.Size(120, 23);

            // btnThemGioHang
            this.btnThemGioHang.Location = new System.Drawing.Point(325, 493);
            this.btnThemGioHang.Name = "btnThemGioHang";
            this.btnThemGioHang.Size = new System.Drawing.Size(120, 27);
            this.btnThemGioHang.Text = "Thêm giỏ hàng";
            this.btnThemGioHang.UseVisualStyleBackColor = true;
            this.btnThemGioHang.Click += new System.EventHandler(this.btnThemGioHang_Click);

            // gbGioHang
            this.gbGioHang.Controls.Add(this.btnMoBaoCao);
            this.gbGioHang.Controls.Add(this.btnThanhToan);
            this.gbGioHang.Controls.Add(this.btnXoaMon);
            this.gbGioHang.Controls.Add(this.lblTongTien);
            this.gbGioHang.Controls.Add(this.dgvGioHang);
            this.gbGioHang.Controls.Add(this.cboThuNgan);
            this.gbGioHang.Controls.Add(this.lblThuNgan);
            this.gbGioHang.Controls.Add(this.cboKhachHang);
            this.gbGioHang.Controls.Add(this.lblKhachHang);
            this.gbGioHang.Location = new System.Drawing.Point(485, 12);
            this.gbGioHang.Name = "gbGioHang";
            this.gbGioHang.Size = new System.Drawing.Size(510, 535);
            this.gbGioHang.TabIndex = 1;
            this.gbGioHang.TabStop = false;
            this.gbGioHang.Text = "Giỏ hàng và Thanh toán";

            // lblKhachHang
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Location = new System.Drawing.Point(15, 25);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(73, 15);
            this.lblKhachHang.Text = "Khách hàng:";

            // cboKhachHang
            this.cboKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhachHang.FormattingEnabled = true;
            this.cboKhachHang.Location = new System.Drawing.Point(95, 22);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(395, 23);

            // lblThuNgan
            this.lblThuNgan.AutoSize = true;
            this.lblThuNgan.Location = new System.Drawing.Point(15, 55);
            this.lblThuNgan.Name = "lblThuNgan";
            this.lblThuNgan.Size = new System.Drawing.Size(61, 15);
            this.lblThuNgan.Text = "Thu ngân:";

            // cboThuNgan
            this.cboThuNgan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboThuNgan.FormattingEnabled = true;
            this.cboThuNgan.Location = new System.Drawing.Point(95, 52);
            this.cboThuNgan.Name = "cboThuNgan";
            this.cboThuNgan.Size = new System.Drawing.Size(395, 23);

            // dgvGioHang
            this.dgvGioHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGioHang.Location = new System.Drawing.Point(15, 85);
            this.dgvGioHang.Name = "dgvGioHang";
            this.dgvGioHang.ReadOnly = true;
            this.dgvGioHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGioHang.Size = new System.Drawing.Size(475, 360);

            // lblTongTien
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTongTien.ForeColor = System.Drawing.Color.Red;
            this.lblTongTien.Location = new System.Drawing.Point(15, 455);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(145, 20);
            this.lblTongTien.Text = "Tổng tiền: 0 VNĐ";

            // btnXoaMon
            this.btnXoaMon.Location = new System.Drawing.Point(15, 490);
            this.btnXoaMon.Name = "btnXoaMon";
            this.btnXoaMon.Size = new System.Drawing.Size(110, 30);
            this.btnXoaMon.Text = "Xóa món chọn";
            this.btnXoaMon.UseVisualStyleBackColor = true;
            this.btnXoaMon.Click += new System.EventHandler(this.btnXoaMon_Click);

            // btnThanhToan
            this.btnThanhToan.Location = new System.Drawing.Point(235, 490);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(120, 30);
            this.btnThanhToan.Text = "THANH TOÁN";
            this.btnThanhToan.UseVisualStyleBackColor = true;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);

            // btnMoBaoCao
            this.btnMoBaoCao.Location = new System.Drawing.Point(365, 490);
            this.btnMoBaoCao.Name = "btnMoBaoCao";
            this.btnMoBaoCao.Size = new System.Drawing.Size(125, 30);
            this.btnMoBaoCao.Text = "Báo cáo & Thống kê";
            this.btnMoBaoCao.UseVisualStyleBackColor = true;
            this.btnMoBaoCao.Click += new System.EventHandler(this.btnMoBaoCao_Click);

            // Form1
            this.ClientSize = new System.Drawing.Size(1008, 561);
            this.Controls.Add(this.gbGioHang);
            this.Controls.Add(this.gbSanPham);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HỆ THỐNG QUẢN LÝ BÁN HÀNG & SIÊU THỊ MINI";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.gbSanPham.ResumeLayout(false);
            this.gbSanPham.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            this.gbGioHang.ResumeLayout(false);
            this.gbGioHang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox gbSanPham;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private System.Windows.Forms.Button btnThemGioHang;

        private System.Windows.Forms.GroupBox gbGioHang;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.Label lblThuNgan;
        private System.Windows.Forms.ComboBox cboThuNgan;
        private System.Windows.Forms.DataGridView dgvGioHang;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnXoaMon;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Button btnMoBaoCao;
    }
}
