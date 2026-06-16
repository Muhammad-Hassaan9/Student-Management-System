namespace Visual_Basic_Assignment
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.headinglabel = new System.Windows.Forms.Label();
            this.mainlogo = new System.Windows.Forms.PictureBox();
            this.usernamelabel = new System.Windows.Forms.Label();
            this.Passwordlabel = new System.Windows.Forms.Label();
            this.usernametextBox = new System.Windows.Forms.TextBox();
            this.passwordtextBox = new System.Windows.Forms.TextBox();
            this.remembermecheckBox = new System.Windows.Forms.CheckBox();
            this.loginbutton = new System.Windows.Forms.Button();
            this.cancelbutton = new System.Windows.Forms.Button();
            this.newuserlabel = new System.Windows.Forms.LinkLabel();
            this.userlogo = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.mainlogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.userlogo)).BeginInit();
            this.SuspendLayout();
            // 
            // headinglabel
            // 
            this.headinglabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headinglabel.ForeColor = System.Drawing.Color.DarkBlue;
            this.headinglabel.Location = new System.Drawing.Point(12, 20);
            this.headinglabel.Name = "headinglabel";
            this.headinglabel.Size = new System.Drawing.Size(560, 23);
            this.headinglabel.TabIndex = 0;
            this.headinglabel.Text = "STUDENT MANAGEMENT SYSTEM";
            this.headinglabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // mainlogo
            // 
            this.mainlogo.Image = ((System.Drawing.Image)(resources.GetObject("mainlogo.Image")));
            this.mainlogo.Location = new System.Drawing.Point(12, 67);
            this.mainlogo.Name = "mainlogo";
            this.mainlogo.Size = new System.Drawing.Size(160, 160);
            this.mainlogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.mainlogo.TabIndex = 1;
            this.mainlogo.TabStop = false;
            // 
            // usernamelabel
            // 
            this.usernamelabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usernamelabel.Location = new System.Drawing.Point(212, 103);
            this.usernamelabel.Name = "usernamelabel";
            this.usernamelabel.Size = new System.Drawing.Size(84, 20);
            this.usernamelabel.TabIndex = 2;
            this.usernamelabel.Text = "User Name:";
            this.usernamelabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Passwordlabel
            // 
            this.Passwordlabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Passwordlabel.Location = new System.Drawing.Point(212, 153);
            this.Passwordlabel.Name = "Passwordlabel";
            this.Passwordlabel.Size = new System.Drawing.Size(84, 20);
            this.Passwordlabel.TabIndex = 3;
            this.Passwordlabel.Text = "Password:";
            this.Passwordlabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // usernametextBox
            // 
            this.usernametextBox.Location = new System.Drawing.Point(296, 103);
            this.usernametextBox.Name = "usernametextBox";
            this.usernametextBox.Size = new System.Drawing.Size(197, 20);
            this.usernametextBox.TabIndex = 4;
            // 
            // passwordtextBox
            // 
            this.passwordtextBox.Location = new System.Drawing.Point(296, 153);
            this.passwordtextBox.Name = "passwordtextBox";
            this.passwordtextBox.Size = new System.Drawing.Size(197, 20);
            this.passwordtextBox.TabIndex = 5;
            this.passwordtextBox.UseSystemPasswordChar = true;
            // 
            // remembermecheckBox
            // 
            this.remembermecheckBox.AutoSize = true;
            this.remembermecheckBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.remembermecheckBox.Location = new System.Drawing.Point(215, 194);
            this.remembermecheckBox.Name = "remembermecheckBox";
            this.remembermecheckBox.Size = new System.Drawing.Size(110, 19);
            this.remembermecheckBox.TabIndex = 6;
            this.remembermecheckBox.Text = "Remember Me";
            this.remembermecheckBox.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.remembermecheckBox.UseVisualStyleBackColor = true;
            this.remembermecheckBox.CheckedChanged += new System.EventHandler(this.remembermecheckBox_CheckedChanged);
            // 
            // loginbutton
            // 
            this.loginbutton.BackColor = System.Drawing.Color.RoyalBlue;
            this.loginbutton.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.loginbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginbutton.ForeColor = System.Drawing.Color.White;
            this.loginbutton.Location = new System.Drawing.Point(296, 236);
            this.loginbutton.Name = "loginbutton";
            this.loginbutton.Size = new System.Drawing.Size(90, 30);
            this.loginbutton.TabIndex = 7;
            this.loginbutton.Text = "Login";
            this.loginbutton.UseVisualStyleBackColor = false;
            this.loginbutton.Click += new System.EventHandler(this.loginbutton_Click);
            // 
            // cancelbutton
            // 
            this.cancelbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancelbutton.Location = new System.Drawing.Point(403, 236);
            this.cancelbutton.Name = "cancelbutton";
            this.cancelbutton.Size = new System.Drawing.Size(90, 30);
            this.cancelbutton.TabIndex = 8;
            this.cancelbutton.Text = "Cancel";
            this.cancelbutton.UseVisualStyleBackColor = true;
            this.cancelbutton.Click += new System.EventHandler(this.cancelbutton_Click);
            // 
            // newuserlabel
            // 
            this.newuserlabel.AutoSize = true;
            this.newuserlabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.newuserlabel.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.newuserlabel.Location = new System.Drawing.Point(110, 308);
            this.newuserlabel.Name = "newuserlabel";
            this.newuserlabel.Size = new System.Drawing.Size(147, 15);
            this.newuserlabel.TabIndex = 9;
            this.newuserlabel.TabStop = true;
            this.newuserlabel.Text = "New User? Register Here";
            this.newuserlabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.newuserlabel_LinkClicked);
            // 
            // userlogo
            // 
            this.userlogo.Image = ((System.Drawing.Image)(resources.GetObject("userlogo.Image")));
            this.userlogo.Location = new System.Drawing.Point(60, 300);
            this.userlogo.Name = "userlogo";
            this.userlogo.Size = new System.Drawing.Size(40, 30);
            this.userlogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.userlogo.TabIndex = 10;
            this.userlogo.TabStop = false;
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 361);
            this.Controls.Add(this.userlogo);
            this.Controls.Add(this.newuserlabel);
            this.Controls.Add(this.cancelbutton);
            this.Controls.Add(this.loginbutton);
            this.Controls.Add(this.remembermecheckBox);
            this.Controls.Add(this.passwordtextBox);
            this.Controls.Add(this.usernametextBox);
            this.Controls.Add(this.Passwordlabel);
            this.Controls.Add(this.usernamelabel);
            this.Controls.Add(this.mainlogo);
            this.Controls.Add(this.headinglabel);
            this.Name = "LoginForm";
            this.Text = " Login";
            this.Load += new System.EventHandler(this.LoginForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.mainlogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.userlogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label headinglabel;
        private System.Windows.Forms.PictureBox mainlogo;
        private System.Windows.Forms.Label usernamelabel;
        private System.Windows.Forms.Label Passwordlabel;
        private System.Windows.Forms.TextBox usernametextBox;
        private System.Windows.Forms.TextBox passwordtextBox;
        private System.Windows.Forms.CheckBox remembermecheckBox;
        private System.Windows.Forms.Button loginbutton;
        private System.Windows.Forms.Button cancelbutton;
        private System.Windows.Forms.LinkLabel newuserlabel;
        private System.Windows.Forms.PictureBox userlogo;
    }
}

