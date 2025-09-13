using System;
using System.Drawing;
using System.Windows.Forms;
using Freelancer.forms.freelancer;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Freelancer.forms.freelancer
{
    public partial class FreelancerDashboard : Form
    {
        public FreelancerDashboard()
        {
            InitializeComponent();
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

        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Hide();
            FreelancerProfile freelancerProfile = new FreelancerProfile();
            freelancerProfile.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Hide();
            string Username = "";
            FreelancerBids freelancerBids = new FreelancerBids(Username);
            freelancerBids.Show();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            this.Hide();
            AvailableProjects availableProjects = new AvailableProjects();
            availableProjects.Show();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.Show();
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
            if (ctrl is System.Windows.Forms.TextBox || ctrl is System.Windows.Forms.ComboBox || ctrl is System.Windows.Forms.DataGridView)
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

        }
    }
}
