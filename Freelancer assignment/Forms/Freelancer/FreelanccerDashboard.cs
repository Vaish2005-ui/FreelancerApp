using System;
using System.Drawing;
using System.Windows.Forms;
using Freelancer_assignment.Model;
using MongoDB.Driver;

namespace Freelancer.forms.freelancer
{
    public partial class FreelancerDashboard : Form
    {
        private string username;

        public FreelancerDashboard(string username)
        {
            InitializeComponent();
            this.username = username;

            // Wire up CellContentClick event
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
        }

        private void FreelancerDashboard_Load(object sender, EventArgs e)
        {
            labelWelcome.Text = $"Welcome, {username}";

            // Add columns
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("Time", "Time");
            dataGridView1.Columns.Add("Client", "Client");
            dataGridView1.Columns.Add("ProjectName", "Project Name");
            dataGridView1.Columns.Add("Status", "Status");

            DataGridViewButtonColumn submitButton = new DataGridViewButtonColumn
            {
                Name = "Submit",
                HeaderText = "Submit Project",
                Text = "Submit",
                UseColumnTextForButtonValue = true
            };
            dataGridView1.Columns.Add(submitButton);

            LoadDashboard();
        }

        private void LoadDashboard()
        {
            dataGridView1.Rows.Clear();
            LoadAssignedProjects();
            LoadNotifications();
        }

        private void LoadAssignedProjects()
        {
            var projectsCollection = MongoDBHelper.GetProjectsCollection();
            var filter = Builders<Project>.Filter.Eq(p => p.AssignedFreelancer, username);
            var projects = projectsCollection.Find(filter).ToList();

            foreach (var proj in projects)
            {
                int rowIndex = dataGridView1.Rows.Add(
                    proj.CreatedAt.ToString("g"),
                    proj.ClientUsername,
                    proj.ProjectName,
                    $"Status: {proj.Status}",
                    "Submit"
                );

                var row = dataGridView1.Rows[rowIndex];
                row.Tag = proj;

                if (proj.Status == "Submitted")
                {
                    row.Cells["Submit"].ReadOnly = true;
                    row.Cells["Submit"].Style.BackColor = Color.LightGray;
                }
            }
        }

        private void LoadNotifications()
        {
            var notificationsCollection = MongoDBHelper.Notifications;
            var notifications = notificationsCollection
                .Find(n => n.Receiver == username)
                .SortByDescending(n => n.Timestamp)
                .ToList();

            foreach (var n in notifications)
            {
                int rowIndex = dataGridView1.Rows.Add(
                    n.Timestamp.ToString("g"),
                    n.Sender,
                    n.ProjectName,
                    n.Message,
                    "N/A"
                );

                var row = dataGridView1.Rows[rowIndex];
                row.Tag = null; // notification
                row.Cells["Submit"].ReadOnly = true;
                row.DefaultCellStyle.BackColor = Color.LightGray;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dataGridView1.Columns[e.ColumnIndex].Name != "Submit") return;

            var row = dataGridView1.Rows[e.RowIndex];
            var project = row.Tag as Project;
            if (project == null) return; // notification row

            if (project.Status != "Submitted")
            {
                var filter = Builders<Project>.Filter.Eq(p => p.Id, project.Id);
                var update = Builders<Project>.Update
                    .Set(p => p.Status, "Submitted")
                    .Set(p => p.SubmittedAt, DateTime.Now);

                MongoDBHelper.GetProjectsCollection().UpdateOne(filter, update);

                // Notify client
                MongoDBHelper.Notifications.InsertOne(new Notification
                {
                    Sender = username,
                    Receiver = project.ClientUsername,
                    ProjectName = project.ProjectName,
                    Message = $"Freelancer {username} submitted the project '{project.ProjectName}'.",
                    Timestamp = DateTime.Now
                });

                // Update UI
                row.Cells["Submit"].Value = "Submitted";
                row.Cells["Submit"].Style.BackColor = Color.LightGray;
                row.Cells["Status"].Value = "Status: Submitted";
                project.Status = "Submitted";

                MessageBox.Show($"Project '{project.ProjectName}' submitted. Client notified.", "Submitted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Project already submitted.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Navigation labels
        private void label2_Click(object sender, EventArgs e)
        {
            new FreelancerProfile(username).Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            new FreelancerBids(username).Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            AvailableProjects availableProjects = new AvailableProjects(username);
            availableProjects.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            new Login().Show();
            this.Hide();
        }

      
        private void label2_Click_1(object sender, EventArgs e)
        {
            FreelancerProfile freelancerProfile = new FreelancerProfile(username);
            freelancerProfile.Show();
            this.Hide();
        }

        private void label5_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("Already on Dashboard.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            FreelancerBids freelancerBids = new FreelancerBids(username);
            freelancerBids.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }
    }
    }
