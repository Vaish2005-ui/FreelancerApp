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

namespace Freelancer.forms.freelancer
{
    public partial class FreelancerProfile : Form
    {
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

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void FreelancerProfile_Load(object sender, EventArgs e)
        {

        }
    }
}
