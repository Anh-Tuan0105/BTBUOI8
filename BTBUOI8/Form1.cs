using BTBUOI8.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTBUOI8
{
    public partial class Form1 : Form
    {
        Model1 db = new Model1();
        BindingSource bindingSource = new BindingSource();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'schoolDBDataSet.Students' table. You can move, or remove it, as needed.
            this.studentsTableAdapter.Fill(this.schoolDBDataSet.Students);
            try
            {
                // Bước 1: Load dữ liệu từ SQL vào bộ nhớ Local của EF
                db.Students.Load();

                // Bước 2: Gán dữ liệu vào BindingSource
                // Dùng .ToBindingList() để tạo kết nối 2 chiều (Thêm/Xóa sẽ tự cập nhật giao diện)
                bindingSource.DataSource = db.Students.Local.ToBindingList();

                // Bước 3: Cấu hình DataGridView
                dgvStudents.DataSource = bindingSource;

                // --- BƯỚC QUAN TRỌNG NHẤT VỚI BINDING NAVIGATOR ---
                // Kết nối Navigator với cùng một bindingSource
                if (bindingNavigator1 != null)
                {
                    bindingNavigator1.BindingSource = bindingSource;
                }

                // 1. Xóa binding cũ (để tránh lỗi "Two bindings...")
                txtFullName.DataBindings.Clear();
                txtAge.DataBindings.Clear();
                cmbMajor.DataBindings.Clear();

                // 2. Thêm binding mới
                txtFullName.DataBindings.Add("Text", bindingSource, "FullName", true, DataSourceUpdateMode.OnPropertyChanged);
                txtAge.DataBindings.Add("Text", bindingSource, "Age", true, DataSourceUpdateMode.OnPropertyChanged);
                cmbMajor.DataBindings.Add("Text", bindingSource, "Major", true, DataSourceUpdateMode.OnPropertyChanged);

                // Khởi tạo ComboBox nếu chưa có
                if (cmbMajor.Items.Count == 0)
                {
                    cmbMajor.Items.AddRange(new string[] { "CNTT", "Kế Toán", "Marketing" });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate dữ liệu
                if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtAge.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên và tuổi!");
                    return;
                }

                // Tạo đối tượng mới
                Student s = new Student();
                s.FullName = txtFullName.Text;
                s.Age = int.Parse(txtAge.Text);
                s.Major = cmbMajor.Text;

                // THÊM VÀO DATABASE
                // Lưu ý: db.Students.Add(s) sẽ thêm vào Local
                // Vì BindingSource đang trỏ tới Local, nên Navigator sẽ TỰ ĐỘNG tăng số lượng lên +1
                db.Students.Add(s);

                // Lưu xuống SQL Server
                db.SaveChanges();

                MessageBox.Show("Thêm thành công!");

                // Điều hướng Navigator đến dòng cuối cùng vừa thêm
                bindingSource.MoveLast();

                // (Tùy chọn) Focus lại vào ô tên để nhập tiếp
                txtFullName.Focus();
            }
            catch (FormatException)
            {
                MessageBox.Show("Tuổi phải là số!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu
            if (bindingSource.Current == null) return;

            try
            {
                // 1. Lấy sinh viên hiện tại
                Student obj = bindingSource.Current as Student;

                if (obj != null)
                {
                    // --- CÁCH 1: Dựa hoàn toàn vào DataBinding (Khuyên dùng) ---
                    // Đảm bảo mọi thay đổi trên TextBox được đẩy vào Object
                    bindingSource.EndEdit();

                    // --- CÁCH 2: Gán thủ công (Dùng nếu bạn muốn chắc chắn 100%) ---
                    // obj.FullName = txtFullName.Text;
                    // obj.Age = int.Parse(txtAge.Text);
                    // obj.Major = cmbMajor.Text;

                    // 2. Lưu xuống Database
                    db.SaveChanges();

                    // 3. Làm tươi lại Grid (để cập nhật giao diện nếu có gì thay đổi)
                    dgvStudents.Refresh();

                    MessageBox.Show("Cập nhật thông tin thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có dòng nào đang được chọn không
            if (bindingSource.Count == 0 || bindingSource.Current == null)
            {
                MessageBox.Show("Không có dữ liệu để xóa!");
                return;
            }

            // Hỏi xác nhận trước khi xóa
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này?",
                                                  "Xác nhận xóa",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // 1. Xóa khỏi BindingSource (sẽ tự động xóa khỏi db.Students.Local)
                    bindingSource.RemoveCurrent();

                    // 2. Lưu thay đổi xuống Database
                    db.SaveChanges();

                    MessageBox.Show("Xóa thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                    // Nếu lỗi, load lại dữ liệu để hoàn tác việc xóa trên giao diện
                    db.Entry(bindingSource.Current).Reload();
                }
            }
        }
    }
}
