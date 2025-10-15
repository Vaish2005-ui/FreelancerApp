using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Freelancer.forms.client;
using MongoDB.Driver;
using System.Collections.Generic;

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

        private void ClientDashboard_Load(object sender, EventArgs e)
        {
            label5.Text = $"Welcome, {username}";

            // ✅ Load profile picture
            LoadProfilePicture();

            UpdateProjectStats();
        }

        private void LoadProfilePicture()
        {
            var clientsCollection = MongoDBHelper.GetClientsCollection(); 
            var client = clientsCollection.Find(c => c.Username == username).FirstOrDefault();

            if (client != null && client.ProfilePicture != null)
            {
                using (MemoryStream ms = new MemoryStream(client.ProfilePicture))
                {
                    pictureBox9.Image = Image.FromStream(ms);
                }
            }
        }

        private void UpdateProjectStats()
        {
            // Fetch projects for this client from MongoDB
            var projectsCollection = MongoDBHelper.GetProjectsCollection();
            var allProjects = projectsCollection.Find(p => p.ClientUsername == username).ToList();

            int totalProjects = allProjects.Count;
            int activeProjects = allProjects.Count(p => p.Status == "Active");

            label6.Text = $"Total Projects Posted: {totalProjects}";
            label7.Text = $"Active Projects: {activeProjects}";

            // Fetch activities for this client
            var activitiesCollection = MongoDBHelper.GetActivitiesCollection();
            var recentActivities = activitiesCollection
                .Find(a => a.ClientUsername == username)
                .SortByDescending(a => a.Timestamp)
                .Limit(5)
                .ToList();

            listBox1.Items.Clear();
            foreach (var act in recentActivities)
            {
                listBox1.Items.Add($"[{act.Timestamp:hh:mm tt}] {act.Action}");
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {
            ClientProject clientProject = new ClientProject(username);
            clientProject.Show();
            this.Hide();
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            // Open ClientProfile
            ClientProfile profileForm = new ClientProfile(username);
            profileForm.Show();
            this.Hide();
        }

        private void label4_Click_1(object sender, EventArgs e)
        {
            // Logout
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
            ClientProject clientProjectForm = new ClientProject(username);
            clientProjectForm.Show();
            this.Hide();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {
            ClientProfile profileForm = new ClientProfile(username);
            profileForm.Show();
            this.Hide();
        }

        private void label16_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {
            ClientProject clientProject = new ClientProject(username);
            clientProject.Show();
            this.Hide();
        }
    }
}
