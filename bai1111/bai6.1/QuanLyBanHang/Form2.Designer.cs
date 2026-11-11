namespace QuanLyBanHang
{
    partial class Form2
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
            this.gbDoanhThu = new System.Windows.Forms.GroupBox();
            this.lblChonThang = new System.Windows.Forms.Label();
            this.dtpThangNam = new System.Windows.Forms.DateTimePicker();
            this.btnXemDoanhThu = new System.Windows.Forms.Button();
            this.lblDoanhThu = new System.Windows.Forms.Label();

            this.gbTopBanChay = new System.Windows.Forms.GroupBox();
            this.btnTopBanChay = new System.Windows.Forms.Button();
            this.dgvTopSanPham = new System.Windows.Forms.DataGridView();

            this.gbDoanhThu.SuspendLayout();
            this.gbTopBanChay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopSanPham)).BeginInit();
            this.SuspendLayout();

            // gbDoanhThu
            this.gbDoanhThu.Controls.Add(this.lblDoanhThu);
            this.gbDoanhThu.Controls.Add(this.btnXemDoanhThu);
            this.gbDoanhThu.Controls.Add(this.dtpThangNam);
            this.gbDoanhThu.Controls.Add(this.lblChonThang);
            this.gbDoanhThu.Location = new System.Drawing.Point(12, 12);
            this.gbDoanhThu.Name = "gbDoanhThu";
            this.gbDoanhThu.Size = new System.Drawing.Size(710, 110);
            this.gbDoanhThu.TabIndex = 0;
            this.gbDoanhThu.TabStop = false;
            this.gbDoanhThu.Text = "Báo cáo Doanh thu theo Tháng";

            // lblChonThang
            this.lblChonThang.AutoSize = true;
            this.lblChonThang.Location = new System.Drawing.Point(15, 30);
            this.lblChonThang.Name = "lblChonThang";
            this.lblChonThang.Size = new System.Drawing.Size(98, 15);
            this.lblChonThang.Text = "Chọn tháng/năm:";

            // dtpThangNam
            this.dtpThangNam.CustomFormat = "MM/yyyy";
            this.dtpThangNam.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpThangNam.Location = new System.Drawing.Point(120, 27);
            this.dtpThangNam.Name = "dtpThangNam";
            this.dtpThangNam.Size = new System.Drawing.Size(140, 23);

            // btnXemDoanhThu
            this.btnXemDoanhThu.Location = new System.Drawing.Point(280, 26);
            this.btnXemDoanhThu.Name = "btnXemDoanhThu";
            this.btnXemDoanhThu.Size = new System.Drawing.Size(120, 25);
            this.btnXemDoanhThu.Text = "Xem doanh thu";
            this.btnXemDoanhThu.UseVisualStyleBackColor = true;
            this.btnXemDoanhThu.Click += new System.EventHandler(this.btnXemDoanhThu_Click);

            // lblDoanhThu
            this.lblDoanhThu.AutoSize = true;
            this.lblDoanhThu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDoanhThu.ForeColor = System.Drawing.Color.Red;
            this.lblDoanhThu.Location = new System.Drawing.Point(15, 68);
            this.lblDoanhThu.Name = "lblDoanhThu";
            this.lblDoanhThu.Size = new System.Drawing.Size(200, 20);
            this.lblDoanhThu.Text = "Tổng doanh thu: 0 VNĐ";

            // gbTopBanChay
            this.gbTopBanChay.Controls.Add(this.dgvTopSanPham);
            this.gbTopBanChay.Controls.Add(this.btnTopBanChay);
            this.gbTopBanChay.Location = new System.Drawing.Point(12, 130);
            this.gbTopBanChay.Name = "gbTopBanChay";
            this.gbTopBanChay.Size = new System.Drawing.Size(710, 330);
            this.gbTopBanChay.TabIndex = 1;
            this.gbTopBanChay.TabStop = false;
            this.gbTopBanChay.Text = "Top 5 Sản phẩm bán chạy nhất";

            // btnTopBanChay
            this.btnTopBanChay.Location = new System.Drawing.Point(15, 25);
            this.btnTopBanChay.Name = "btnTopBanChay";
            this.btnTopBanChay.Size = new System.Drawing.Size(150, 30);
            this.btnTopBanChay.Text = "Tải danh sách Top 5";
            this.btnTopBanChay.UseVisualStyleBackColor = true;
            this.btnTopBanChay.Click += new System.EventHandler(this.btnTopBanChay_Click);

            // dgvTopSanPham
            this.dgvTopSanPham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTopSanPham.Location = new System.Drawing.Point(15, 65);
            this.dgvTopSanPham.Name = "dgvTopSanPham";
            this.dgvTopSanPham.ReadOnly = true;
            this.dgvTopSanPham.Size = new System.Drawing.Size(680, 250);

            // Form2
            this.ClientSize = new System.Drawing.Size(734, 471);
            this.Controls.Add(this.gbTopBanChay);
            this.Controls.Add(this.gbDoanhThu);
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Báo cáo & Thống kê Doanh Thu";

            this.gbDoanhThu.ResumeLayout(false);
            this.gbDoanhThu.PerformLayout();
            this.gbTopBanChay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopSanPham)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox gbDoanhThu;
        private System.Windows.Forms.Label lblChonThang;
        private System.Windows.Forms.DateTimePicker dtpThangNam;
        private System.Windows.Forms.Button btnXemDoanhThu;
        private System.Windows.Forms.Label lblDoanhThu;

        private System.Windows.Forms.GroupBox gbTopBanChay;
        private System.Windows.Forms.Button btnTopBanChay;
        private System.Windows.Forms.DataGridView dgvTopSanPham;
    }
}
