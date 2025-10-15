using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Freelancer.forms.freelancer;
using Freelancer.Repository;
using Freelancer_assignment.Model;
using MongoDB.Driver;

namespace Freelancer.forms.client
{
    public partial class ClientProject : Form
    {
        private string username;

        public ClientProject(string user)
        {
            InitializeComponent();
            this.username = user;
            InitializeDataGridView();
        }

        private void InitializeDataGridView()
        {
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("ProjectName", "Project Name");
            dataGridView1.Columns.Add("Description", "Description");
            dataGridView1.Columns.Add("Status", "Status");
            dataGridView1.Columns.Add("DatePosted", "Date Posted");

            DataGridViewButtonColumn viewBidsColumn = new DataGridViewButtonColumn();
            viewBidsColumn.Name = "ViewBids";
            viewBidsColumn.HeaderText = "View Bids";
            viewBidsColumn.Text = "View";
            viewBidsColumn.UseColumnTextForButtonValue = true;
            dataGridView1.Columns.Add(viewBidsColumn);
        }

        private void ClientProject_Load(object sender, EventArgs e)
        {
            LoadClientProjects();
            LoadProfilePicture();   // Load profile pic on form load
        }

        private void LoadProfilePicture()
        {
            try
            {
                var clientsCollection = MongoDBHelper.GetClientsCollection();
                var client = clientsCollection.Find(c => c.Username == username).FirstOrDefault();

                if (client != null && client.ProfilePicture != null)
                {
                    using (MemoryStream ms = new MemoryStream(client.ProfilePicture))
                    {
                        pictureBoxProfile.Image = Image.FromStream(ms);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading profile picture: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadClientProjects()
        {
            dataGridView1.Rows.Clear();

            var projectsCollection = MongoDBHelper.GetProjectsCollection();
            var clientProjects = projectsCollection.Find(p => p.ClientUsername == username).ToList();

            foreach (var project in clientProjects)
            {
                int rowIndex = dataGridView1.Rows.Add(
                    project.ProjectName,
                    project.Description,
                    project.Status,
                    project.CreatedAt.ToShortDateString()
                );
                dataGridView1.Rows[rowIndex].Tag = project; // store project object
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // ignore header clicks

            var project = (Project)dataGridView1.Rows[e.RowIndex].Tag;

            // View Bids button clicked
            if (e.ColumnIndex == dataGridView1.Columns["ViewBids"].Index)
            {
                ClientProfile clientProfile = new ClientProfile(username);
                clientProfile.Show();
                this.Hide();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
           PostProject postProjectForm = new PostProject(username);
            postProjectForm.Show();
            this.Hide();
        }

        private void pictureBoxProfile_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This is your profile picture.");
        }

        private void label2_Click(object sender, EventArgs e)
        {
            ClientProfile profileForm = new ClientProfile(username);
            profileForm.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            ClientProject clientProject = new ClientProject(username);
            clientProject.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            ClientDashboard clientDashboard = new ClientDashboard(username);
            clientDashboard.Show();
            this.Hide();
        }
    }
}
