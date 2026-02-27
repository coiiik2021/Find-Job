namespace DoAn
{
    partial class UCDay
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
            this.lbdays = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2Shapes1 = new Guna.UI2.WinForms.Guna2Shapes();
            this.lblObject = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnDetail = new Guna.UI2.WinForms.Guna2Button();
            this.SuspendLayout();
            // 
            // lbdays
            // 
            this.lbdays.BackColor = System.Drawing.Color.Transparent;
            this.lbdays.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbdays.ForeColor = System.Drawing.Color.Black;
            this.lbdays.Location = new System.Drawing.Point(13, 12);
            this.lbdays.Name = "lbdays";
            this.lbdays.Size = new System.Drawing.Size(21, 23);
            this.lbdays.TabIndex = 0;
            this.lbdays.Text = "00";
            // 
            // guna2Shapes1
            // 
            this.guna2Shapes1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.guna2Shapes1.FillColor = System.Drawing.Color.Transparent;
            this.guna2Shapes1.Location = new System.Drawing.Point(-11, 0);
            this.guna2Shapes1.Name = "guna2Shapes1";
            this.guna2Shapes1.PolygonSkip = 1;
            this.guna2Shapes1.Rotate = 0F;
            this.guna2Shapes1.Shape = Guna.UI2.WinForms.Enums.ShapeType.Rectangle;
            this.guna2Shapes1.Size = new System.Drawing.Size(149, 81);
            this.guna2Shapes1.TabIndex = 1;
            this.guna2Shapes1.Text = "guna2Shapes1";
            this.guna2Shapes1.Zoom = 80;
            // 
            // lblObject
            // 
            this.lblObject.AutoSize = false;
            this.lblObject.BackColor = System.Drawing.Color.Transparent;
            this.lblObject.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblObject.ForeColor = System.Drawing.Color.Black;
            this.lblObject.Location = new System.Drawing.Point(13, 41);
            this.lblObject.Name = "lblObject";
            this.lblObject.Size = new System.Drawing.Size(87, 23);
            this.lblObject.TabIndex = 2;
            this.lblObject.Text = "1";
            // 
            // btnDetail
            // 
            this.btnDetail.AutoRoundedCorners = true;
            this.btnDetail.BorderRadius = 9;
            this.btnDetail.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDetail.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDetail.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDetail.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDetail.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnDetail.Font = new System.Drawing.Font("Century Gothic", 4F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDetail.ForeColor = System.Drawing.Color.White;
            this.btnDetail.Location = new System.Drawing.Point(65, 15);
            this.btnDetail.Name = "btnDetail";
            this.btnDetail.Size = new System.Drawing.Size(52, 20);
            this.btnDetail.TabIndex = 20;
            this.btnDetail.Text = "detail";
            this.btnDetail.Click += new System.EventHandler(this.btnDetail_Click);
            // 
            // UCDay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnDetail);
            this.Controls.Add(this.lblObject);
            this.Controls.Add(this.lbdays);
            this.Controls.Add(this.guna2Shapes1);
            this.Name = "UCDay";
            this.Size = new System.Drawing.Size(129, 81);
            this.Load += new System.EventHandler(this.UCDay_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel lbdays;
        private Guna.UI2.WinForms.Guna2Shapes guna2Shapes1;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblObject;
        private Guna.UI2.WinForms.Guna2Button btnDetail;
    }
}
