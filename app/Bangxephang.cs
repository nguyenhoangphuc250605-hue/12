using System;
using System.Windows.Forms;
using System.Data;

namespace app
{
    public partial class BangXepHang : Form
    {
        public BangXepHang()
        {
            InitializeComponent();
            LoadRanks();
        }

        private void LoadRanks()
        {
            DataTable dt = Database.GetRanks("Single"); // Giả định mode "Single"
            dataGridViewRanks.DataSource = dt;
        }

        private void lblFont_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {

        }

        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}