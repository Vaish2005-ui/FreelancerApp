using System;
using System.Windows.Forms;
using Freelancer.forms.client;
using Freelancer.forms.freelancer;
using Freelancer.forms.client;
using Freelancer.forms.freelancer;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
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
            string username = textBox1.Text.Trim().ToLower();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Username cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Password cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var user = await usersCollection.Find(u => u.Username == username).FirstOrDefaultAsync();

                if (user != null)
                {
                    if (user.Password == password)
                    {
                        MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        if (user.Role == "Freelancer")
                        {
                            FreelancerDashboard dashboard = new FreelancerDashboard();
                            dashboard.Show();
                        }
                        else if (user.Role == "Client")
                        {
                            ClientDashboard dashboard = new ClientDashboard(user.Username);
                            dashboard.Show();
                        }

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Incorrect password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Username not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error connecting to database: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Registration registration = new Registration();
            registration.Show();
            this.Hide();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }

    public class AppUser
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("username")]
        public string Username { get; set; }

        [BsonElement("password")]
        public string Password { get; set; }

        [BsonElement("role")]
        public string Role { get; set; }

        [BsonElement("age")]
        [BsonRepresentation(BsonType.Int32)]
        public int Age { get; set; }
    }
}

namespace Freelancer
{
    public partial class Registration : Form
    {
        // ...
    }
}
