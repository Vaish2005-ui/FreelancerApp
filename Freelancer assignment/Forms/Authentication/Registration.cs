using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Freelancer.forms.client;
using Freelancer.forms.freelancer;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Freelancer
{
    public partial class Registration : Form
    {
        private IMongoCollection<AppUser> usersCollection;

        public Registration()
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
            string email = textBox3.Text.Trim();
            bool isFreelancer = radioButton1.Checked;
            bool isClient = radioButton2.Checked;

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Username cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!IsValidPassword(password))
            {
                MessageBox.Show("Password must be at least 8 characters long and contain uppercase, lowercase, and a digit.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Invalid email format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!isFreelancer && !isClient)
            {
                MessageBox.Show("Please select Freelancer or Client.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var filter = Builders<AppUser>.Filter.Eq(u => u.Username, username) | Builders<AppUser>.Filter.Eq(u => u.Email, email);
            var existingUser = await usersCollection.Find(filter).FirstOrDefaultAsync();
            if (existingUser != null)
            {
                MessageBox.Show("Username or Email already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var newUser = new AppUser
                {
                    Username = username,
                    Email = email,
                    PasswordHash = ComputeHash(password),
                    Role = isFreelancer ? "freelancer" : "client",
                    CreatedAt = DateTime.Now
                };

                await usersCollection.InsertOneAsync(newUser);
                MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (isClient)
                    new ClientDashboard(username).Show();
                else
                    new FreelancerDashboard(username).Show();

                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving to database: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidPassword(string password)
        {
            Regex regex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$");
            return regex.IsMatch(password);
        }

        private bool IsValidEmail(string email)
        {
            Regex regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            return regex.IsMatch(email);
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
            this.Close();
            Login login = new Login();
            login.Show();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }
    }

    public class AppUser
    {
        public ObjectId Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
