using System;
using System.Windows.Forms;

namespace app
{
    public partial class FormDa : Form
    {
        private string LoggedInUsername { get; set; }

        public FormDa(string username)
        {
            InitializeComponent();
            LoggedInUsername = username;
            labelWelcome.Text = $"Chào, {LoggedInUsername}! (Đa người chơi)";
        }

        private void btnSaveMultiRank_Click(object sender, EventArgs e)
        {
            string playerA = LoggedInUsername;
            string playerB = txtOpponent.Text.Trim();
            int scoreA = int.TryParse(txtScoreA.Text, out int sA) ? sA : 0;
            int scoreB = int.TryParse(txtScoreB.Text, out int sB) ? sB : 0;
            string winner = scoreA > scoreB ? playerA : playerB;

            if (string.IsNullOrEmpty(playerB) || string.IsNullOrEmpty(txtScoreA.Text) || string.IsNullOrEmpty(txtScoreB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Database.SaveMultiRank(playerA, playerB, scoreA, scoreB, winner);
            MessageBox.Show("Xếp hạng đa người chơi đã được lưu!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}