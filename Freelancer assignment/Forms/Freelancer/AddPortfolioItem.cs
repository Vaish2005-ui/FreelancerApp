using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Freelancer.forms.freelancer;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Freelancer.forms.client
{
    public partial class AddPortfolioItem : Form
    {
        System.Windows.Forms.ComboBox comboBox1;
        System.Windows.Forms.TextBox textBox1;
        public string ProjectName { get; private set; }
        public string Description { get; private set; }
        public string Status { get; private set; }
        public Image ProjectImage { get; private set; }
        public AddPortfolioItem()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ProjectName = textBox1.Text;
            Description = textBox2.Text;
            Status = textBox3.Text;
            ProjectImage = pictureBox1.Image;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void AddPortfolioItem_Load(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            FreelancerBids freelancerBids = new FreelancerBids("");
            freelancerBids.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }
        
    }
}
