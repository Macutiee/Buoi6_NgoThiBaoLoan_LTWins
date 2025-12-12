using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buoi6
{
    public partial class Form1 : Form
    {
        private string connStr = @"Data Source=FX504GE;Initial Catalog=QuanLySinhVien;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadFaculty();
            LoadStudents();
        }

        private void LoadFaculty()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Faculty", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbKhoa.DataSource = dt;
                cmbKhoa.DisplayMember = "TenKhoa";
                cmbKhoa.ValueMember = "MaKhoa";
            }
        }

        private void LoadStudents()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = @"SELECT s.MSSV, s.HoTen, s.DTB, f.TenKhoa, s.MaKhoa
                               FROM Student s
                               JOIN Faculty f ON s.MaKhoa = f.MaKhoa";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvSinhVien.DataSource = dt;
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMSSV.Text) ||
                string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                string.IsNullOrWhiteSpace(txtDTB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return false;
            }

            if (txtMSSV.Text.Length != 10)
            {
                MessageBox.Show("Mã số sinh viên phải có 10 kí tự!");
                return false;
            }

            return true;
        }

        private bool StudentExists(string mssv)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = "SELECT COUNT(*) FROM Student WHERE MSSV = @mssv";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@mssv", mssv);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }


        private void dgvSinhVien_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvSinhVien.Rows[e.RowIndex];
                txtMSSV.Text = row.Cells["MSSV"].Value.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                cmbKhoa.Text = row.Cells["TenKhoa"].Value.ToString();
                txtDTB.Text = row.Cells["DTB"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = @"INSERT INTO Student(MSSV, HoTen, DTB, MaKhoa)
                               VALUES(@mssv, @hoten, @dtb, @makhoa)";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@mssv", txtMSSV.Text);
                cmd.Parameters.AddWithValue("@hoten", txtHoTen.Text);
                cmd.Parameters.AddWithValue("@makhoa", cmbKhoa.SelectedValue);
                cmd.Parameters.AddWithValue("@dtb", txtDTB.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Thêm thành công!");
            LoadStudents();
            ResetInput();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            if (!StudentExists(txtMSSV.Text))
            {
                MessageBox.Show("Không tìm thấy MSSV cần sửa!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = @"UPDATE Student
                               SET HoTen = @hoten, DTB = @dtb, MaKhoa = @makhoa
                               WHERE MSSV = @mssv";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@mssv", txtMSSV.Text);
                cmd.Parameters.AddWithValue("@hoten", txtHoTen.Text);
                cmd.Parameters.AddWithValue("@dtb", txtDTB.Text);
                cmd.Parameters.AddWithValue("@makhoa", cmbKhoa.SelectedValue);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Cập nhật dữ liệu thành công!");
            LoadStudents();
            ResetInput();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!StudentExists(txtMSSV.Text))
            {
                MessageBox.Show("Không tìm thấy MSSV cần xóa!");
                return;
            }

            DialogResult rs = MessageBox.Show("Bạn có chắc muốn xóa?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (rs == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string sql = @"DELETE FROM Student WHERE MSSV = @mssv";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@mssv", txtMSSV.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Xóa thành công!");
                LoadStudents();
                ResetInput();
            }
        }
        private void ResetInput()
        {
            txtMSSV.Clear();
            txtHoTen.Clear();
            txtDTB.Clear();
            cmbKhoa.SelectedIndex = 0;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
