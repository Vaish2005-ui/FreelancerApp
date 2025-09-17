using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Freelancer.forms.client;
using Freelancer.forms.freelancer;
using MongoDB.Driver;

namespace Freelancer
{
    public partial class Login : Form
    {
        private IMongoCollection<AppUser> usersCollection;

        public Login()
        {
            InitializeComponent();
            InitializeMongoDB();
        }

        private void InitializeMongoDB()
        {
            var client = new MongoClient("mongodb://localhost:27017");
            var database = client.GetDatabase("freelancer");
            usersCollection = database.GetCollection<AppUser>("vaishnavi");
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username and Password cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string passwordHash = ComputeHash(password);

            var filter = Builders<AppUser>.Filter.Eq(u => u.Username, username) &
                         Builders<AppUser>.Filter.Eq(u => u.PasswordHash, passwordHash);

            var user = await usersCollection.Find(filter).FirstOrDefaultAsync();

            if (user != null)
            {
                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (user.Role == "freelancer")
                    new FreelancerDashboard(username).Show();
                else
                    new ClientDashboard(username).Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ComputeHash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder();
                foreach (var b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Registration registration = new Registration();
            registration.Show();
            this.Hide();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ResetPassword resetPassword = new ResetPassword();
            resetPassword.Show();
            this.Hide();
        }
    }
}
