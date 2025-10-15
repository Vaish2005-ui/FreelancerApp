using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MongoDB.Driver;
using Freelancer.forms.client;
using Freelancer_assignment.Model;


namespace Freelancer.forms.freelancer
{
    public partial class AvailableProjects : Form
    {
        private string username;

        public AvailableProjects(string user)
        {
            InitializeComponent();
            username = user;
            InitializeDataGridView();
            LoadAvailableProjects();
        }

        private void AvailableProjects_Load(object sender, EventArgs e)
        {

        }

        private void LoadAvailableProjects()
        {
            LoadProjectsFromDB();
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

        private void LoadProjectsFromDB()
        {
            try
            {
                var projectsCollection = MongoDBHelper.GetProjectsCollection();
                var projects = projectsCollection.Find(p => p.Status == "Active").ToList();

                dataGridView1.Rows.Clear();
                foreach (var project in projects)
                {
                    dataGridView1.Rows.Add(project.ProjectName, project.Description, project.Budget, project.Deadline.ToShortDateString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading projects: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        private void buttonApply_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a project to apply for.", "No Project Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string projectName = dataGridView1.SelectedRows[0].Cells["ProjectName"].Value.ToString();

            try
            {
                var bidsCollection = MongoDBHelper.GetBidsCollection();
                var bid = new Bid
                {
                    ProjectName = projectName,
                    FreelancerUsername = username,
                    BidAmount = 0,
                    Proposal = "Pending proposal",
                    CreatedAt = DateTime.Now
                };
                bidsCollection.InsertOne(bid);

                MessageBox.Show($"You have applied for project: {projectName}", "Applied Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting bid: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            LoadProjectsFromDB();
            MessageBox.Show("Project list refreshed!", "Refresh Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Hide();
            FreelancerProfile profile = new FreelancerProfile(username);
            profile.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Hide();
            var bidsForm = new FreelancerBids(username);
            bidsForm.Show();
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

       
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }
    }
    
}
