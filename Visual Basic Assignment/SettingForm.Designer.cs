namespace Visual_Basic_Assignment
{
    partial class SettingForm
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
            this.fullnamelabel = new System.Windows.Forms.Label();
            this.fullnametextBox = new System.Windows.Forms.TextBox();
            this.profilegroupBox = new System.Windows.Forms.GroupBox();
            this.updatepfbutton = new System.Windows.Forms.Button();
            this.emaillabel = new System.Windows.Forms.Label();
            this.emailtextBox = new System.Windows.Forms.TextBox();
            this.usernamelabel = new System.Windows.Forms.Label();
            this.usernametextBox = new System.Windows.Forms.TextBox();
            this.passwordgroupBox = new System.Windows.Forms.GroupBox();
            this.updatepassbutton = new System.Windows.Forms.Button();
            this.confirmpasslabel = new System.Windows.Forms.Label();
            this.confirmpasstextBox = new System.Windows.Forms.TextBox();
            this.newpasslabel = new System.Windows.Forms.Label();
            this.newpasstextBox = new System.Windows.Forms.TextBox();
            this.currentpasslabel = new System.Windows.Forms.Label();
            this.currentpasstextBox = new System.Windows.Forms.TextBox();
            this.closebutton = new System.Windows.Forms.Button();
            this.profilegroupBox.SuspendLayout();
            this.passwordgroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // fullnamelabel
            // 
            this.fullnamelabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.fullnamelabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fullnamelabel.Location = new System.Drawing.Point(85, 20);
            this.fullnamelabel.Name = "fullnamelabel";
            this.fullnamelabel.Size = new System.Drawing.Size(100, 20);
            this.fullnamelabel.TabIndex = 0;
            this.fullnamelabel.Text = "Full Name:";
            this.fullnamelabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // fullnametextBox
            // 
            this.fullnametextBox.Location = new System.Drawing.Point(185, 20);
            this.fullnametextBox.Name = "fullnametextBox";
            this.fullnametextBox.Size = new System.Drawing.Size(210, 20);
            this.fullnametextBox.TabIndex = 1;
            // 
            // profilegroupBox
            // 
            this.profilegroupBox.Controls.Add(this.updatepfbutton);
            this.profilegroupBox.Controls.Add(this.emaillabel);
            this.profilegroupBox.Controls.Add(this.emailtextBox);
            this.profilegroupBox.Controls.Add(this.usernamelabel);
            this.profilegroupBox.Controls.Add(this.usernametextBox);
            this.profilegroupBox.Controls.Add(this.fullnamelabel);
            this.profilegroupBox.Controls.Add(this.fullnametextBox);
            this.profilegroupBox.Location = new System.Drawing.Point(60, 35);
            this.profilegroupBox.Name = "profilegroupBox";
            this.profilegroupBox.Size = new System.Drawing.Size(440, 170);
            this.profilegroupBox.TabIndex = 2;
            this.profilegroupBox.TabStop = false;
            this.profilegroupBox.Text = "Profile Settings";
            // 
            // updatepfbutton
            // 
            this.updatepfbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updatepfbutton.Location = new System.Drawing.Point(315, 130);
            this.updatepfbutton.Name = "updatepfbutton";
            this.updatepfbutton.Size = new System.Drawing.Size(100, 30);
            this.updatepfbutton.TabIndex = 6;
            this.updatepfbutton.Text = "Update Profile";
            this.updatepfbutton.UseVisualStyleBackColor = true;
            this.updatepfbutton.Click += new System.EventHandler(this.updatepfbutton_Click);
            // 
            // emaillabel
            // 
            this.emaillabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.emaillabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emaillabel.Location = new System.Drawing.Point(85, 90);
            this.emaillabel.Name = "emaillabel";
            this.emaillabel.Size = new System.Drawing.Size(100, 20);
            this.emaillabel.TabIndex = 4;
            this.emaillabel.Text = "Email:";
            this.emaillabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // emailtextBox
            // 
            this.emailtextBox.Location = new System.Drawing.Point(185, 90);
            this.emailtextBox.Name = "emailtextBox";
            this.emailtextBox.Size = new System.Drawing.Size(210, 20);
            this.emailtextBox.TabIndex = 5;
            // 
            // usernamelabel
            // 
            this.usernamelabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.usernamelabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usernamelabel.Location = new System.Drawing.Point(85, 55);
            this.usernamelabel.Name = "usernamelabel";
            this.usernamelabel.Size = new System.Drawing.Size(100, 20);
            this.usernamelabel.TabIndex = 2;
            this.usernamelabel.Text = "Username:";
            this.usernamelabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // usernametextBox
            // 
            this.usernametextBox.Location = new System.Drawing.Point(185, 55);
            this.usernametextBox.Name = "usernametextBox";
            this.usernametextBox.Size = new System.Drawing.Size(210, 20);
            this.usernametextBox.TabIndex = 3;
            // 
            // passwordgroupBox
            // 
            this.passwordgroupBox.Controls.Add(this.updatepassbutton);
            this.passwordgroupBox.Controls.Add(this.confirmpasslabel);
            this.passwordgroupBox.Controls.Add(this.confirmpasstextBox);
            this.passwordgroupBox.Controls.Add(this.newpasslabel);
            this.passwordgroupBox.Controls.Add(this.newpasstextBox);
            this.passwordgroupBox.Controls.Add(this.currentpasslabel);
            this.passwordgroupBox.Controls.Add(this.currentpasstextBox);
            this.passwordgroupBox.Location = new System.Drawing.Point(60, 220);
            this.passwordgroupBox.Name = "passwordgroupBox";
            this.passwordgroupBox.Size = new System.Drawing.Size(440, 170);
            this.passwordgroupBox.TabIndex = 3;
            this.passwordgroupBox.TabStop = false;
            this.passwordgroupBox.Text = "Password Settings";
            // 
            // updatepassbutton
            // 
            this.updatepassbutton.Location = new System.Drawing.Point(315, 130);
            this.updatepassbutton.Name = "updatepassbutton";
            this.updatepassbutton.Size = new System.Drawing.Size(100, 30);
            this.updatepassbutton.TabIndex = 12;
            this.updatepassbutton.Text = "Update Password";
            this.updatepassbutton.UseVisualStyleBackColor = true;
            this.updatepassbutton.Click += new System.EventHandler(this.updatepassbutton_Click);
            // 
            // confirmpasslabel
            // 
            this.confirmpasslabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.confirmpasslabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.confirmpasslabel.Location = new System.Drawing.Point(70, 100);
            this.confirmpasslabel.Name = "confirmpasslabel";
            this.confirmpasslabel.Size = new System.Drawing.Size(115, 20);
            this.confirmpasslabel.TabIndex = 10;
            this.confirmpasslabel.Text = "Confirm Password:";
            this.confirmpasslabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // confirmpasstextBox
            // 
            this.confirmpasstextBox.Location = new System.Drawing.Point(185, 100);
            this.confirmpasstextBox.Name = "confirmpasstextBox";
            this.confirmpasstextBox.Size = new System.Drawing.Size(210, 20);
            this.confirmpasstextBox.TabIndex = 11;
            this.confirmpasstextBox.UseSystemPasswordChar = true;
            // 
            // newpasslabel
            // 
            this.newpasslabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.newpasslabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.newpasslabel.Location = new System.Drawing.Point(70, 65);
            this.newpasslabel.Name = "newpasslabel";
            this.newpasslabel.Size = new System.Drawing.Size(115, 20);
            this.newpasslabel.TabIndex = 8;
            this.newpasslabel.Text = "New Password:";
            this.newpasslabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // newpasstextBox
            // 
            this.newpasstextBox.Location = new System.Drawing.Point(185, 65);
            this.newpasstextBox.Name = "newpasstextBox";
            this.newpasstextBox.Size = new System.Drawing.Size(210, 20);
            this.newpasstextBox.TabIndex = 9;
            this.newpasstextBox.UseSystemPasswordChar = true;
            // 
            // currentpasslabel
            // 
            this.currentpasslabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.currentpasslabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.currentpasslabel.Location = new System.Drawing.Point(70, 30);
            this.currentpasslabel.Name = "currentpasslabel";
            this.currentpasslabel.Size = new System.Drawing.Size(115, 20);
            this.currentpasslabel.TabIndex = 6;
            this.currentpasslabel.Text = "Current Password:";
            this.currentpasslabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // currentpasstextBox
            // 
            this.currentpasstextBox.Location = new System.Drawing.Point(185, 30);
            this.currentpasstextBox.Name = "currentpasstextBox";
            this.currentpasstextBox.Size = new System.Drawing.Size(210, 20);
            this.currentpasstextBox.TabIndex = 7;
            this.currentpasstextBox.UseSystemPasswordChar = true;
            // 
            // closebutton
            // 
            this.closebutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.closebutton.Location = new System.Drawing.Point(460, 410);
            this.closebutton.Name = "closebutton";
            this.closebutton.Size = new System.Drawing.Size(80, 30);
            this.closebutton.TabIndex = 4;
            this.closebutton.Text = "Close";
            this.closebutton.UseVisualStyleBackColor = true;
            this.closebutton.Click += new System.EventHandler(this.closebutton_Click);
            // 
            // SettingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 461);
            this.Controls.Add(this.closebutton);
            this.Controls.Add(this.passwordgroupBox);
            this.Controls.Add(this.profilegroupBox);
            this.Name = "SettingForm";
            this.Text = "Setting";
            this.Load += new System.EventHandler(this.SettingForm_Load);
            this.profilegroupBox.ResumeLayout(false);
            this.profilegroupBox.PerformLayout();
            this.passwordgroupBox.ResumeLayout(false);
            this.passwordgroupBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label fullnamelabel;
        private System.Windows.Forms.TextBox fullnametextBox;
        private System.Windows.Forms.GroupBox profilegroupBox;
        private System.Windows.Forms.GroupBox passwordgroupBox;
        private System.Windows.Forms.Label emaillabel;
        private System.Windows.Forms.TextBox emailtextBox;
        private System.Windows.Forms.Label usernamelabel;
        private System.Windows.Forms.TextBox usernametextBox;
        private System.Windows.Forms.Label confirmpasslabel;
        private System.Windows.Forms.TextBox confirmpasstextBox;
        private System.Windows.Forms.Label newpasslabel;
        private System.Windows.Forms.TextBox newpasstextBox;
        private System.Windows.Forms.Label currentpasslabel;
        private System.Windows.Forms.TextBox currentpasstextBox;
        private System.Windows.Forms.Button updatepfbutton;
        private System.Windows.Forms.Button updatepassbutton;
        private System.Windows.Forms.Button closebutton;
    }
}