using System;
using System.Drawing;
using System.Windows.Forms;
using MongoDB.Driver;
using Freelancer.forms.freelancer;
using Freelancer_assignment.Model;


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



        private void buttonSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxProjectName.Text) ||
                string.IsNullOrWhiteSpace(textBoxDescription.Text) ||
                string.IsNullOrWhiteSpace(textBoxBudget.Text))
            {
                MessageBox.Show("Please fill all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textBoxBudget.Text, out decimal budget))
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
                Status = "Active",
                CreatedAt = DateTime.Now
            };

            try
            {
                var projectsCollection = MongoDBHelper.GetProjectsCollection();
                projectsCollection.InsertOne(project);

                MessageBox.Show("Project posted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PostProject postProjectForm = new PostProject(username);
                postProjectForm.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving project: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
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

        
        private void label1_Click_1(object sender, EventArgs e)
        {
            ClientProject clientProject = new ClientProject(username);
            clientProject.Show();
            this.Hide();
        }

        private void PostProject_Load(object sender, EventArgs e)
        {

        }
    }
}
    
