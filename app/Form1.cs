using System;
using System.Windows.Forms;

namespace app
{
    public partial class Form1 : Form
    {
        public string LoggedInUsername { get; set; }

        public Form1()
        {
            InitializeComponent();
            UpdateAccountLabel();
        }

        private void UpdateAccountLabel()
        {
            if (string.IsNullOrEmpty(LoggedInUsername))
            {
                btnAccount.Text = "👤 Tài khoản";
            }
            else
            {
                btnAccount.Text = $"👤 TK: {LoggedInUsername}";
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            FormLogin loginForm = new FormLogin();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                LoggedInUsername = loginForm.LoggedInUsername;
                UpdateAccountLabel();
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            FormRegister registerForm = new FormRegister();
            if (registerForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Đăng ký thành công! Vui lòng đăng nhập để tiếp tục.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(LoggedInUsername))
            {
                FormGame formGame = new FormGame(LoggedInUsername);
                this.Hide();
                formGame.ShowDialog();
                this.Show();
            }
            else
            {
                MessageBox.Show("Vui lòng đăng nhập trước khi vào game!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void labelWelcome_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chào mừng đến với World of Quiz!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void pictureBoxStarTopRight_Click(object sender, EventArgs e)
        {

        }
    }
}