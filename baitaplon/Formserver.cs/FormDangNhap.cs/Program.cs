using System;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace FormClient
{
    public partial class FormDangNhap : Form
    {
        public string TenDangNhapThanhCong { get; private set; }

        public FormDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string username = txtTaiKhoan.Text.Trim();
            string password = txtMatKhau.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu.");
                return;
            }

            if (TaiKhoanStore.DangNhap(username, password))
            {
                TenDangNhapThanhCong = username;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu.");
            }
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string username = txtTaiKhoan.Text.Trim();
            string password = txtMatKhau.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu để đăng kí.");
                return;
            }

            bool success = TaiKhoanStore.DangKy(username, password);

            if (success)
            {
                MessageBox.Show("Đăng kí thành công. Bạn có thể đăng nhập.");
            }
            else
            {
                MessageBox.Show("Tài khoản đã tồn tại.");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap.PerformClick();
                e.SuppressKeyPress = true;
            }
        }
    }
}
