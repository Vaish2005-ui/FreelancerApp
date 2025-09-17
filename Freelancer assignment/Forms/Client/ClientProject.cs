using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Freelancer.forms.freelancer;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;


namespace Freelancer.forms.client
{
    public partial class ClientProject : Form
    {
        private List<Image> projectImages = new List<Image>();
        private string username;

        public ClientProject(string user) 
        {
            InitializeComponent();
            InitializeDataGridView();
        }

        private void InitializeDataGridView()
        {
            dataGridView1.Columns.Add("ProjectName", "Project Name");
            dataGridView1.Columns.Add("Description", "Description");
            dataGridView1.Columns.Add("Status", "Status");
            dataGridView1.Columns.Add("DatePosted", "Date Posted");

            DataGridViewImageColumn imgColumn = new DataGridViewImageColumn();
            imgColumn.Name = "Picture";
            imgColumn.HeaderText = "Picture";
            imgColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            dataGridView1.Columns.Add(imgColumn);
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void ClientProject_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Light");
            comboBox1.Items.Add("Dark");
            comboBox1.SelectedIndex = 0;  

            comboBox1_SelectedIndexChanged(null, null);

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedTheme = comboBox1.SelectedItem.ToString();

            if (selectedTheme == "Dark")
            {
                ApplyTheme(Color.FromArgb(45, 45, 48), Color.White, Color.FromArgb(30, 30, 30));
            }
            else
            {
                ApplyTheme(Color.White, Color.Black, Color.White);
            }

        }
        private void ApplyTheme(Color formbackColor, Color foreColor, Color inputBackColor)
        {
            this.BackColor = formbackColor;
            foreach (Control ctrl in this.Controls)
            {
                ApplyThemeToControl(ctrl, formbackColor, foreColor, inputBackColor);
            }
        }
        private void ApplyThemeToControl(Control ctrl, Color formBackColor, Color foreColor, Color inputBackColor)
        {
            if (ctrl is TextBox || ctrl is ListBox || ctrl is ComboBox)
            {
                ctrl.BackColor = inputBackColor;
                ctrl.ForeColor = foreColor;
            }
            else
            {
                ctrl.BackColor = formBackColor;
                ctrl.ForeColor = foreColor;
            }

            ctrl.Refresh();

            foreach (Control child in ctrl.Controls)
            {
                ApplyThemeToControl(child, formBackColor, foreColor, inputBackColor);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            AddPortfolioItem portfolioItem = new AddPortfolioItem();
            if (portfolioItem.ShowDialog() == DialogResult.OK)
            {
                dataGridView1.Rows.Add(portfolioItem.ProjectName, portfolioItem.Description, portfolioItem.Status, DateTime.Now.ToShortDateString());
                projectImages.Add(portfolioItem.ProjectImage);
                int rowIndex = dataGridView1.Rows.Count - 1;
                dataGridView1.Rows[rowIndex].Cells["Picture"].Value = portfolioItem.ProjectImage;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int rowIndex = dataGridView1.SelectedRows[0].Index;
                dataGridView1.Rows.RemoveAt(rowIndex);
                projectImages.RemoveAt(rowIndex);
            }
            else
            {
                MessageBox.Show("Please select a project to remove.");
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            ClientProfile profileForm = new ClientProfile(username);
            profileForm.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Already on Post Project.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
         
        private void label5_Click(object sender, EventArgs e)
        {
            ClientDashboard clientDashboard = new ClientDashboard(username);
            clientDashboard.Show();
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

