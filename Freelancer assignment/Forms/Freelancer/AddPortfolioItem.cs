using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;
using Freelancer_assignment.Model;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Freelancer.forms.freelancer
{
    public partial class AddPortfolio : Form
    {
        private string freelancerUsername; 
        private string selectedImagePath;

        public AddPortfolio(string username)
        {
            InitializeComponent();
            freelancerUsername = username;
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = ofd.FileName;
                    picPreview.Image = Image.FromFile(selectedImagePath);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtDescription.Text) ||
                string.IsNullOrWhiteSpace(txtTech.Text) ||
                string.IsNullOrWhiteSpace(txtLink.Text))
            {
                MessageBox.Show("Please fill all fields!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            byte[] imageBytes = null;
            if (!string.IsNullOrEmpty(selectedImagePath))
            {
                imageBytes = File.ReadAllBytes(selectedImagePath);
            }

            try
            {
                var client = new MongoClient("mongodb+srv://freelancerAdmin:ggeD0P8mc6gbg11t@cluster0.jqodogb.mongodb.net/?retryWrites=true&w=majority&appName=Cluster0");
                var database = client.GetDatabase("freelancer");
                var collection = database.GetCollection<BsonDocument>("portfolio");

                var document = new BsonDocument
    {
        { "username", freelancerUsername },
        { "title", txtTitle.Text },
        { "description", txtDescription.Text },
        { "technologies", txtTech.Text },
        { "link", txtLink.Text },
        { "createdAt", DateTime.Now }
    };

                if (imageBytes != null)
                    document.Add("image", new BsonBinaryData(imageBytes));
                else
                    document.Add("image", BsonNull.Value);

                collection.InsertOne(document);

                MessageBox.Show("Project added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving project: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void picPreview_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Enter title.");
                return;
            }

            var portfolioItem = new PortfolioItem
            {
                FreelancerUsername = freelancerUsername,
                Title = txtTitle.Text,
                Description = txtDescription.Text,
                Technologies = txtTech.Text,
                Link = txtLink.Text
            };

            // Convert selected files to byte[]
            foreach (var item in listBoxImages.Items)
            {
                string path = item.ToString();
                portfolioItem.Images.Add(File.ReadAllBytes(path));
            }

            var portfolio = MongoDBHelper.GetPortfolioCollection;

            MessageBox.Show("Portfolio item saved!");
            FreelancerProfile freelancerProfile = new FreelancerProfile(freelancerUsername);
            freelancerProfile.Show();
            this.Close();

        }

        private void btnUpload_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog.Multiselect = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                listBoxImages.Items.Clear();
                foreach (var file in openFileDialog.FileNames)
                {
                    listBoxImages.Items.Add(file); 
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }
    }
}
