using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Freelancer.forms.freelancer
{
    public partial class FreelancerBids : Form
    {
        private string freelancerUsername;

        public FreelancerBids(string username)
        {
            InitializeComponent();
            freelancerUsername = username;
        }

        private void FreelancerBids_Load(object sender, EventArgs e)
        {
            LoadAvailableProjects();
            LoadMyBids();
            comboBox1.SelectedIndex = 0; 
        }

        private void LoadAvailableProjects()
        {
            var projects = ProjectRepository.GetAllProjects();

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
            var myBids = BidRepository.GetBidsByFreelancer(freelancerUsername);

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

            if (string.IsNullOrWhiteSpace(textBoxBidAmount.Text) || string.IsNullOrWhiteSpace(textBoxProposal.Text))
            {
                MessageBox.Show("Enter bid amount and proposal.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal bidAmount;
            if (!decimal.TryParse(textBoxBidAmount.Text, out bidAmount))
            {
                MessageBox.Show("Invalid bid amount.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var projectName = dgvAvailableProjects.SelectedRows[0].Cells["ProjectName"].Value.ToString();

            Bid bid = new Bid
            {
                ProjectName = projectName,
                FreelancerUsername = freelancerUsername,
                BidAmount = bidAmount,
                Proposal = textBoxProposal.Text,
                Status = "Pending"
            };

            BidRepository.AddBid(bid);
            MessageBox.Show("Bid submitted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            LoadMyBids();
            
            textBoxBidAmount.Clear();
            textBoxProposal.Clear();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string theme = comboBox1.SelectedItem.ToString();
            if (theme == "Dark Mode")
                ApplyTheme(Color.FromArgb(45, 45, 48), Color.White);
            else
                ApplyTheme(Color.White, Color.Black);
        }

        private void ApplyTheme(Color backColor, Color foreColor)
        {
            this.BackColor = backColor;
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Panel || ctrl is Label || ctrl is TextBox || ctrl is DataGridView || ctrl is Button || ctrl is ComboBox)
                    ctrl.BackColor = backColor;
                ctrl.ForeColor = foreColor;
            }
        }

        private void dgvAvailableProjects_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void textBoxBidAmount_TextChanged(object sender, EventArgs e) { }

        private void textBoxProposal_TextChanged(object sender, EventArgs e) { }

        private void labelAvailableProjects_Click(object sender, EventArgs e) { }

        private void labelBidAmount_Click(object sender, EventArgs e) { }

        private void labelProposal_Click(object sender, EventArgs e) { }

        private void labelMyBids_Click(object sender, EventArgs e) { }

        private void label4_Click(object sender, EventArgs e)
        {
            // Logout
            this.Close();
            Login login = new Login();
            login.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Profile clicked!");
        }

        private void label1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Bids clicked!");
        }

        private void label5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Dashboard clicked!");
        }

        private void label6_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Available Projects clicked!");
        }
    }

    public static class BidRepository
    {
        private static List<Bid> bids = new List<Bid>();

        public static void AddBid(Bid bid)
        {
            bids.Add(bid);
        }

        public static List<Bid> GetBidsByFreelancer(string freelancerUsername)
        {
            return bids.FindAll(b => b.FreelancerUsername == freelancerUsername);
        }
    }

    public class Bid
    {
        public string ProjectName { get; set; }
        public string FreelancerUsername { get; set; }
        public decimal BidAmount { get; set; }
        public string Proposal { get; set; }
        public string Status { get; set; }
    }
}
