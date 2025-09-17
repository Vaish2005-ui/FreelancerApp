using System;
using System.Drawing;
using System.Windows.Forms;

namespace Freelancer.forms.client
{
    public partial class PostProject : Form
    {
        private string username;

        public PostProject(string user)
        {
            InitializeComponent();
            username = user;
        }

        private void comboBoxTheme_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxTheme.SelectedItem == null)
            {
                MessageBox.Show("Please select a theme.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string theme = comboBoxTheme.SelectedItem.ToString();
            if (theme == "Dark")
                ApplyTheme(Color.FromArgb(45, 45, 48), Color.White);
            else
                ApplyTheme(Color.White, Color.Black);
        }

        private void ApplyTheme(Color backColor, Color foreColor)
        {
            this.BackColor = backColor;
            foreach (Control ctrl in this.Controls)
            {
                ctrl.BackColor = backColor;
                ctrl.ForeColor = foreColor;
            }
        }

        private void buttonSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxProjectName.Text) ||
                string.IsNullOrWhiteSpace(textBoxDescription.Text) ||
                string.IsNullOrWhiteSpace(textBoxBudget.Text))
            {
                MessageBox.Show("Please fill all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal budget;
            if (!decimal.TryParse(textBoxBudget.Text, out budget))
            {
                MessageBox.Show("Invalid budget.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Project project = new Project
            {
                ClientUsername = username,
                ProjectName = textBoxProjectName.Text,
                Description = textBoxDescription.Text,
                Budget = budget,
                Deadline = dateTimePickerDeadline.Value,
                Category = comboBoxCategory.SelectedItem?.ToString() ?? "General",
                Status = "Active"
            };

            ProjectRepository.AddProject(project);

            MessageBox.Show("Project posted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void labelDeadline_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            ClientProfile profileForm = new ClientProfile(username);
            profileForm.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Already on Post Project.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label5_Click(object sender, EventArgs e)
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
