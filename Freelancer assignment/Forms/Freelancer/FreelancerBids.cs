using System;
using System.Linq;
using System.Windows.Forms;
using Freelancer.Repository;
using Freelancer_assignment.Model;
using MongoDB.Driver;

namespace Freelancer.forms.freelancer
{
    public partial class FreelancerBids : Form
    {
        private string freelancerUsername;
        private readonly IBidRepository bidRepository;

        public FreelancerBids(string username)
        {
            InitializeComponent();
            this.freelancerUsername = username;
            this.bidRepository = new BidRepository(MongoDBHelper.GetDatabase()); // or remove repository and directly use MongoDBHelper
        }

        private void FreelancerBids_Load(object sender, EventArgs e)
        {
            LoadAvailableProjects();
            LoadMyBids();
        }

        private void LoadAvailableProjects()
        {
            var projects = MongoDBHelper.GetProjectsCollection()
                .Find(p => p.Status == "Active")
                .ToList();

            dgvAvailableProjects.DataSource = projects
                .Select(p => new
                {
                    p.ProjectName,
                    p.Description,
                    p.Budget,
                    p.Deadline,
                    p.Category,
                    p.Status,
                    p.ClientUsername
                }).ToList();
        }

        private void LoadMyBids()
        {
            var myBids = MongoDBHelper.GetBidsCollection()
                .Find(b => b.FreelancerUsername == freelancerUsername)
                .ToList();

            dgvMyBids.DataSource = myBids
                .Select(b => new
                {
                    b.ProjectName,
                    b.BidAmount,
                    b.Proposal,
                    b.Status
                }).ToList();
        }

        private void buttonSubmitBid_Click(object sender, EventArgs e)
        {
            if (dgvAvailableProjects.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a project to bid on.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textBoxBidAmount.Text, out decimal bidAmount) ||
                string.IsNullOrWhiteSpace(textBoxProposal.Text))
            {
                MessageBox.Show("Enter a valid bid amount and proposal.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string projectName = dgvAvailableProjects.SelectedRows[0].Cells["ProjectName"].Value.ToString();

            var bid = new Bid
            {
                ProjectName = projectName,
                FreelancerUsername = freelancerUsername,
                BidAmount = bidAmount,
                Proposal = textBoxProposal.Text,
                Status = "Pending"
            };

            MongoDBHelper.GetBidsCollection().InsertOne(bid);

            MessageBox.Show("Bid submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadMyBids();
            textBoxBidAmount.Clear();
            textBoxProposal.Clear();
        }

        // Navigation buttons
        private void label4_Click(object sender, EventArgs e)
        {
            this.Close();
            new Login().Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            new FreelancerProfile(freelancerUsername).Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Already on Bids.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label5_Click(object sender, EventArgs e)
        {
            new FreelancerDashboard(freelancerUsername).Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            new AvailableProjects(freelancerUsername).Show();
            this.Hide();
        }
    }
}
