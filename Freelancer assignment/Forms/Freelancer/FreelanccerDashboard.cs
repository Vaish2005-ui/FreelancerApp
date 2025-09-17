using System;
using System.Drawing;
using System.Windows.Forms;

namespace Freelancer.forms.freelancer
{
    public partial class FreelancerDashboard : Form
    {
        private string username;
        public FreelancerDashboard(string username)
        {
            InitializeComponent();
            this.username = username;
        }

        private void LoadFreelancerDashboard()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Light");
            comboBox1.Items.Add("Dark");
            comboBox1.SelectedIndex = 0;
            comboBox1_SelectedIndexChanged(null, null);
        }

        private void labelWelcome_Click(object sender, EventArgs e)
        {
            labelWelcome.Text = $"Welcome, {username}";
        }

        private void label2_Click(object sender, EventArgs e)
        {
            FreelancerProfile profile = new FreelancerProfile();
            profile.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            FreelancerBids bids = new FreelancerBids(username);
            bids.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            AvailableProjects availableProjects = new AvailableProjects();
            availableProjects.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Already on Dashboard.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedTheme = comboBox1.SelectedItem.ToString();

            if (selectedTheme == "Dark")
                ApplyTheme(Color.FromArgb(45, 45, 48), Color.White, Color.FromArgb(30, 30, 30));
            else
                ApplyTheme(Color.White, Color.Black, Color.White);
        }

        private void ApplyTheme(Color formBackColor, Color foreColor, Color inputBackColor)
        {
            this.BackColor = formBackColor;
            foreach (Control ctrl in this.Controls)
                ApplyThemeToControl(ctrl, formBackColor, foreColor, inputBackColor);
        }

        private void ApplyThemeToControl(Control ctrl, Color formBackColor, Color foreColor, Color inputBackColor)
        {
            if (ctrl is TextBox || ctrl is ComboBox || ctrl is DataGridView)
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
        }

        private void FreelancerDashboard_Load(object sender, EventArgs e)
        {
            labelWelcome.Text = $"Welcome, {username}";
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Login login = new Login();  
            login.Show();
            this.Hide();
        }
    }
}
