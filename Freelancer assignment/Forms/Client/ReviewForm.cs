using System;
using System.Windows.Forms;
using Freelancer.Repository;
using Freelancer_assignment.Model;

namespace Freelancer.forms.client
{
    public partial class ReviewForm : Form
    {
        private readonly MongoReviewRepository reviewRepo;
        private readonly string clientUsername;
        private readonly string freelancerUsername;

        public ReviewForm(MongoReviewRepository repo, string clientUser, string freelancerUser)
        {
            InitializeComponent();
            reviewRepo = repo;
            clientUsername = clientUser;
            freelancerUsername = freelancerUser;

            // Update title label dynamically
            lblTitle.Text = $"Review Freelancer: {freelancerUsername}";
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtComment.Text))
            {
                MessageBox.Show("Please enter a comment before submitting.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Create new review object
            var review = new Review
            {
                Id = Guid.NewGuid().ToString(),
                ClientUsername = clientUsername,
                FreelancerUsername = freelancerUsername,
                Rating = (int)numericRating.Value,
                Comment = txtComment.Text,
                Date = DateTime.Now
            };

            try
            {
                reviewRepo.AddReview(review);
                MessageBox.Show("Review submitted successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving review: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}
