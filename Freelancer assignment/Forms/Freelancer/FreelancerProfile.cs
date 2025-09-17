using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Freelancer.forms.client;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Freelancer.forms.freelancer
{
    public partial class FreelancerProfile : Form
    {
        private string username;
        public FreelancerProfile()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddPortfolioItem addPortfolioItem = new AddPortfolioItem();
            addPortfolioItem.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            FreelancerBids bids = new FreelancerBids(username);
            bids.Show();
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
            AvailableProjects availableProjects = new AvailableProjects();
            availableProjects.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            FreelancerDashboard dashboard = new FreelancerDashboard(username);
            dashboard.Show();
            this.Hide();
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
    }
    }
