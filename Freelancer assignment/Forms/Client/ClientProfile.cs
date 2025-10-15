using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Freelancer.forms.client;
using Freelancer.forms.freelancer;
using Freelancer_assignment.Model;
using MongoDB.Driver;

namespace Freelancer.forms.client
{
    public partial class ClientProfile : Form
    {
        private string username;

        public ClientProfile(string user)
        {
            InitializeComponent();
            username = user;
            labelUsername.Text = username;
            dataGridViewBids.CellContentClick += dataGridViewBids_CellContentClick;
            LoadClientProjects();
            LoadClientBids();
            LoadNotifications();
        }

        private void LoadClientProjects()
        {
            if (!dataGridViewProjects.Columns.Contains("Review"))
            {
                DataGridViewButtonColumn reviewButton = new DataGridViewButtonColumn();
                reviewButton.Name = "Review";
                reviewButton.HeaderText = "Client Review";
                reviewButton.Text = "Review";
                reviewButton.UseColumnTextForButtonValue = true;
                dataGridViewProjects.Columns.Add(reviewButton);
            }

            dataGridViewProjects.Rows.Clear();
            var projectsCollection = MongoDBHelper.GetProjectsCollection();
            var clientProjects = projectsCollection.Find(p => p.ClientUsername == username).ToList();

            foreach (var project in clientProjects)
            {
                int rowIndex = dataGridViewProjects.Rows.Add(
                    project.ProjectName,
                    project.Description,
                    project.Status,
                    project.CreatedAt.ToShortDateString(),
                    "Review"
                );

                var row = dataGridViewProjects.Rows[rowIndex];
                row.Tag = project;

                // Disable Review unless project is "Submitted"
                if (project.Status != "Submitted")
                {
                    row.Cells["Review"].ReadOnly = true;
                    row.Cells["Review"].Style.BackColor = Color.LightGray;
                }
            }

            // Attach event only once
            dataGridViewProjects.CellContentClick -= dataGridViewProjects_CellContentClick;
            dataGridViewProjects.CellContentClick += dataGridViewProjects_CellContentClick;
        }

        private void dataGridViewProjects_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dataGridViewProjects.Columns[e.ColumnIndex].Name != "Review") return;

            var row = dataGridViewProjects.Rows[e.RowIndex];
            var project = row.Tag as Project;
            if (project == null) return;

