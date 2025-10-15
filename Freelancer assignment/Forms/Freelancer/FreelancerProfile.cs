using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Freelancer.forms.client;
using Freelancer.Repository;
using MongoDB.Driver;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Freelancer.forms.freelancer
{
    public partial class FreelancerProfile : Form
    {
        private string username;
        private string LoadProfile;
        private readonly MongoReviewRepository reviewRepo;
        private readonly string freelancerUsername;

        public FreelancerProfile(string user)
        {
            InitializeComponent();
            username = user;
            label10.Text = username;
            var database = MongoDBHelper.GetDatabase();
            reviewRepo = new MongoReviewRepository(database);

            freelancerUsername = username;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddPortfolio addPortfolioItem = new AddPortfolio(username);
            addPortfolioItem.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            var bidsForm = new FreelancerBids(username);
            bidsForm.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            this.Close();
            Login login = new Login();
            login.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Already on Profile.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label6_Click(object sender, EventArgs e)
        {
            AvailableProjects availableProjects = new AvailableProjects(username);
            availableProjects.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            FreelancerDashboard dashboard = new FreelancerDashboard(username);
            dashboard.Show();
            this.Hide();
        }

       
        private void FreelancerProfile_Load(object sender, EventArgs e)
        {
            {
                var collection = MongoDBHelper.GetClientsCollection(); // or GetCollectionForFreelancers

                var freelancer = collection.Find(f => f.Username == username).FirstOrDefault();

                if (freelancer?.ProfilePicture != null)
                {
                    using (MemoryStream ms = new MemoryStream(freelancer.ProfilePicture))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                }
            }
            try
            {
                var reviews = reviewRepo.GetReviewsForFreelancer(freelancerUsername);

                // Bind to DataGridView
                dataGridView2.DataSource = reviews;

                // Optional: customize headers
                dataGridView2.Columns["Id"].Visible = false;
                dataGridView2.Columns["FreelancerUsername"].Visible = false;
                dataGridView2.Columns["ClientUsername"].HeaderText = "Client";
                dataGridView2.Columns["Rating"].HeaderText = "Stars";
                dataGridView2.Columns["Comment"].HeaderText = "Feedback";
                dataGridView2.Columns["Date"].HeaderText = "Submitted On";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading reviews: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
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

                var collection = MongoDBHelper.GetClientsCollection(); // or GetCollectionForFreelancers

                var filter = Builders<Freelancer_assignment.Model.Freelancer>.Filter.Eq(f => f.Username, username);
                var update = Builders<Freelancer_assignment.Model.Freelancer>.Update.Set(f => f.ProfilePicture, imageBytes);

                collection.UpdateOne(filter, update);

                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    pictureBox1.Image = Image.FromStream(ms);
                }

                MessageBox.Show("Profile picture uploaded successfully!");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {
            Login login = new Login();      
            login.Show();
            this.Hide();
        }
    }
}
       
