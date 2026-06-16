namespace Visual_Basic_Assignment
{
    partial class StudentForm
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
            this.studentinfogroupBox = new System.Windows.Forms.GroupBox();
            this.agetextBox = new System.Windows.Forms.TextBox();
            this.addresstextBox = new System.Windows.Forms.TextBox();
            this.addresslabel = new System.Windows.Forms.Label();
            this.degreecomboBox = new System.Windows.Forms.ComboBox();
            this.degreelabel = new System.Windows.Forms.Label();
            this.emailtextBox = new System.Windows.Forms.TextBox();
            this.emaillabel = new System.Windows.Forms.Label();
            this.phonetextBox = new System.Windows.Forms.TextBox();
            this.phonenumberlabel = new System.Windows.Forms.Label();
            this.agelabel = new System.Windows.Forms.Label();
            this.gendergroupBox = new System.Windows.Forms.GroupBox();
            this.nottosayradioButton = new System.Windows.Forms.RadioButton();
            this.femaleradioButton = new System.Windows.Forms.RadioButton();
            this.maleradioButton = new System.Windows.Forms.RadioButton();
            this.fullnametextBox = new System.Windows.Forms.TextBox();
            this.fullnamelabel = new System.Windows.Forms.Label();
            this.buttonspanel = new System.Windows.Forms.Panel();
            this.closebutton = new System.Windows.Forms.Button();
            this.addbutton = new System.Windows.Forms.Button();
            this.clearbutton = new System.Windows.Forms.Button();
            this.updatebutton = new System.Windows.Forms.Button();
            this.deletebutton = new System.Windows.Forms.Button();
            this.regnotextBox = new System.Windows.Forms.TextBox();
            this.regnolabel = new System.Windows.Forms.Label();
            this.studentinfogroupBox.SuspendLayout();
            this.gendergroupBox.SuspendLayout();
            this.buttonspanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // studentinfogroupBox
            // 
            this.studentinfogroupBox.Controls.Add(this.regnotextBox);
            this.studentinfogroupBox.Controls.Add(this.regnolabel);
            this.studentinfogroupBox.Controls.Add(this.agetextBox);
            this.studentinfogroupBox.Controls.Add(this.addresstextBox);
            this.studentinfogroupBox.Controls.Add(this.addresslabel);
            this.studentinfogroupBox.Controls.Add(this.degreecomboBox);
            this.studentinfogroupBox.Controls.Add(this.degreelabel);
            this.studentinfogroupBox.Controls.Add(this.emailtextBox);
            this.studentinfogroupBox.Controls.Add(this.emaillabel);
            this.studentinfogroupBox.Controls.Add(this.phonetextBox);
            this.studentinfogroupBox.Controls.Add(this.phonenumberlabel);
            this.studentinfogroupBox.Controls.Add(this.agelabel);
            this.studentinfogroupBox.Controls.Add(this.gendergroupBox);
            this.studentinfogroupBox.Controls.Add(this.fullnametextBox);
            this.studentinfogroupBox.Controls.Add(this.fullnamelabel);
            this.studentinfogroupBox.Location = new System.Drawing.Point(15, 15);
            this.studentinfogroupBox.Name = "studentinfogroupBox";
            this.studentinfogroupBox.Size = new System.Drawing.Size(700, 290);
            this.studentinfogroupBox.TabIndex = 0;
            this.studentinfogroupBox.TabStop = false;
            this.studentinfogroupBox.Text = "Student Information";
            // 
            // agetextBox
            // 
            this.agetextBox.Location = new System.Drawing.Point(300, 126);
            this.agetextBox.Name = "agetextBox";
            this.agetextBox.Size = new System.Drawing.Size(200, 20);
            this.agetextBox.TabIndex = 15;
            // 
            // addresstextBox
            // 
            this.addresstextBox.Location = new System.Drawing.Point(300, 231);
            this.addresstextBox.Multiline = true;
            this.addresstextBox.Name = "addresstextBox";
            this.addresstextBox.Size = new System.Drawing.Size(200, 20);
            this.addresstextBox.TabIndex = 14;
            // 
            // addresslabel
            // 
            this.addresslabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.addresslabel.Location = new System.Drawing.Point(150, 231);
            this.addresslabel.Name = "addresslabel";
            this.addresslabel.Size = new System.Drawing.Size(150, 20);
            this.addresslabel.TabIndex = 13;
            this.addresslabel.Text = "Address:";
            this.addresslabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // degreecomboBox
            // 
            this.degreecomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.degreecomboBox.FormattingEnabled = true;
            this.degreecomboBox.Items.AddRange(new object[] {
            "BSCS",
            "BSSE",
            "BSIT",
            "BSAI",
            "BSDS",
            "BSBI"});
            this.degreecomboBox.Location = new System.Drawing.Point(300, 204);
            this.degreecomboBox.Name = "degreecomboBox";
            this.degreecomboBox.Size = new System.Drawing.Size(200, 21);
            this.degreecomboBox.TabIndex = 12;
            // 
            // degreelabel
            // 
            this.degreelabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.degreelabel.Location = new System.Drawing.Point(150, 204);
            this.degreelabel.Name = "degreelabel";
            this.degreelabel.Size = new System.Drawing.Size(150, 21);
            this.degreelabel.TabIndex = 11;
            this.degreelabel.Text = "Degree:";
            this.degreelabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // emailtextBox
            // 
            this.emailtextBox.Location = new System.Drawing.Point(300, 178);
            this.emailtextBox.Name = "emailtextBox";
            this.emailtextBox.Size = new System.Drawing.Size(200, 20);
            this.emailtextBox.TabIndex = 10;
            // 
            // emaillabel
            // 
            this.emaillabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.emaillabel.Location = new System.Drawing.Point(150, 178);
            this.emaillabel.Name = "emaillabel";
            this.emaillabel.Size = new System.Drawing.Size(150, 20);
            this.emaillabel.TabIndex = 9;
            this.emaillabel.Text = "Email:";
            this.emaillabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // phonetextBox
            // 
            this.phonetextBox.Location = new System.Drawing.Point(300, 152);
            this.phonetextBox.Name = "phonetextBox";
            this.phonetextBox.Size = new System.Drawing.Size(200, 20);
            this.phonetextBox.TabIndex = 8;
            // 
            // phonenumberlabel
            // 
            this.phonenumberlabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.phonenumberlabel.Location = new System.Drawing.Point(150, 152);
            this.phonenumberlabel.Name = "phonenumberlabel";
            this.phonenumberlabel.Size = new System.Drawing.Size(150, 20);
            this.phonenumberlabel.TabIndex = 7;
            this.phonenumberlabel.Text = "Phone No:";
            this.phonenumberlabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // agelabel
            // 
            this.agelabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.agelabel.Location = new System.Drawing.Point(150, 126);
            this.agelabel.Name = "agelabel";
            this.agelabel.Size = new System.Drawing.Size(150, 20);
            this.agelabel.TabIndex = 5;
            this.agelabel.Text = "Age:";
            this.agelabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gendergroupBox
            // 
            this.gendergroupBox.Controls.Add(this.nottosayradioButton);
            this.gendergroupBox.Controls.Add(this.femaleradioButton);
            this.gendergroupBox.Controls.Add(this.maleradioButton);
            this.gendergroupBox.Location = new System.Drawing.Point(150, 74);
            this.gendergroupBox.Name = "gendergroupBox";
            this.gendergroupBox.Size = new System.Drawing.Size(350, 46);
            this.gendergroupBox.TabIndex = 4;
            this.gendergroupBox.TabStop = false;
            this.gendergroupBox.Text = "Gender";
            // 
            // nottosayradioButton
            // 
            this.nottosayradioButton.AutoSize = true;
            this.nottosayradioButton.Location = new System.Drawing.Point(164, 20);
            this.nottosayradioButton.Name = "nottosayradioButton";
            this.nottosayradioButton.Size = new System.Drawing.Size(110, 17);
            this.nottosayradioButton.TabIndex = 2;
            this.nottosayradioButton.TabStop = true;
            this.nottosayradioButton.Text = "Prefer Not To Say";
            this.nottosayradioButton.UseVisualStyleBackColor = true;
            // 
            // femaleradioButton
            // 
            this.femaleradioButton.AutoSize = true;
            this.femaleradioButton.Location = new System.Drawing.Point(99, 20);
            this.femaleradioButton.Name = "femaleradioButton";
            this.femaleradioButton.Size = new System.Drawing.Size(59, 17);
            this.femaleradioButton.TabIndex = 1;
            this.femaleradioButton.TabStop = true;
            this.femaleradioButton.Text = "Female";
            this.femaleradioButton.UseVisualStyleBackColor = true;
            // 
            // maleradioButton
            // 
            this.maleradioButton.AutoSize = true;
            this.maleradioButton.Location = new System.Drawing.Point(45, 20);
            this.maleradioButton.Name = "maleradioButton";
            this.maleradioButton.Size = new System.Drawing.Size(48, 17);
            this.maleradioButton.TabIndex = 0;
            this.maleradioButton.TabStop = true;
            this.maleradioButton.Text = "Male";
            this.maleradioButton.UseVisualStyleBackColor = true;
            // 
            // fullnametextBox
            // 
            this.fullnametextBox.Location = new System.Drawing.Point(300, 22);
            this.fullnametextBox.Name = "fullnametextBox";
            this.fullnametextBox.Size = new System.Drawing.Size(200, 20);
            this.fullnametextBox.TabIndex = 3;
            // 
            // fullnamelabel
            // 
            this.fullnamelabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.fullnamelabel.Location = new System.Drawing.Point(150, 22);
            this.fullnamelabel.Name = "fullnamelabel";
            this.fullnamelabel.Size = new System.Drawing.Size(150, 20);
            this.fullnamelabel.TabIndex = 2;
            this.fullnamelabel.Text = "Full Name:";
            this.fullnamelabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonspanel
            // 
            this.buttonspanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.buttonspanel.Controls.Add(this.closebutton);
            this.buttonspanel.Controls.Add(this.addbutton);
            this.buttonspanel.Controls.Add(this.clearbutton);
            this.buttonspanel.Controls.Add(this.updatebutton);
            this.buttonspanel.Controls.Add(this.deletebutton);
            this.buttonspanel.Location = new System.Drawing.Point(772, 15);
            this.buttonspanel.Name = "buttonspanel";
            this.buttonspanel.Size = new System.Drawing.Size(100, 270);
            this.buttonspanel.TabIndex = 1;
            // 
            // closebutton
            // 
            this.closebutton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.closebutton.Location = new System.Drawing.Point(11, 233);
            this.closebutton.Name = "closebutton";
            this.closebutton.Size = new System.Drawing.Size(75, 25);
            this.closebutton.TabIndex = 6;
            this.closebutton.Text = "Close";
            this.closebutton.UseVisualStyleBackColor = true;
            this.closebutton.Click += new System.EventHandler(this.closebutton_Click);
            // 
            // addbutton
            // 
            this.addbutton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addbutton.Location = new System.Drawing.Point(11, 19);
            this.addbutton.Name = "addbutton";
            this.addbutton.Size = new System.Drawing.Size(75, 25);
            this.addbutton.TabIndex = 2;
            this.addbutton.Text = "Add";
            this.addbutton.UseVisualStyleBackColor = true;
            // 
            // clearbutton
            // 
            this.clearbutton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clearbutton.Location = new System.Drawing.Point(11, 180);
            this.clearbutton.Name = "clearbutton";
            this.clearbutton.Size = new System.Drawing.Size(75, 25);
            this.clearbutton.TabIndex = 5;
            this.clearbutton.Text = "Clear";
            this.clearbutton.UseVisualStyleBackColor = true;
            this.clearbutton.Click += new System.EventHandler(this.clearbutton_Click);
            // 
            // updatebutton
            // 
            this.updatebutton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updatebutton.Location = new System.Drawing.Point(11, 76);
            this.updatebutton.Name = "updatebutton";
            this.updatebutton.Size = new System.Drawing.Size(75, 25);
            this.updatebutton.TabIndex = 3;
            this.updatebutton.Text = "Update";
            this.updatebutton.UseVisualStyleBackColor = true;
            this.updatebutton.Click += new System.EventHandler(this.updatebutton_Click);
            // 
            // deletebutton
            // 
            this.deletebutton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deletebutton.Location = new System.Drawing.Point(11, 128);
            this.deletebutton.Name = "deletebutton";
            this.deletebutton.Size = new System.Drawing.Size(75, 25);
            this.deletebutton.TabIndex = 4;
            this.deletebutton.Text = "Delete";
            this.deletebutton.UseVisualStyleBackColor = true;
            this.deletebutton.Click += new System.EventHandler(this.deletebutton_Click);
            // 
            // regnotextBox
            // 
            this.regnotextBox.Location = new System.Drawing.Point(300, 48);
            this.regnotextBox.Name = "regnotextBox";
            this.regnotextBox.Size = new System.Drawing.Size(200, 20);
            this.regnotextBox.TabIndex = 17;
            // 
            // regnolabel
            // 
            this.regnolabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.regnolabel.Location = new System.Drawing.Point(150, 48);
            this.regnolabel.Name = "regnolabel";
            this.regnolabel.Size = new System.Drawing.Size(150, 20);
            this.regnolabel.TabIndex = 16;
            this.regnolabel.Text = "Reg.No:";
            this.regnolabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // StudentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 361);
            this.Controls.Add(this.buttonspanel);
            this.Controls.Add(this.studentinfogroupBox);
            this.Name = "StudentForm";
            this.Text = "Students";
            this.studentinfogroupBox.ResumeLayout(false);
            this.studentinfogroupBox.PerformLayout();
            this.gendergroupBox.ResumeLayout(false);
            this.gendergroupBox.PerformLayout();
            this.buttonspanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox studentinfogroupBox;
        private System.Windows.Forms.GroupBox gendergroupBox;
        private System.Windows.Forms.TextBox fullnametextBox;
        private System.Windows.Forms.Label fullnamelabel;
        private System.Windows.Forms.ComboBox degreecomboBox;
        private System.Windows.Forms.Label degreelabel;
        private System.Windows.Forms.TextBox emailtextBox;
        private System.Windows.Forms.Label emaillabel;
        private System.Windows.Forms.TextBox phonetextBox;
        private System.Windows.Forms.Label phonenumberlabel;
        private System.Windows.Forms.Label agelabel;
        private System.Windows.Forms.RadioButton nottosayradioButton;
        private System.Windows.Forms.RadioButton femaleradioButton;
        private System.Windows.Forms.RadioButton maleradioButton;
        private System.Windows.Forms.TextBox addresstextBox;
        private System.Windows.Forms.Label addresslabel;
        private System.Windows.Forms.TextBox agetextBox;
        private System.Windows.Forms.Panel buttonspanel;
        private System.Windows.Forms.Button addbutton;
        private System.Windows.Forms.Button clearbutton;
        private System.Windows.Forms.Button updatebutton;
        private System.Windows.Forms.Button deletebutton;
        private System.Windows.Forms.Button closebutton;
        private System.Windows.Forms.TextBox regnotextBox;
        private System.Windows.Forms.Label regnolabel;
    }
}