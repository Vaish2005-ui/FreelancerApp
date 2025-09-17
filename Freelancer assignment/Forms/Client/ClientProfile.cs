using System;
using System.Drawing;
using System.Windows.Forms;

namespace Freelancer.forms.client
{
    public partial class ClientProfile : Form
    {
        private string username;

        public ClientProfile(string user)
        {
            InitializeComponent();
            username = user;
            labelUsername.Text = username;
            LoadSampleBids();
            LoadNotifications();
        }

        private void LoadSampleProjects()
        {
            dataGridViewProjects.Rows.Clear();
            dataGridViewProjects.Rows.Add("Website Development", "Responsive website", "Active", "2025-10-15");
            dataGridViewProjects.Rows.Add("Mobile App UI", "Design mobile app screens", "Completed", "2025-09-30");
        }

        private void LoadSampleBids()
        {
            dataGridViewBids.Rows.Clear();
            dataGridViewBids.Rows.Add("John Doe", "$950", "Website redesign proposal");
            dataGridViewBids.Rows.Add("Jane Smith", "$1000", "CMS integration proposal");
        }

        private void LoadNotifications()
        {
            listBoxNotifications.Items.Clear();
            listBoxNotifications.Items.Add("New bid on Website Development by John Doe");
            listBoxNotifications.Items.Add("Project Mobile App UI marked as Completed");
        }

        private void comboBoxTheme_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedTheme = comboBox1.SelectedItem.ToString();

            if (selectedTheme == "Dark")
            {
                ApplyTheme(Color.FromArgb(45, 45, 48), Color.White, Color.FromArgb(30, 30, 30));
            }
            else
            {
                ApplyTheme(Color.White, Color.Black, Color.White);
            }
        }

        private void ApplyTheme(Color formBackColor, Color foreColor, Color inputBackColor)
        {
            this.BackColor = formBackColor;
            foreach (Control ctrl in this.Controls)
                ApplyThemeToControl(ctrl, formBackColor, foreColor, inputBackColor);
        }

        private void ApplyThemeToControl(Control ctrl, Color formBackColor, Color foreColor, Color inputBackColor)
        {
            if (ctrl is TextBox || ctrl is ComboBox || ctrl is DataGridView || ctrl is ListBox)
            {
                ctrl.BackColor = inputBackColor;
                ctrl.ForeColor = foreColor;
            }
            else
            {
                ctrl.BackColor = formBackColor;
                ctrl.ForeColor = foreColor;
            }

            foreach (Control child in ctrl.Controls)
                ApplyThemeToControl(child, formBackColor, foreColor, inputBackColor);

            ctrl.Refresh();
        }

        private void labelNavPostProject_Click(object sender, EventArgs e)
        {
        }

        private void labelNavProfile_Click(object sender, EventArgs e)
        {

        }

        private void labelNavLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.Show();
        }

        private void pictureBoxProfile_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ClientProfile_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Already on Profile.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label10_Click(object sender, EventArgs e)
        {
            PostProject postProjectForm = new PostProject(username);
            postProjectForm.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            ClientDashboard clientDashboard = new ClientDashboard(username);
            clientDashboard.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}
