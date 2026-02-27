namespace DoAn
{
    partial class UCOVCompany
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
            this.flwJobsNow = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitleListJob = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnSearch = new Guna.UI2.WinForms.Guna2Button();
            this.SuspendLayout();
            // 
            // flwJobsNow
            // 
            this.flwJobsNow.AutoScroll = true;
            this.flwJobsNow.BackColor = System.Drawing.SystemColors.Control;
            this.flwJobsNow.Location = new System.Drawing.Point(54, 140);
            this.flwJobsNow.Name = "flwJobsNow";
            this.flwJobsNow.Size = new System.Drawing.Size(896, 478);
            this.flwJobsNow.TabIndex = 20;
            // 
            // lblTitleListJob
            // 
            this.lblTitleListJob.BackColor = System.Drawing.Color.Transparent;
            this.lblTitleListJob.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleListJob.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblTitleListJob.Location = new System.Drawing.Point(54, 84);
            this.lblTitleListJob.Name = "lblTitleListJob";
            this.lblTitleListJob.Size = new System.Drawing.Size(86, 39);
            this.lblTitleListJob.TabIndex = 21;
            this.lblTitleListJob.Text = "Result";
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
            this.btnSearch.Font = new System.Drawing.Font("Century Gothic", 9F);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(54, 30);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(126, 39);
            this.btnSearch.TabIndex = 22;
            this.btnSearch.Text = "Post Job";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // UCOVCompany
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.lblTitleListJob);
            this.Controls.Add(this.flwJobsNow);
            this.Name = "UCOVCompany";
            this.Size = new System.Drawing.Size(1004, 657);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.FlowLayoutPanel flwJobsNow;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitleListJob;
        private Guna.UI2.WinForms.Guna2Button btnSearch;
    }
}
