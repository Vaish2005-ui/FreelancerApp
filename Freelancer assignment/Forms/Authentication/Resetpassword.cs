using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MongoDB.Driver;
using System.Security.Cryptography;
using System.Text;

namespace Freelancer
{
    public partial class ResetPassword : Form
    {
        private IMongoCollection<AppUser> usersCollection;

        public ResetPassword()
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

        private async void buttonReset_Click(object sender, EventArgs e)
        {
            string usernameOrEmail = textBoxUsername.Text.Trim();
            string newPassword = textBoxNewPassword.Text.Trim();
            string confirmPassword = textBoxConfirmPassword.Text.Trim();

            if (string.IsNullOrEmpty(usernameOrEmail))
            {
                MessageBox.Show("Please enter your username or email.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!IsValidPassword(newPassword))
            {
                MessageBox.Show("Password must be at least 8 characters long and include uppercase, lowercase, and a number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var filter = Builders<AppUser>.Filter.Eq(u => u.Username, usernameOrEmail) |
                             Builders<AppUser>.Filter.Eq(u => u.Email, usernameOrEmail);

                var update = Builders<AppUser>.Update.Set(u => u.PasswordHash, ComputeHash(newPassword));

                var result = await usersCollection.UpdateOneAsync(filter, update);

                if (result.ModifiedCount > 0)
                {
                    MessageBox.Show("Password reset successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Login loginForm = new Login();
                    loginForm.Show();
                    this.Close(); 
                }
                else
                {
                    MessageBox.Show("User not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating password: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidPassword(string password)
        {
            Regex regex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$");
            return regex.IsMatch(password);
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

        private void ResetPassword_Load(object sender, EventArgs e)
        {

        }
    }
}
