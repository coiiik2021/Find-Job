namespace DoAn
{
    partial class fChargeImage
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
            this.pcImage = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnChargeImage = new Guna.UI2.WinForms.Guna2Button();
            this.guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            ((System.ComponentModel.ISupportInitialize)(this.pcImage)).BeginInit();
            this.SuspendLayout();
            // 
            // pcImage
            // 
            this.pcImage.FillColor = System.Drawing.Color.Gainsboro;
            this.pcImage.ImageRotate = 0F;
            this.pcImage.Location = new System.Drawing.Point(61, 50);
            this.pcImage.Name = "pcImage";
            this.pcImage.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.pcImage.Size = new System.Drawing.Size(180, 180);
            this.pcImage.TabIndex = 21;
            this.pcImage.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label4.Location = new System.Drawing.Point(80, 26);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(139, 21);
            this.label4.TabIndex = 20;
            this.label4.Text = "Choose Avatar";
            // 
            // btnChargeImage
            // 
            this.btnChargeImage.AutoRoundedCorners = true;
            this.btnChargeImage.BorderRadius = 17;
            this.btnChargeImage.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnChargeImage.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnChargeImage.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnChargeImage.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnChargeImage.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnChargeImage.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChargeImage.ForeColor = System.Drawing.Color.White;
            this.btnChargeImage.Location = new System.Drawing.Point(95, 249);
            this.btnChargeImage.Name = "btnChargeImage";
            this.btnChargeImage.Size = new System.Drawing.Size(109, 36);
            this.btnChargeImage.TabIndex = 19;
            this.btnChargeImage.Text = "Choose";
            this.btnChargeImage.Click += new System.EventHandler(this.btnChargeImage_Click);
            // 
            // guna2ControlBox1
            // 
            this.guna2ControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox1.FillColor = System.Drawing.Color.Transparent;
            this.guna2ControlBox1.IconColor = System.Drawing.Color.Gray;
            this.guna2ControlBox1.Location = new System.Drawing.Point(256, 0);
            this.guna2ControlBox1.Name = "guna2ControlBox1";
            this.guna2ControlBox1.Size = new System.Drawing.Size(45, 29);
            this.guna2ControlBox1.TabIndex = 22;
            // 
            // fChargeImage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(301, 314);
            this.Controls.Add(this.guna2ControlBox1);
            this.Controls.Add(this.pcImage);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnChargeImage);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "fChargeImage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "fChargeImage";
            this.Load += new System.EventHandler(this.fChargeImage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pcImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2CirclePictureBox pcImage;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2Button btnChargeImage;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
    }
}