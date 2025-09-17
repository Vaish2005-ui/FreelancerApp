using System;
using System.Drawing;
using System.Windows.Forms;
using Freelancer.forms.freelancer;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Freelancer.forms.freelancer
{
    public partial class AvailableProjects : Form
    {
        private string username;

        public AvailableProjects()
        {
            InitializeComponent();
            LoadAvailableProjects();
            this.username = username;
        }

        private void AvailableProjects_Load(object sender, EventArgs e)
        {
            InitializeDataGridView();
            LoadSampleProjects();
        }
        private void LoadAvailableProjects()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Light");
            comboBox1.Items.Add("Dark");
            comboBox1.SelectedIndex = 0;
            comboBox1_SelectedIndexChanged(null, null);
        }
        private void InitializeDataGridView()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("ProjectName", "Project Name");
            dataGridView1.Columns.Add("Description", "Description");
            dataGridView1.Columns.Add("Budget", "Budget");
            dataGridView1.Columns.Add("Deadline", "Deadline");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void LoadSampleProjects()
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Rows.Add("Website Development", "Build a responsive website", "$1000", "2025-10-15");
            dataGridView1.Rows.Add("Mobile App Design", "Design UI/UX for mobile app", "$800", "2025-11-01");
            dataGridView1.Rows.Add("Logo Design", "Create a professional logo", "$200", "2025-10-20");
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
        private void buttonApply_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a project to apply for.", "No Project Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string projectName = dataGridView1.SelectedRows[0].Cells["ProjectName"].Value.ToString();
            MessageBox.Show($"You have applied for project: {projectName}", "Applied Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            LoadSampleProjects();
            MessageBox.Show("Project list refreshed!", "Refresh Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void label2_Click(object sender, EventArgs e)
        {
            this.Hide();
            FreelancerProfile profile = new FreelancerProfile();
            profile.Show();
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
            MessageBox.Show("Already on Available Project.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void label5_Click(object sender, EventArgs e)
        {
            FreelancerDashboard dashboard = new FreelancerDashboard(username);
            dashboard.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Login login = new Login();  
            login.Show();
            this.Hide();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
