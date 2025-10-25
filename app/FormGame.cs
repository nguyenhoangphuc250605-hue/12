using System;
using System.Windows.Forms;

namespace app
{
    public partial class FormGame : Form
    {
        public string LoggedInUsername { get; set; }

        public FormGame(string username)
        {
            InitializeComponent();
            LoggedInUsername = username;
            lblTitle.Text = $"🎮 GAME MENU - {LoggedInUsername}";
        }

        private void btnSingle_Click(object sender, EventArgs e)
        {
            FormDon f = new FormDon(LoggedInUsername);
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void btnMulti_Click(object sender, EventArgs e)
        {
            FormDa f = new FormDa(LoggedInUsername);
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void btnBangxephang_Click(object sender, EventArgs e)
        {
            BangXepHang frm = new BangXepHang();
            frm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}