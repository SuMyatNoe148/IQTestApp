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
using IQTestApp.Data;
using IQTestApp.Utils;

namespace IQTestApp.Forms
{
    public partial class History : ThemedForm
    {
        public History()
        {
            InitializeComponent();
        }

        private void pbHome_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Close();
        }

        private void btnQuitApp_Click(object sender, EventArgs e)
        {
            if (UITheme.ConfirmExit()) Application.Exit();
        }

        private void loadHistory()
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                // Fetch random questions (MCQs, FreeText, TFs)
                string query = "SELECT date_time, score, grade FROM results WHERE user_id = @userId ORDER BY date_time DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@userId", UserSession.CurrentUser.ID);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvHistory.DataSource = dt;
                dgvHistory.Columns["date_time"].HeaderText = "Test Date";
                dgvHistory.Columns["score"].HeaderText = "Score";
                dgvHistory.Columns["grade"].HeaderText = "Grade";
                dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void History_Load(object sender, EventArgs e)
        {
            loadHistory();
        }

        protected override void ApplyTheme()
        {

            UITheme.StyleHomeIcon(pbHome);

            label1.Font = UITheme.FontSubtitle;
            label1.ForeColor = UITheme.TextPrimary;
            label1.BackColor = System.Drawing.Color.Transparent;

            UITheme.StyleDataGrid(dgvHistory);
            dgvHistory.RowTemplate.Height = 36;

            btnQuitApp.ForeColor = UITheme.TextMuted;
            btnQuitApp.BackColor = System.Drawing.Color.Transparent;
        }
    }
}