            if (project.Status != "Submitted")
            {
                MessageBox.Show("You can only review projects that are submitted.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Ask for review text
            string review = Prompt.ShowDialog("Enter your review", "Client Review");
            if (string.IsNullOrWhiteSpace(review))
            {
                MessageBox.Show("Review cannot be empty.");
                return;
            }

            // Ask for rating (1-5)
            string ratingInput = Prompt.ShowDialog("Enter rating (1-5)", "Client Rating");
            if (!int.TryParse(ratingInput, out int rating) || rating < 1 || rating > 5)
            {
                MessageBox.Show("Please enter a valid rating between 1 and 5.");
                return;
            }

            var projectsCollection = MongoDBHelper.GetProjectsCollection();

            // Update in MongoDB
            var update = Builders<Project>.Update
                .Set(p => p.Status, "Reviewed")
                .Set(p => p.ClientReview, review)
                .Set(p => p.ClientRating, rating);

            projectsCollection.UpdateOne(Builders<Project>.Filter.Eq(p => p.Id, project.Id), update);

            // Notify freelancer
            MongoDBHelper.Notifications.InsertOne(new Notification
            {
                Sender = username,
                Receiver = project.AssignedFreelancer,
                ProjectName = project.ProjectName,
                Message = $"Client {username} reviewed your project '{project.ProjectName}' with rating {rating}/5.",
                Timestamp = DateTime.Now
            });

            MessageBox.Show($"Review submitted successfully for '{project.ProjectName}'.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Refresh the table
            LoadClientProjects();
        }

        private void dataGridViewBids_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Only handle Assign button clicks
            if (dataGridViewBids.Columns[e.ColumnIndex].Name != "Assign") return;

            var row = dataGridViewBids.Rows[e.RowIndex];
            var bid = row.Tag as Bid; // Tag was set when loading bids
            if (bid == null) return;

            var projectsCollection = MongoDBHelper.GetProjectsCollection();

            // Get the project for this bid
            var project = projectsCollection.Find(p => p.ProjectName == bid.ProjectName).FirstOrDefault();
            if (project == null)
            {
                MessageBox.Show("Project not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Assign freelancer only if not already assigned
            if (!string.IsNullOrEmpty(project.AssignedFreelancer))
            {
                MessageBox.Show("This project is already assigned.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Update project in DB
            projectsCollection.UpdateOne(
                Builders<Project>.Filter.Eq(p => p.Id, project.Id),
                Builders<Project>.Update.Set(p => p.AssignedFreelancer, bid.FreelancerUsername)
                                        .Set(p => p.Status, "Assigned")
            );

            // Notify freelancer
            MongoDBHelper.Notifications.InsertOne(new Notification
            {
                Sender = username,
                Receiver = bid.FreelancerUsername,
                ProjectName = project.ProjectName,
                Message = $"You have been assigned to project '{project.ProjectName}'.",
                Timestamp = DateTime.Now
            });

            MessageBox.Show($"Freelancer '{bid.FreelancerUsername}' has been assigned to project '{project.ProjectName}'.",
                "Project Assigned", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Refresh bids grid
            LoadClientBids();
        }



        public static class Prompt
        {
            public static string ShowDialog(string text, string caption)
            {
                Form prompt = new Form()
                {
                    Width = 400,
                    Height = 200,
                    Text = caption
                };
                Label textLabel = new Label() { Left = 20, Top = 20, Text = text };
                TextBox inputBox = new TextBox() { Left = 20, Top = 50, Width = 340 };
                Button confirmation = new Button() { Text = "Ok", Left = 280, Width = 80, Top = 90 };
                confirmation.Click += (sender, e) => { prompt.Close(); };
                prompt.Controls.Add(textLabel);
                prompt.Controls.Add(inputBox);
                prompt.Controls.Add(confirmation);
                prompt.AcceptButton = confirmation;

                prompt.ShowDialog();
                return inputBox.Text;
            }
        }



        private void LoadClientBids()
        {
            // Add Assign button column first (if not exists)
            if (!dataGridViewBids.Columns.Contains("Assign"))
            {
                DataGridViewButtonColumn assignButton = new DataGridViewButtonColumn();
                assignButton.Name = "Assign";
                assignButton.HeaderText = "Assign Project";
                assignButton.Text = "Assign";
                assignButton.UseColumnTextForButtonValue = true;
                dataGridViewBids.Columns.Add(assignButton);
            }

            dataGridViewBids.Rows.Clear();

            var bidsCollection = MongoDBHelper.GetBidsCollection();
            var projectsCollection = MongoDBHelper.GetProjectsCollection();
            var clientProjects = projectsCollection.Find(p => p.ClientUsername == username).ToList();

            foreach (var project in clientProjects)
            {
                var bids = bidsCollection.Find(b => b.ProjectName == project.ProjectName).ToList();
                foreach (var bid in bids)
                {
                    int rowIndex = dataGridViewBids.Rows.Add(
                        bid.FreelancerUsername,
                        $"${bid.BidAmount}",
                        bid.Proposal,
                        project.ProjectName
                    );

                    // optional: store project/bid in Tag for future use
                    dataGridViewBids.Rows[rowIndex].Tag = bid;
                }
            }
        }

        private void LoadNotifications()
        {
            listBoxNotifications.Items.Clear();
            var bidsCollection = MongoDBHelper.GetBidsCollection();
            var projectsCollection = MongoDBHelper.GetProjectsCollection();

            var clientProjects = projectsCollection.Find(p => p.ClientUsername == username).ToList();

            foreach (var project in clientProjects)
            {
                var bids = bidsCollection.Find(b => b.ProjectName == project.ProjectName).ToList();
                foreach (var bid in bids)
                {
                    listBoxNotifications.Items.Add($"New bid on {project.ProjectName} by {bid.FreelancerUsername}");
                }
            }
        }

        private void labelNavLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.Show();
        }

        private void label10_Click(object sender, EventArgs e)
        {
           ClientProject clientProject = new ClientProject(username);
           clientProject.Show();
           this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            ClientDashboard clientDashboard = new ClientDashboard(username);
            clientDashboard.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Already on Profile.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

       

        private void ClientProfile_Load(object sender, EventArgs e)
        {
            var collection = MongoDBHelper.GetFreelancersCollection();

            var freelancer = collection.Find(f => f.Username == username).FirstOrDefault();

            if (freelancer != null && freelancer.ProfilePicture != null)
            {
                using (MemoryStream ms = new MemoryStream(freelancer.ProfilePicture))
                {
                    pictureBoxProfile.Image = Image.FromStream(ms);
                }
            }
        }

       

        private void pictureBoxProfile_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                byte[] imageBytes = File.ReadAllBytes(filePath);

                var collection = MongoDBHelper.GetFreelancersCollection();

                var filter = Builders<Freelancer_assignment.Model.Freelancer>.Filter.Eq(f => f.Username, username);
                var update = Builders<Freelancer_assignment.Model.Freelancer>.Update.Set(f => f.ProfilePicture, imageBytes);

                collection.UpdateOne(filter, update);

                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    pictureBoxProfile.Image = Image.FromStream(ms);
                }

                MessageBox.Show("Profile picture uploaded successfully!");
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void labelUsername_Click(object sender, EventArgs e)
        {

        }

        private void tabControlMain_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }

        private void dataGridViewBids_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

