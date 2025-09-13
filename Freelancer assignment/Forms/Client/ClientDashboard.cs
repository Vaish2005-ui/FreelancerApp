using System;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Windows.Forms;

using Freelancer_assignment.model;
using Freelancer.forms.client;

namespace Freelancer.forms.client
{
    public partial class ClientDashboard : Form
    {
        private string username;

        public ClientDashboard(string user)
        {
            InitializeComponent();
            username = user;
        }
        public class Project
        {
            public string ClientName { get; set; }
            public string ProjectName { get; set; }
           
        }


        private void ClientDashboard_Load(object sender, EventArgs e)
        {
            label5.Text = $"Welcome, {username}";

            comboBox1.Items.Clear();
            comboBox1.Items.Add("Light Mode");
            comboBox1.Items.Add("Dark Mode");
            comboBox1.SelectedIndex = 0;

            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;

            UpdateProjectStats();
        }

        private void UpdateProjectStats()
        {
            var allProjects = ProjectRepository.GetAllProjects()
                .Where(p => p.ClientName == username)
                .ToList();

            int totalProjects = allProjects.Count;
            int activeProjects = allProjects.Count(p => p.Status == "Active");

            label6.Text = $"Total Projects Posted: {totalProjects}";
            label7.Text = $"Active Projects: {activeProjects}";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string theme = comboBox1.SelectedItem.ToString();
            if (theme == "Dark Mode")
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
            if (ctrl is TextBox || ctrl is ListBox || ctrl is ComboBox)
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

        private void label10_Click(object sender, EventArgs e)
        {
            PostProject postProjectForm = new PostProject(username);
            postProjectForm.Show();
            this.Hide();
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            ClientProfile profileForm = new ClientProfile(username);
            profileForm.Show();
            this.Hide();
        }

        private void label4_Click_1(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Already on Dashboard.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label3_Click(object sender, EventArgs e)
        {
            
        }

       
    }
}
