namespace DoAn
{
    partial class fListThongBao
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnButtonExit = new Guna.UI2.WinForms.Guna2ControlBox();
            this.flwListAnnounce = new System.Windows.Forms.FlowLayoutPanel();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.SuspendLayout();
            // 
            // btnButtonExit
            // 
            this.btnButtonExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnButtonExit.FillColor = System.Drawing.Color.Transparent;
            this.btnButtonExit.IconColor = System.Drawing.Color.Gray;
            this.btnButtonExit.Location = new System.Drawing.Point(305, 3);
            this.btnButtonExit.Name = "btnButtonExit";
            this.btnButtonExit.Size = new System.Drawing.Size(45, 29);
            this.btnButtonExit.TabIndex = 32;
            this.btnButtonExit.Click += new System.EventHandler(this.btnButtonExit_Click);
            // 
            // flwListAnnounce
            // 
            this.flwListAnnounce.BackColor = System.Drawing.Color.White;
            this.flwListAnnounce.Location = new System.Drawing.Point(2, 47);
            this.flwListAnnounce.Name = "flwListAnnounce";
            this.flwListAnnounce.Size = new System.Drawing.Size(348, 447);
            this.flwListAnnounce.TabIndex = 33;
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(113, 3);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(121, 29);
            this.guna2HtmlLabel2.TabIndex = 24;
            this.guna2HtmlLabel2.Text = "Announce";
            // 
            // fListThongBao
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(352, 497);
            this.Controls.Add(this.guna2HtmlLabel2);
            this.Controls.Add(this.flwListAnnounce);
            this.Controls.Add(this.btnButtonExit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "fListThongBao";
            this.Text = "fListThongBao";
            this.Load += new System.EventHandler(this.fListThongBao_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2ControlBox btnButtonExit;
        private System.Windows.Forms.FlowLayoutPanel flwListAnnounce;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
    }
}