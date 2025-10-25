using System;
using System.Linq;
using System.Windows.Forms;

namespace app
{
    public partial class FormDon : Form
    {
        private string LoggedInUsername { get; set; }

        public FormDon(string username)
        {
            InitializeComponent();
            LoggedInUsername = username;
            labelWelcome.Text = $"Chào, {LoggedInUsername}! (Đơn)";
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            if (comboBoxMode.SelectedItem == null || listBoxSubjects.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn chế độ và môn học!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedMode = comboBoxMode.SelectedItem.ToString().Split(' ')[0]; // "Dễ", "Trung Bình", "Khó"
            string selectedSubject = listBoxSubjects.SelectedItem.ToString();

            // Lấy thời gian dựa trên chế độ
            int timePerQuestion = selectedMode == "Dễ" ? 20 : selectedMode == "Trung Bình" ? 15 : 10;

            FormPlayGame playForm = new FormPlayGame(LoggedInUsername, selectedMode, selectedSubject, timePerQuestion);
            this.Hide();
            playForm.ShowDialog();
            this.Show();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}