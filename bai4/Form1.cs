using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace StudentManager
{
    public partial class Form1 : Form
    {
        private DataTable studentTable;

        public Form1()
        {
            InitializeComponent();
            InitDataTable();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Thiết lập ComboBox Khoa
            cmbFaculty.Items.AddRange(new object[] { "QTKD", "CNTT", "NNA" });
            cmbFaculty.SelectedIndex = 0; // mặc định QTKD

            // Giới tính mặc định Nữ
            optFemale.Checked = true;

            // DataGridView cấu hình
            dgvStudent.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudent.MultiSelect = false;
            dgvStudent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvStudent.DataSource = studentTable;

            UpdateCounts();
        }

        private void InitDataTable()
        {
            studentTable = new DataTable();
            studentTable.Columns.Add("MSSV", typeof(string));
            studentTable.Columns.Add("HoTen", typeof(string));
            studentTable.Columns.Add("GioiTinh", typeof(string));
            studentTable.Columns.Add("DTB", typeof(double));
            studentTable.Columns.Add("Khoa", typeof(string));
        }

        private bool ValidateInputs(out double avg)
        {
            avg = 0;
            if (string.IsNullOrWhiteSpace(txtStudentID.Text))
            {
                MessageBox.Show("Mã sinh viên là bắt buộc.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentID.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Họ tên là bắt buộc.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }
            if (!double.TryParse(txtAverageScore.Text, out avg))
            {
                MessageBox.Show("Điểm trung bình phải là số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAverageScore.Focus();
                return false;
            }
            if (avg < 0 || avg > 10)
            {
                MessageBox.Show("Điểm trung bình phải nằm trong [0, 10].", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAverageScore.Focus();
                return false;
            }
            return true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs(out double avg)) return;

                string id = txtStudentID.Text.Trim();
                string name = txtFullName.Text.Trim();
                string gender = optMale.Checked ? "Nam" : "Nữ";
                string faculty = cmbFaculty.SelectedItem?.ToString() ?? "";

                // Kiểm tra tồn tại theo MSSV
                DataRow existing = studentTable.Rows.Cast<DataRow>().FirstOrDefault(r => r.Field<string>("MSSV") == id);
                if (existing == null)
                {
                    // Thêm mới
                    DataRow r = studentTable.NewRow();
                    r["MSSV"] = id;
                    r["HoTen"] = name;
                    r["GioiTinh"] = gender;
                    r["DTB"] = avg;
                    r["Khoa"] = faculty;
                    studentTable.Rows.Add(r);
                    MessageBox.Show("Thêm sinh viên thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Sửa
                    existing["HoTen"] = name;
                    existing["GioiTinh"] = gender;
                    existing["DTB"] = avg;
                    existing["Khoa"] = faculty;
                    MessageBox.Show("Cập nhật thông tin sinh viên thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                ClearInputs();
                UpdateCounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvStudent.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn sinh viên để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var row = dgvStudent.SelectedRows[0];
                string id = row.Cells["MSSV"].Value.ToString();

                var found = studentTable.Rows.Cast<DataRow>().FirstOrDefault(r => r.Field<string>("MSSV") == id);
                if (found != null)
                {
                    if (MessageBox.Show($"Bạn có chắc muốn xóa sinh viên {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        studentTable.Rows.Remove(found);
                        MessageBox.Show("Xóa sinh viên thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        UpdateCounts();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvStudent_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (dgvStudent.SelectedRows.Count == 0) return;

                var row = dgvStudent.SelectedRows[0];
                txtStudentID.Text = row.Cells["MSSV"].Value?.ToString() ?? "";
                txtFullName.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
                string gender = row.Cells["GioiTinh"].Value?.ToString() ?? "Nữ";
                if (gender == "Nam") optMale.Checked = true; else optFemale.Checked = true;
                txtAverageScore.Text = row.Cells["DTB"].Value?.ToString() ?? "0";
                string faculty = row.Cells["Khoa"].Value?.ToString() ?? "QTKD";
                cmbFaculty.SelectedItem = faculty;
            }
            catch
            {
                // ignore selection errors
            }
        }

        private void UpdateCounts()
        {
            int male = studentTable.Rows.Cast<DataRow>().Count(r => r.Field<string>("GioiTinh") == "Nam");
            int female = studentTable.Rows.Cast<DataRow>().Count(r => r.Field<string>("GioiTinh") == "Nữ");

            lblTotalMale.Text = male.ToString();
            lblTotalFemale.Text = female.ToString();
        }

        private void ClearInputs()
        {
            txtStudentID.Clear();
            txtFullName.Clear();
            txtAverageScore.Clear();
            cmbFaculty.SelectedIndex = 0;
            optFemale.Checked = true;
            txtStudentID.Focus();
        }

        private void optMale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void optFemale_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}