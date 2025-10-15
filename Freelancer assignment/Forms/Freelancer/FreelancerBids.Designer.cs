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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FreelancerBids));
            this.dgvAvailableProjects = new System.Windows.Forms.DataGridView();
            this.textBoxBidAmount = new System.Windows.Forms.TextBox();
            this.textBoxProposal = new System.Windows.Forms.TextBox();
            this.buttonSubmitBid = new System.Windows.Forms.Button();
            this.dgvMyBids = new System.Windows.Forms.DataGridView();
            this.labelAvailableProjects = new System.Windows.Forms.Label();
            this.labelBidAmount = new System.Windows.Forms.Label();
            this.labelProposal = new System.Windows.Forms.Label();
            this.labelMyBids = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.label14 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label17 = new System.Windows.Forms.Label();
            this.pictureBoxProfile = new System.Windows.Forms.PictureBox();
            this.button3 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableProjects)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyBids)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProfile)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAvailableProjects
            // 
            this.dgvAvailableProjects.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAvailableProjects.Location = new System.Drawing.Point(317, 152);
            this.dgvAvailableProjects.Name = "dgvAvailableProjects";
            this.dgvAvailableProjects.RowHeadersWidth = 62;
            this.dgvAvailableProjects.RowTemplate.Height = 28;
            this.dgvAvailableProjects.Size = new System.Drawing.Size(745, 183);
            this.dgvAvailableProjects.TabIndex = 0;
            // 
            // textBoxBidAmount
            // 
            this.textBoxBidAmount.Font = new System.Drawing.Font("Microsoft YaHei Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxBidAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(98)))), ((int)(((byte)(74)))));
            this.textBoxBidAmount.Location = new System.Drawing.Point(468, 386);
            this.textBoxBidAmount.Name = "textBoxBidAmount";
            this.textBoxBidAmount.Size = new System.Drawing.Size(145, 34);
            this.textBoxBidAmount.TabIndex = 1;
            // 
            // textBoxProposal
            // 
            this.textBoxProposal.Font = new System.Drawing.Font("Microsoft YaHei Light", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxProposal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(98)))), ((int)(((byte)(74)))));
            this.textBoxProposal.Location = new System.Drawing.Point(468, 437);
            this.textBoxProposal.Multiline = true;
            this.textBoxProposal.Name = "textBoxProposal";
            this.textBoxProposal.Size = new System.Drawing.Size(345, 63);
            this.textBoxProposal.TabIndex = 2;
            // 
            // buttonSubmitBid
            // 
            this.buttonSubmitBid.Font = new System.Drawing.Font("Microsoft JhengHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSubmitBid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(98)))), ((int)(((byte)(74)))));
            this.buttonSubmitBid.Location = new System.Drawing.Point(863, 532);
            this.buttonSubmitBid.Name = "buttonSubmitBid";
            this.buttonSubmitBid.Size = new System.Drawing.Size(166, 44);
            this.buttonSubmitBid.TabIndex = 3;
            this.buttonSubmitBid.Text = "Submit Bid";
            this.buttonSubmitBid.UseVisualStyleBackColor = true;
            this.buttonSubmitBid.Click += new System.EventHandler(this.buttonSubmitBid_Click);
            // 
            // dgvMyBids
            // 
            this.dgvMyBids.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyBids.Location = new System.Drawing.Point(322, 660);
            this.dgvMyBids.Name = "dgvMyBids";
            this.dgvMyBids.RowHeadersWidth = 62;
            this.dgvMyBids.RowTemplate.Height = 28;
            this.dgvMyBids.Size = new System.Drawing.Size(745, 183);
            this.dgvMyBids.TabIndex = 4;
            // 
            // labelAvailableProjects
            // 
            this.labelAvailableProjects.AutoSize = true;
            this.labelAvailableProjects.Font = new System.Drawing.Font("Microsoft JhengHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAvailableProjects.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(98)))), ((int)(((byte)(74)))));
            this.labelAvailableProjects.Location = new System.Drawing.Point(317, 112);
            this.labelAvailableProjects.Name = "labelAvailableProjects";
            this.labelAvailableProjects.Size = new System.Drawing.Size(211, 30);
            this.labelAvailableProjects.TabIndex = 5;
            this.labelAvailableProjects.Text = "Available Projects";
            // 
            // labelBidAmount
            // 
            this.labelBidAmount.AutoSize = true;
            this.labelBidAmount.Font = new System.Drawing.Font("Microsoft JhengHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBidAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(98)))), ((int)(((byte)(74)))));
            this.labelBidAmount.Location = new System.Drawing.Point(317, 386);
            this.labelBidAmount.Name = "labelBidAmount";
            this.labelBidAmount.Size = new System.Drawing.Size(154, 30);
            this.labelBidAmount.TabIndex = 6;
            this.labelBidAmount.Text = "Bid Amount:";
            // 
            // labelProposal
            // 
            this.labelProposal.AutoSize = true;
            this.labelProposal.Font = new System.Drawing.Font("Microsoft JhengHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelProposal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(98)))), ((int)(((byte)(74)))));
            this.labelProposal.Location = new System.Drawing.Point(347, 437);
            this.labelProposal.Name = "labelProposal";
            this.labelProposal.Size = new System.Drawing.Size(117, 30);
            this.labelProposal.TabIndex = 7;
            this.labelProposal.Text = "Proposal:";
            // 
            // labelMyBids
            // 
            this.labelMyBids.AutoSize = true;
            this.labelMyBids.Font = new System.Drawing.Font("Microsoft JhengHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMyBids.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(98)))), ((int)(((byte)(74)))));
            this.labelMyBids.Location = new System.Drawing.Point(322, 614);
            this.labelMyBids.Name = "labelMyBids";
            this.labelMyBids.Size = new System.Drawing.Size(226, 30);
            this.labelMyBids.TabIndex = 8;
            this.labelMyBids.Text = "My Submitted Bids";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(168)))), ((int)(((byte)(136)))));
            this.label6.Font = new System.Drawing.Font("Microsoft JhengHei", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(235)))), ((int)(((byte)(225)))));
            this.label6.Location = new System.Drawing.Point(80, 437);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(107, 35);
            this.label6.TabIndex = 13;
            this.label6.Text = "Project";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(168)))), ((int)(((byte)(136)))));
            this.label5.Font = new System.Drawing.Font("Microsoft JhengHei", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(235)))), ((int)(((byte)(225)))));
            this.label5.Location = new System.Drawing.Point(77, 517);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(160, 35);
            this.label5.TabIndex = 9;
            this.label5.Text = "Dashboard";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(168)))), ((int)(((byte)(136)))));
            this.label4.Font = new System.Drawing.Font("Microsoft JhengHei", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(235)))), ((int)(((byte)(225)))));
            this.label4.Location = new System.Drawing.Point(77, 683);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 35);
            this.label4.TabIndex = 3;
            this.label4.Text = "Logout";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(168)))), ((int)(((byte)(136)))));
            this.label1.Font = new System.Drawing.Font("Microsoft JhengHei", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(235)))), ((int)(((byte)(225)))));
            this.label1.Location = new System.Drawing.Point(80, 591);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 35);
            this.label1.TabIndex = 0;
            this.label1.Text = "Bids";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft YaHei", 16F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(98)))), ((int)(((byte)(74)))));
            this.label7.Location = new System.Drawing.Point(315, 41);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(86, 42);
            this.label7.TabIndex = 10;
            this.label7.Text = "Bids";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(98)))), ((int)(((byte)(74)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.pictureBox5);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.pictureBox4);
            this.panel2.Controls.Add(this.pictureBox3);
            this.panel2.Controls.Add(this.label14);
            this.panel2.Controls.Add(this.pictureBox2);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.label17);
            this.panel2.Controls.Add(this.pictureBoxProfile);
            this.panel2.Controls.Add(this.button3);
            this.panel2.Location = new System.Drawing.Point(-1, -1);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(277, 806);
            this.panel2.TabIndex = 35;
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(168)))), ((int)(((byte)(136)))));
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(34, 591);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(37, 35);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 15;
            this.pictureBox5.TabStop = false;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(168)))), ((int)(((byte)(136)))));
            this.label11.Font = new System.Drawing.Font("Microsoft JhengHei", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(235)))), ((int)(((byte)(225)))));
            this.label11.Location = new System.Drawing.Point(77, 683);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(110, 35);
            this.label11.TabIndex = 3;
            this.label11.Text = "Logout";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(168)))), ((int)(((byte)(136)))));
            this.label12.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.label12.Font = new System.Drawing.Font("Microsoft JhengHei", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(235)))), ((int)(((byte)(225)))));
            this.label12.Location = new System.Drawing.Point(77, 683);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(110, 35);
            this.label12.TabIndex = 3;
            this.label12.Text = "Logout";
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(168)))), ((int)(((byte)(136)))));
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(34, 683);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(37, 35);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 14;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(168)))), ((int)(((byte)(136)))));
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(34, 517);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(37, 35);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 13;
            this.pictureBox3.TabStop = false;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(168)))), ((int)(((byte)(136)))));
            this.label14.Font = new System.Drawing.Font("Microsoft JhengHei", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(235)))), ((int)(((byte)(225)))));
            this.label14.Location = new System.Drawing.Point(80, 352);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(99, 35);
            this.label14.TabIndex = 1;
            this.label14.Text = "Profile";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(168)))), ((int)(((byte)(136)))));
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(34, 437);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(37, 35);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 12;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(168)))), ((int)(((byte)(136)))));
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(31, 352);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(37, 35);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Mistral", 10F);
            this.label17.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label17.Location = new System.Drawing.Point(13, 15);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(76, 23);
            this.label17.TabIndex = 6;
            this.label17.Text = "Freelancer";
            // 
            // pictureBoxProfile
            // 
            this.pictureBoxProfile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxProfile.Location = new System.Drawing.Point(17, 66);
            this.pictureBoxProfile.Name = "pictureBoxProfile";
            this.pictureBoxProfile.Size = new System.Drawing.Size(207, 184);
            this.pictureBoxProfile.TabIndex = 1;
            this.pictureBoxProfile.TabStop = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(168)))), ((int)(((byte)(136)))));
            this.button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.button3.FlatAppearance.BorderSize = 5;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(168)))), ((int)(((byte)(136)))));
            this.button3.Location = new System.Drawing.Point(-30, 294);
            this.button3.Margin = new System.Windows.Forms.Padding(5);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(281, 522);
            this.button3.TabIndex = 0;
            this.button3.UseVisualStyleBackColor = false;
            // 
            // FreelancerBids
            // 
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(235)))), ((int)(((byte)(225)))));
            this.ClientSize = new System.Drawing.Size(1252, 741);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label7);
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
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(98)))), ((int)(((byte)(74)))));
            this.Name = "FreelancerBids";
            this.Text = "Freelancer Bids";
            this.Load += new System.EventHandler(this.FreelancerBids_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableProjects)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyBids)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProfile)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.PictureBox pictureBoxProfile;
        private System.Windows.Forms.Button button3;
    }
}
