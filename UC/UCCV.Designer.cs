namespace DoAn
{
    partial class UCCV
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCCV));
            this.tbSalary = new Guna.UI2.WinForms.Guna2TrackBar();
            this.btnSearch = new Guna.UI2.WinForms.Guna2Button();
            this.lblOffSalary = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.cbNameJob = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cbAddress = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnPostCV = new Guna.UI2.WinForms.Guna2Button();
            this.lblTitleListJob = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.flwListCV = new System.Windows.Forms.FlowLayoutPanel();
            this.guna2CirclePictureBox2 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.guna2CirclePictureBox1 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // tbSalary
            // 
            this.tbSalary.DisplayFocus = true;
            this.tbSalary.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tbSalary.IndicateFocus = true;
            this.tbSalary.Location = new System.Drawing.Point(545, 52);
            this.tbSalary.Name = "tbSalary";
            this.tbSalary.Size = new System.Drawing.Size(181, 19);
            this.tbSalary.Style = Guna.UI2.WinForms.Enums.TrackBarStyle.Metro;
            this.tbSalary.TabIndex = 20;
            this.tbSalary.ThumbColor = System.Drawing.Color.DarkTurquoise;
            this.tbSalary.Scroll += new System.Windows.Forms.ScrollEventHandler(this.tbSalary_Scroll);
            // 
            // btnSearch
            // 
            this.btnSearch.AutoRoundedCorners = true;
            this.btnSearch.BorderRadius = 18;
            this.btnSearch.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSearch.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSearch.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnSearch.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(787, 35);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(106, 39);
            this.btnSearch.TabIndex = 18;
            this.btnSearch.Text = "Search";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblOffSalary
            // 
            this.lblOffSalary.BackColor = System.Drawing.Color.Transparent;
            this.lblOffSalary.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOffSalary.ForeColor = System.Drawing.Color.Teal;
            this.lblOffSalary.Location = new System.Drawing.Point(584, 22);
            this.lblOffSalary.Name = "lblOffSalary";
            this.lblOffSalary.Size = new System.Drawing.Size(108, 24);
            this.lblOffSalary.TabIndex = 19;
            this.lblOffSalary.Text = "3 Triệu Đồng";
            this.lblOffSalary.Click += new System.EventHandler(this.lblOffSalary_Click);
            // 
            // cbNameJob
            // 
            this.cbNameJob.AutoRoundedCorners = true;
            this.cbNameJob.BackColor = System.Drawing.Color.Transparent;
            this.cbNameJob.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cbNameJob.BorderRadius = 17;
            this.cbNameJob.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbNameJob.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbNameJob.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbNameJob.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbNameJob.Font = new System.Drawing.Font("Century Gothic", 7.8F);
            this.cbNameJob.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbNameJob.ItemHeight = 30;
            this.cbNameJob.Items.AddRange(new object[] {
            "Staff",
            "Manager",
            "Accounting manager",
            "Finance manager",
            "Supervisor",
            "Marketing manager",
            "Personnel manager",
            "Secretary",
            "Trainee"});
            this.cbNameJob.Location = new System.Drawing.Point(363, 36);
            this.cbNameJob.Name = "cbNameJob";
            this.cbNameJob.Size = new System.Drawing.Size(143, 36);
            this.cbNameJob.TabIndex = 16;
            this.cbNameJob.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            // 
            // cbAddress
            // 
            this.cbAddress.AutoRoundedCorners = true;
            this.cbAddress.BackColor = System.Drawing.Color.Transparent;
            this.cbAddress.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cbAddress.BorderRadius = 17;
            this.cbAddress.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            this.cbAddress.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbAddress.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAddress.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbAddress.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbAddress.Font = new System.Drawing.Font("Century Gothic", 7.8F);
            this.cbAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbAddress.ItemHeight = 30;
            this.cbAddress.Items.AddRange(new object[] {
            "TP HCM",
            "TP Ha Noi",
            "Binh Duong",
            "Dong Nai",
            "TP Hai Phong",
            "Lam Dong",
            "Can Tho",
            "Quang Ngai",
            "TP Da Nang"});
            this.cbAddress.Location = new System.Drawing.Point(160, 36);
            this.cbAddress.Name = "cbAddress";
            this.cbAddress.Size = new System.Drawing.Size(143, 36);
            this.cbAddress.TabIndex = 17;
            this.cbAddress.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            // 
            // btnPostCV
            // 
            this.btnPostCV.AutoRoundedCorners = true;
            this.btnPostCV.BorderRadius = 18;
            this.btnPostCV.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPostCV.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPostCV.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPostCV.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPostCV.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnPostCV.Font = new System.Drawing.Font("Century Gothic", 9F);
            this.btnPostCV.ForeColor = System.Drawing.Color.White;
            this.btnPostCV.Location = new System.Drawing.Point(22, 98);
            this.btnPostCV.Name = "btnPostCV";
            this.btnPostCV.Size = new System.Drawing.Size(126, 39);
            this.btnPostCV.TabIndex = 25;
            this.btnPostCV.Text = "Find Job";
            this.btnPostCV.Click += new System.EventHandler(this.btnPostCV_Click);
            // 
            // lblTitleListJob
            // 
            this.lblTitleListJob.BackColor = System.Drawing.Color.Transparent;
            this.lblTitleListJob.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleListJob.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblTitleListJob.Location = new System.Drawing.Point(22, 152);
            this.lblTitleListJob.Name = "lblTitleListJob";
            this.lblTitleListJob.Size = new System.Drawing.Size(86, 39);
            this.lblTitleListJob.TabIndex = 24;
            this.lblTitleListJob.Text = "Result";
            // 
            // flwListCV
            // 
            this.flwListCV.AutoScroll = true;
            this.flwListCV.BackColor = System.Drawing.SystemColors.Control;
            this.flwListCV.Location = new System.Drawing.Point(22, 197);
            this.flwListCV.Name = "flwListCV";
            this.flwListCV.Size = new System.Drawing.Size(896, 377);
            this.flwListCV.TabIndex = 23;
            // 
            // guna2CirclePictureBox2
            // 
            this.guna2CirclePictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("guna2CirclePictureBox2.Image")));
            this.guna2CirclePictureBox2.ImageRotate = 0F;
            this.guna2CirclePictureBox2.Location = new System.Drawing.Point(321, 34);
            this.guna2CirclePictureBox2.Name = "guna2CirclePictureBox2";
            this.guna2CirclePictureBox2.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CirclePictureBox2.Size = new System.Drawing.Size(36, 36);
            this.guna2CirclePictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2CirclePictureBox2.TabIndex = 21;
            this.guna2CirclePictureBox2.TabStop = false;
            // 
            // guna2CirclePictureBox1
            // 
            this.guna2CirclePictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2CirclePictureBox1.Image")));
            this.guna2CirclePictureBox1.ImageRotate = 0F;
            this.guna2CirclePictureBox1.Location = new System.Drawing.Point(91, 33);
            this.guna2CirclePictureBox1.Name = "guna2CirclePictureBox1";
            this.guna2CirclePictureBox1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CirclePictureBox1.Size = new System.Drawing.Size(40, 40);
            this.guna2CirclePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2CirclePictureBox1.TabIndex = 22;
            this.guna2CirclePictureBox1.TabStop = false;
            // 
            // UCCV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnPostCV);
            this.Controls.Add(this.lblTitleListJob);
            this.Controls.Add(this.flwListCV);
            this.Controls.Add(this.guna2CirclePictureBox2);
            this.Controls.Add(this.guna2CirclePictureBox1);
            this.Controls.Add(this.tbSalary);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lblOffSalary);
            this.Controls.Add(this.cbNameJob);
            this.Controls.Add(this.cbAddress);
            this.Name = "UCCV";
            this.Size = new System.Drawing.Size(939, 605);
            this.Load += new System.EventHandler(this.UCCV_Load);
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox2;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox1;
        private Guna.UI2.WinForms.Guna2TrackBar tbSalary;
        private Guna.UI2.WinForms.Guna2Button btnSearch;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblOffSalary;
        private Guna.UI2.WinForms.Guna2ComboBox cbNameJob;
        private Guna.UI2.WinForms.Guna2ComboBox cbAddress;
        private Guna.UI2.WinForms.Guna2Button btnPostCV;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitleListJob;
        private System.Windows.Forms.FlowLayoutPanel flwListCV;
    }
}
