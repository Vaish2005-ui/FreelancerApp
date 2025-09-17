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
        private string username;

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
            string selectedTheme = comboBox1.SelectedItem.ToString();

            if (selectedTheme == "Dark")
                ApplyTheme(Color.FromArgb(45, 45, 48), Color.White, Color.FromArgb(30, 30, 30));
            else
                ApplyTheme(Color.White, Color.Black, Color.White);
        }

        private void ApplyTheme(Color formBackColor, Color foreColor, Color inputBackColor)
        {
            this.BackColor = formBackColor;
            foreach (Control ctrl in this.Controls)
                ApplyThemeToControl(ctrl, formBackColor, foreColor, inputBackColor);
        }

        private void ApplyThemeToControl(Control ctrl, Color formBackColor, Color foreColor, Color inputBackColor)
        {
            if (ctrl is TextBox || ctrl is ComboBox || ctrl is DataGridView)
            {
                ctrl.BackColor = inputBackColor;
                ctrl.ForeColor = foreColor;
            }
            else
            {
                ctrl.BackColor = formBackColor;
                ctrl.ForeColor = foreColor;
            }

            foreach (Control child in ctrl.Controls)
                ApplyThemeToControl(child, formBackColor, foreColor, inputBackColor);
        }
        private void label4_Click(object sender, EventArgs e)
        {
            this.Close();
            Login login = new Login();
            login.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            FreelancerProfile profile = new FreelancerProfile();
            profile.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Already on Bids.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label5_Click(object sender, EventArgs e)
        {
            FreelancerDashboard dashboard = new FreelancerDashboard(username);
            dashboard.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            AvailableProjects availableProjects = new AvailableProjects();
            availableProjects.Show();
            this.Hide();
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
