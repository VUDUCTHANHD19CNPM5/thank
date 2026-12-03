using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace DeviceManagerApp
{
    public partial class frmDeviceManager : Form
    {
        private readonly BindingList<Device> _deviceList = new BindingList<Device>();
        private readonly BindingSource _bindingSource = new BindingSource();
        private int _nextIdNumber = 1;

        public frmDeviceManager()
        {
            InitializeComponent();
        }

        private void frmDeviceManager_Load(object sender, EventArgs e)
        {
            InitializeCategories();
            ConfigureDataGridView();
            SeedSampleData();
            SetupDataBinding();
        }

        /// <summary>
        /// Khởi tạo danh sách loại thiết bị cho ComboBox (DropDownList)
        /// </summary>
        private void InitializeCategories()
        {
            cboCategory.Items.Clear();
            cboCategory.Items.Add("-- Chọn loại thiết bị --");
            cboCategory.Items.Add("Laptop & Máy tính");
            cboCategory.Items.Add("Điện thoại & Tablet");
            cboCategory.Items.Add("Thiết bị âm thanh");
            cboCategory.Items.Add("Phụ kiện & Linh kiện");
            cboCategory.Items.Add("Thiết bị mạng");
            cboCategory.SelectedIndex = 0;
        }

        /// <summary>
        /// Cấu hình DataGridView thủ công hoàn toàn bằng code
        /// </summary>
        private void ConfigureDataGridView()
        {
            dgvDevices.AutoGenerateColumns = false;
            dgvDevices.ReadOnly = true;
            dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDevices.ColumnHeadersHeight = 36;
            dgvDevices.RowTemplate.Height = 30;
            dgvDevices.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 252);

            dgvDevices.Columns.Clear();

            var colId = new DataGridViewTextBoxColumn
            {
                Name = "colDeviceId",
                HeaderText = "Mã thiết bị",
                DataPropertyName = nameof(Device.DeviceId),
                FillWeight = 15
            };

            var colName = new DataGridViewTextBoxColumn
            {
                Name = "colDeviceName",
                HeaderText = "Tên thiết bị",
                DataPropertyName = nameof(Device.DeviceName),
                FillWeight = 33
            };

            var colCategory = new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Loại thiết bị",
                DataPropertyName = nameof(Device.Category),
                FillWeight = 22
            };

            var colPrice = new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn giá (VNĐ)",
                DataPropertyName = nameof(Device.Price),
                FillWeight = 18,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            };

            var colQuantity = new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Số lượng tồn",
                DataPropertyName = nameof(Device.Quantity),
                FillWeight = 12,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };

            dgvDevices.Columns.AddRange(new DataGridViewColumn[]
            {
                colId, colName, colCategory, colPrice, colQuantity
            });
        }

        /// <summary>
        /// Tạo dữ liệu mẫu ban đầu
        /// </summary>
        private void SeedSampleData()
        {
            _deviceList.Add(new Device
            {
                DeviceId = GenerateNextId(),
                DeviceName = "Laptop Dell XPS 13 9340",
                Category = "Laptop & Máy tính",
                Price = 34500000,
                Quantity = 12
            });

            _deviceList.Add(new Device
            {
                DeviceId = GenerateNextId(),
                DeviceName = "iPhone 16 Pro Max 256GB",
                Category = "Điện thoại & Tablet",
                Price = 33990000,
                Quantity = 25
            });

            _deviceList.Add(new Device
            {
                DeviceId = GenerateNextId(),
                DeviceName = "Tai nghe Sony WH-1000XM5",
                Category = "Thiết bị âm thanh",
                Price = 6490000,
                Quantity = 18
            });
        }

        /// <summary>
        /// Thiết lập Data Binding 2 chiều qua BindingSource và BindingList
        /// </summary>
        private void SetupDataBinding()
        {
            _bindingSource.DataSource = _deviceList;
            dgvDevices.DataSource = _bindingSource;

            // Xóa binding cũ (nếu có) trước khi gắn mới
            txtDeviceId.DataBindings.Clear();
            txtDeviceName.DataBindings.Clear();
            cboCategory.DataBindings.Clear();
            txtPrice.DataBindings.Clear();
            numQuantity.DataBindings.Clear();

            // Sử dụng DataSourceUpdateMode.Never để chỉ cập nhật khi nhấn "Cập nhật"
            // và ngăn việc gõ dở làm thay đổi trực tiếp dòng đang chọn khi đang nhập liệu mới.
            // Tuy nhiên, chiều từ BindingSource -> Control vẫn tự động đổ dữ liệu ngay khi chọn dòng!
            txtDeviceId.DataBindings.Add("Text", _bindingSource, nameof(Device.DeviceId), true, DataSourceUpdateMode.Never);
            txtDeviceName.DataBindings.Add("Text", _bindingSource, nameof(Device.DeviceName), true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", _bindingSource, nameof(Device.Category), true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", _bindingSource, nameof(Device.Price), true, DataSourceUpdateMode.Never, "0", "0.##");
            numQuantity.DataBindings.Add("Value", _bindingSource, nameof(Device.Quantity), true, DataSourceUpdateMode.Never);

            _bindingSource.CurrentChanged += (s, e) =>
            {
                errorProvider.Clear();
            };
        }

        private string GenerateNextId()
        {
            return $"TB{_nextIdNumber++:D3}";
        }

        /// <summary>
        /// Kiểm tra tính hợp lệ của dữ liệu đầu vào bằng ErrorProvider
        /// </summary>
        private bool ValidateInput(out decimal parsedPrice)
        {
            errorProvider.Clear();
            bool isValid = true;
            parsedPrice = 0;

            // 1. Kiểm tra Tên thiết bị
            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errorProvider.SetError(txtDeviceName, "Tên thiết bị không được để trống.");
                isValid = false;
            }

            // 2. Kiểm tra Loại thiết bị
            if (cboCategory.SelectedIndex <= 0 || cboCategory.SelectedItem == null)
            {
                errorProvider.SetError(cboCategory, "Vui lòng chọn loại thiết bị hợp lệ.");
                isValid = false;
            }

            // 3. Kiểm tra Đơn giá
            string rawPrice = txtPrice.Text.Trim().Replace(",", "");
            if (!decimal.TryParse(rawPrice, NumberStyles.Number, CultureInfo.InvariantCulture, out parsedPrice) || parsedPrice < 0)
            {
                errorProvider.SetError(txtPrice, "Đơn giá phải là số hợp lệ và lớn hơn hoặc bằng 0.");
                isValid = false;
            }

            return isValid;
        }

        /// <summary>
        /// Thêm mới thiết bị vào BindingList<T>
        /// </summary>
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out decimal price))
                return;

            // Nếu đang chọn dòng cũ (txtDeviceId có mã cũ), tự sinh mã mới cho bản ghi thêm mới
            string newId = string.IsNullOrWhiteSpace(txtDeviceId.Text) || _deviceList.Any(d => d.DeviceId == txtDeviceId.Text)
                ? GenerateNextId()
                : txtDeviceId.Text.Trim();

            var newDevice = new Device
            {
                DeviceId = newId,
                DeviceName = txtDeviceName.Text.Trim(),
                Category = cboCategory.SelectedItem!.ToString()!,
                Price = price,
                Quantity = (int)numQuantity.Value
            };

            _deviceList.Add(newDevice);
            _bindingSource.Position = _deviceList.IndexOf(newDevice);

            MessageBox.Show("Thêm thiết bị mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Cập nhật thông tin thiết bị đang chọn
        /// </summary>
        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not Device currentDevice)
            {
                MessageBox.Show("Vui lòng chọn một thiết bị trên danh sách để cập nhật.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out decimal price))
                return;

            // Nhờ INotifyPropertyChanged trên lớp Device, DataGridView tự động cập nhật ngay lập tức
            currentDevice.DeviceName = txtDeviceName.Text.Trim();
            currentDevice.Category = cboCategory.SelectedItem!.ToString()!;
            currentDevice.Price = price;
            currentDevice.Quantity = (int)numQuantity.Value;

            _bindingSource.ResetCurrentItem();

            MessageBox.Show("Cập nhật thông tin thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Xóa thiết bị đang chọn với hộp thoại xác nhận Yes/No
        /// </summary>
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not Device currentDevice)
            {
                MessageBox.Show("Vui lòng chọn một thiết bị cần xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa thiết bị '{currentDevice.DeviceName}' ({currentDevice.DeviceId}) không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                _deviceList.Remove(currentDevice);
                if (_deviceList.Count == 0)
                {
                    ResetInputFields();
                }
            }
        }

        /// <summary>
        /// Làm mới form để chuẩn bị nhập thiết bị mới
        /// </summary>
        private void btnClear_Click(object? sender, EventArgs e)
        {
            ResetInputFields();
        }

        private void ResetInputFields()
        {
            errorProvider.Clear();
            dgvDevices.ClearSelection();
            txtDeviceId.Text = $"TB{_nextIdNumber:D3}";
            txtDeviceName.Clear();
            cboCategory.SelectedIndex = 0;
            txtPrice.Clear();
            numQuantity.Value = 0;
            txtDeviceName.Focus();
        }
    }
}
