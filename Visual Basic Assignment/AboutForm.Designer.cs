namespace Visual_Basic_Assignment
{
    partial class AboutForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutForm));
            this.mainlogo = new System.Windows.Forms.PictureBox();
            this.headinglabel = new System.Windows.Forms.Label();
            this.descriptionlabel = new System.Windows.Forms.Label();
            this.versionlabel = new System.Windows.Forms.Label();
            this.developlabel = new System.Windows.Forms.Label();
            this.techlabel = new System.Windows.Forms.Label();
            this.copyrightlabel = new System.Windows.Forms.Label();
            this.closebutton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.mainlogo)).BeginInit();
            this.SuspendLayout();
            // 
            // mainlogo
            // 
            this.mainlogo.Image = ((System.Drawing.Image)(resources.GetObject("mainlogo.Image")));
            this.mainlogo.Location = new System.Drawing.Point(190, 5);
            this.mainlogo.Name = "mainlogo";
            this.mainlogo.Size = new System.Drawing.Size(100, 60);
            this.mainlogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.mainlogo.TabIndex = 2;
            this.mainlogo.TabStop = false;
            // 
            // headinglabel
            // 
            this.headinglabel.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headinglabel.Location = new System.Drawing.Point(1, 70);
            this.headinglabel.Name = "headinglabel";
            this.headinglabel.Size = new System.Drawing.Size(480, 40);
            this.headinglabel.TabIndex = 3;
            this.headinglabel.Text = "Student Management System";
            this.headinglabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // descriptionlabel
            // 
            this.descriptionlabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.descriptionlabel.Location = new System.Drawing.Point(5, 110);
            this.descriptionlabel.Name = "descriptionlabel";
            this.descriptionlabel.Size = new System.Drawing.Size(470, 50);
            this.descriptionlabel.TabIndex = 4;
            this.descriptionlabel.Text = "A desktop application developed for managing Students, fees, \r\nresults, and notes" +
    " efficiently.\r\n\r\n";
            // 
            // versionlabel
            // 
            this.versionlabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.versionlabel.Location = new System.Drawing.Point(5, 160);
            this.versionlabel.Name = "versionlabel";
            this.versionlabel.Size = new System.Drawing.Size(80, 21);
            this.versionlabel.TabIndex = 5;
            this.versionlabel.Text = "Version: 1.0";
            this.versionlabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // developlabel
            // 
            this.developlabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.developlabel.Location = new System.Drawing.Point(5, 185);
            this.developlabel.Name = "developlabel";
            this.developlabel.Size = new System.Drawing.Size(221, 20);
            this.developlabel.TabIndex = 6;
            this.developlabel.Text = "Developed By: Muhammad Hassaan";
            this.developlabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // techlabel
            // 
            this.techlabel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.techlabel.Location = new System.Drawing.Point(5, 205);
            this.techlabel.Name = "techlabel";
            this.techlabel.Size = new System.Drawing.Size(110, 80);
            this.techlabel.TabIndex = 7;
            this.techlabel.Text = "Technologies:\r\n• C# WinForms\r\n• .Net Framework\r\n• SQL Server";
            this.techlabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // copyrightlabel
            // 
            this.copyrightlabel.Location = new System.Drawing.Point(5, 302);
            this.copyrightlabel.Name = "copyrightlabel";
            this.copyrightlabel.Size = new System.Drawing.Size(140, 25);
            this.copyrightlabel.TabIndex = 8;
            this.copyrightlabel.Text = "© 2026 All Rights Reserved";
            this.copyrightlabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // closebutton
            // 
            this.closebutton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.closebutton.Location = new System.Drawing.Point(390, 300);
            this.closebutton.Name = "closebutton";
            this.closebutton.Size = new System.Drawing.Size(75, 25);
            this.closebutton.TabIndex = 9;
            this.closebutton.Text = "Close";
            this.closebutton.UseVisualStyleBackColor = true;
            this.closebutton.Click += new System.EventHandler(this.closebutton_Click);
            // 
            // AboutForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 331);
            this.Controls.Add(this.closebutton);
            this.Controls.Add(this.copyrightlabel);
            this.Controls.Add(this.techlabel);
            this.Controls.Add(this.developlabel);
            this.Controls.Add(this.versionlabel);
            this.Controls.Add(this.descriptionlabel);
            this.Controls.Add(this.headinglabel);
            this.Controls.Add(this.mainlogo);
            this.Name = "AboutForm";
            this.Text = "About";
            ((System.ComponentModel.ISupportInitialize)(this.mainlogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox mainlogo;
        private System.Windows.Forms.Label headinglabel;
        private System.Windows.Forms.Label descriptionlabel;
        private System.Windows.Forms.Label versionlabel;
        private System.Windows.Forms.Label developlabel;
        private System.Windows.Forms.Label techlabel;
        private System.Windows.Forms.Label copyrightlabel;
        private System.Windows.Forms.Button closebutton;
    }
}