namespace Freelancer.forms.freelancer
{
    partial class FreelancerBids
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvAvailableProjects;
        private System.Windows.Forms.TextBox textBoxBidAmount;
        private System.Windows.Forms.TextBox textBoxProposal;
        private System.Windows.Forms.Button buttonSubmitBid;
        private System.Windows.Forms.DataGridView dgvMyBids;
        private System.Windows.Forms.Label labelAvailableProjects;
        private System.Windows.Forms.Label labelBidAmount;
        private System.Windows.Forms.Label labelProposal;
        private System.Windows.Forms.Label labelMyBids;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvAvailableProjects = new System.Windows.Forms.DataGridView();
            this.textBoxBidAmount = new System.Windows.Forms.TextBox();
            this.textBoxProposal = new System.Windows.Forms.TextBox();
            this.buttonSubmitBid = new System.Windows.Forms.Button();
            this.dgvMyBids = new System.Windows.Forms.DataGridView();
            this.labelAvailableProjects = new System.Windows.Forms.Label();
            this.labelBidAmount = new System.Windows.Forms.Label();
            this.labelProposal = new System.Windows.Forms.Label();
            this.labelMyBids = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableProjects)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyBids)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvAvailableProjects
            // 
            this.dgvAvailableProjects.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAvailableProjects.Location = new System.Drawing.Point(29, 217);
            this.dgvAvailableProjects.Name = "dgvAvailableProjects";
            this.dgvAvailableProjects.RowHeadersWidth = 62;
            this.dgvAvailableProjects.RowTemplate.Height = 28;
            this.dgvAvailableProjects.Size = new System.Drawing.Size(800, 200);
            this.dgvAvailableProjects.TabIndex = 0;
            this.dgvAvailableProjects.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAvailableProjects_CellContentClick);
            // 
            // textBoxBidAmount
            // 
            this.textBoxBidAmount.Font = new System.Drawing.Font("Microsoft YaHei Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxBidAmount.Location = new System.Drawing.Point(160, 448);
            this.textBoxBidAmount.Name = "textBoxBidAmount";
            this.textBoxBidAmount.Size = new System.Drawing.Size(200, 34);
            this.textBoxBidAmount.TabIndex = 1;
            this.textBoxBidAmount.TextChanged += new System.EventHandler(this.textBoxBidAmount_TextChanged);
            // 
            // textBoxProposal
            // 
            this.textBoxProposal.Font = new System.Drawing.Font("Microsoft YaHei Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxProposal.Location = new System.Drawing.Point(160, 502);
            this.textBoxProposal.Multiline = true;
            this.textBoxProposal.Name = "textBoxProposal";
            this.textBoxProposal.Size = new System.Drawing.Size(400, 80);
            this.textBoxProposal.TabIndex = 2;
            this.textBoxProposal.TextChanged += new System.EventHandler(this.textBoxProposal_TextChanged);
            // 
            // buttonSubmitBid
            // 
            this.buttonSubmitBid.Font = new System.Drawing.Font("Microsoft YaHei Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSubmitBid.Location = new System.Drawing.Point(663, 605);
            this.buttonSubmitBid.Name = "buttonSubmitBid";
            this.buttonSubmitBid.Size = new System.Drawing.Size(142, 51);
            this.buttonSubmitBid.TabIndex = 3;
            this.buttonSubmitBid.Text = "Submit Bid";
            this.buttonSubmitBid.UseVisualStyleBackColor = true;
            this.buttonSubmitBid.Click += new System.EventHandler(this.buttonSubmitBid_Click);
            // 
            // dgvMyBids
            // 
            this.dgvMyBids.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyBids.Location = new System.Drawing.Point(29, 731);
            this.dgvMyBids.Name = "dgvMyBids";
            this.dgvMyBids.RowHeadersWidth = 62;
            this.dgvMyBids.RowTemplate.Height = 28;
            this.dgvMyBids.Size = new System.Drawing.Size(800, 200);
            this.dgvMyBids.TabIndex = 4;
            // 
            // labelAvailableProjects
            // 
            this.labelAvailableProjects.AutoSize = true;
            this.labelAvailableProjects.Font = new System.Drawing.Font("Microsoft YaHei Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAvailableProjects.Location = new System.Drawing.Point(29, 177);
            this.labelAvailableProjects.Name = "labelAvailableProjects";
            this.labelAvailableProjects.Size = new System.Drawing.Size(169, 27);
            this.labelAvailableProjects.TabIndex = 5;
            this.labelAvailableProjects.Text = "Available Projects";
            this.labelAvailableProjects.Click += new System.EventHandler(this.labelAvailableProjects_Click);
            // 
            // labelBidAmount
            // 
            this.labelBidAmount.AutoSize = true;
            this.labelBidAmount.Font = new System.Drawing.Font("Microsoft YaHei Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBidAmount.Location = new System.Drawing.Point(29, 451);
            this.labelBidAmount.Name = "labelBidAmount";
            this.labelBidAmount.Size = new System.Drawing.Size(125, 27);
            this.labelBidAmount.TabIndex = 6;
            this.labelBidAmount.Text = "Bid Amount:";
            this.labelBidAmount.Click += new System.EventHandler(this.labelBidAmount_Click);
            // 
            // labelProposal
            // 
            this.labelProposal.AutoSize = true;
            this.labelProposal.Font = new System.Drawing.Font("Microsoft YaHei Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelProposal.Location = new System.Drawing.Point(59, 502);
            this.labelProposal.Name = "labelProposal";
            this.labelProposal.Size = new System.Drawing.Size(95, 27);
            this.labelProposal.TabIndex = 7;
            this.labelProposal.Text = "Proposal:";
            this.labelProposal.Click += new System.EventHandler(this.labelProposal_Click);
            // 
            // labelMyBids
            // 
            this.labelMyBids.AutoSize = true;
            this.labelMyBids.Font = new System.Drawing.Font("Microsoft YaHei Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMyBids.Location = new System.Drawing.Point(29, 685);
            this.labelMyBids.Name = "labelMyBids";
            this.labelMyBids.Size = new System.Drawing.Size(180, 27);
            this.labelMyBids.TabIndex = 8;
            this.labelMyBids.Text = "My Submitted Bids";
            this.labelMyBids.Click += new System.EventHandler(this.labelMyBids_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.HighlightText;
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(-26, -3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1353, 59);
            this.panel1.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.label6.Font = new System.Drawing.Font("Microsoft YaHei Light", 12F);
            this.label6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label6.Location = new System.Drawing.Point(482, 15);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(194, 31);
            this.label6.TabIndex = 13;
            this.label6.Text = "Available Project";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei Light", 12F);
            this.label5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label5.Location = new System.Drawing.Point(720, 17);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(135, 31);
            this.label5.TabIndex = 9;
            this.label5.Text = "Dashboard";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei Light", 10F);
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(1119, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 27);
            this.label3.TabIndex = 8;
            this.label3.Text = "Theme";
            // 
            // comboBox1
            // 
            this.comboBox1.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.comboBox1.Font = new System.Drawing.Font("Microsoft YaHei Light", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.ItemHeight = 24;
            this.comboBox1.Items.AddRange(new object[] {
            "Light Mode",
            "Dark Mode"});
            this.comboBox1.Location = new System.Drawing.Point(1115, 14);
            this.comboBox1.Margin = new System.Windows.Forms.Padding(6, 8, 3, 8);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(130, 32);
            this.comboBox1.TabIndex = 12;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Mistral", 10F);
            this.label9.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label9.Location = new System.Drawing.Point(27, 19);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(76, 23);
            this.label9.TabIndex = 6;
            this.label9.Text = "Freelancer";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei Light", 12F);
            this.label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label4.Location = new System.Drawing.Point(982, 13);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(93, 31);
            this.label4.TabIndex = 3;
            this.label4.Text = "Logout";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei Light", 12F);
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(264, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 31);
            this.label2.TabIndex = 1;
            this.label2.Text = "Profile";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei Light", 12F);
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(389, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bids";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft YaHei", 16F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(27, 106);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(86, 42);
            this.label7.TabIndex = 10;
            this.label7.Text = "Bids";
            // 
            // FreelancerBids
            // 
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1233, 926);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.dgvAvailableProjects);
            this.Controls.Add(this.textBoxBidAmount);
            this.Controls.Add(this.textBoxProposal);
            this.Controls.Add(this.buttonSubmitBid);
            this.Controls.Add(this.dgvMyBids);
            this.Controls.Add(this.labelAvailableProjects);
            this.Controls.Add(this.labelBidAmount);
            this.Controls.Add(this.labelProposal);
            this.Controls.Add(this.labelMyBids);
            this.Font = new System.Drawing.Font("Microsoft YaHei Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "FreelancerBids";
            this.Text = "Freelancer Bids";
            this.Load += new System.EventHandler(this.FreelancerBids_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableProjects)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyBids)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
    }
}
