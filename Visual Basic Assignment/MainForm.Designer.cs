namespace Visual_Basic_Assignment
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.menubar = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.buttonspanel = new System.Windows.Forms.Panel();
            this.exitbutton = new System.Windows.Forms.Button();
            this.panelline = new System.Windows.Forms.Panel();
            this.aboutbutton = new System.Windows.Forms.Button();
            this.settingbutton = new System.Windows.Forms.Button();
            this.notepadbutton = new System.Windows.Forms.Button();
            this.markscalculatorbutton = new System.Windows.Forms.Button();
            this.feecalculatorbutton = new System.Windows.Forms.Button();
            this.studentsbutton = new System.Windows.Forms.Button();
            this.welcomelabel = new System.Windows.Forms.Label();
            this.mainwelcomelabel = new System.Windows.Forms.Label();
            this.statusbar = new System.Windows.Forms.StatusStrip();
            this.clockLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.dateBox = new System.Windows.Forms.GroupBox();
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.notesBox = new System.Windows.Forms.GroupBox();
            this.notestextbox = new System.Windows.Forms.RichTextBox();
            this.welcomeheadinglabel = new System.Windows.Forms.Label();
            this.timeLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.loginasLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.loginasvalueLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.DateLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.menubar.SuspendLayout();
            this.buttonspanel.SuspendLayout();
            this.statusbar.SuspendLayout();
            this.dateBox.SuspendLayout();
            this.notesBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // menubar
            // 
            this.menubar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.viewToolStripMenuItem,
            this.toolsToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menubar.Location = new System.Drawing.Point(0, 0);
            this.menubar.Name = "menubar";
            this.menubar.Size = new System.Drawing.Size(684, 24);
            this.menubar.TabIndex = 0;
            this.menubar.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.saveAsToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.openToolStripMenuItem.Text = "Open";
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.saveToolStripMenuItem.Text = "Save";
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.saveAsToolStripMenuItem.Text = "Save As";
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.viewToolStripMenuItem.Text = "&View";
            // 
            // toolsToolStripMenuItem
            // 
            this.toolsToolStripMenuItem.Name = "toolsToolStripMenuItem";
            this.toolsToolStripMenuItem.Size = new System.Drawing.Size(46, 20);
            this.toolsToolStripMenuItem.Text = "Tools";
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "&Help";
            // 
            // buttonspanel
            // 
            this.buttonspanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.buttonspanel.Controls.Add(this.exitbutton);
            this.buttonspanel.Controls.Add(this.panelline);
            this.buttonspanel.Controls.Add(this.aboutbutton);
            this.buttonspanel.Controls.Add(this.settingbutton);
            this.buttonspanel.Controls.Add(this.notepadbutton);
            this.buttonspanel.Controls.Add(this.markscalculatorbutton);
            this.buttonspanel.Controls.Add(this.feecalculatorbutton);
            this.buttonspanel.Controls.Add(this.studentsbutton);
            this.buttonspanel.Location = new System.Drawing.Point(0, 25);
            this.buttonspanel.Name = "buttonspanel";
            this.buttonspanel.Size = new System.Drawing.Size(684, 80);
            this.buttonspanel.TabIndex = 1;
            // 
            // exitbutton
            // 
            this.exitbutton.FlatAppearance.BorderSize = 0;
            this.exitbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exitbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exitbutton.Image = ((System.Drawing.Image)(resources.GetObject("exitbutton.Image")));
            this.exitbutton.Location = new System.Drawing.Point(550, 10);
            this.exitbutton.Name = "exitbutton";
            this.exitbutton.Size = new System.Drawing.Size(46, 60);
            this.exitbutton.TabIndex = 6;
            this.exitbutton.Text = "         Exit";
            this.exitbutton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.exitbutton.UseVisualStyleBackColor = true;
            this.exitbutton.Click += new System.EventHandler(this.exitbutton_Click);
            // 
            // panelline
            // 
            this.panelline.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelline.Enabled = false;
            this.panelline.Location = new System.Drawing.Point(530, 0);
            this.panelline.Name = "panelline";
            this.panelline.Size = new System.Drawing.Size(2, 80);
            this.panelline.TabIndex = 2;
            // 
            // aboutbutton
            // 
            this.aboutbutton.FlatAppearance.BorderSize = 0;
            this.aboutbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.aboutbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.aboutbutton.Image = ((System.Drawing.Image)(resources.GetObject("aboutbutton.Image")));
            this.aboutbutton.Location = new System.Drawing.Point(470, 10);
            this.aboutbutton.Name = "aboutbutton";
            this.aboutbutton.Size = new System.Drawing.Size(46, 60);
            this.aboutbutton.TabIndex = 5;
            this.aboutbutton.Text = "         About";
            this.aboutbutton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.aboutbutton.UseVisualStyleBackColor = true;
            this.aboutbutton.Click += new System.EventHandler(this.aboutbutton_Click);
            // 
            // settingbutton
            // 
            this.settingbutton.FlatAppearance.BorderSize = 0;
            this.settingbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.settingbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.settingbutton.Image = ((System.Drawing.Image)(resources.GetObject("settingbutton.Image")));
            this.settingbutton.Location = new System.Drawing.Point(390, 10);
            this.settingbutton.Name = "settingbutton";
            this.settingbutton.Size = new System.Drawing.Size(62, 60);
            this.settingbutton.TabIndex = 4;
            this.settingbutton.Text = "         Settings";
            this.settingbutton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.settingbutton.UseVisualStyleBackColor = true;
            this.settingbutton.Click += new System.EventHandler(this.settingbutton_Click);
            // 
            // notepadbutton
            // 
            this.notepadbutton.FlatAppearance.BorderSize = 0;
            this.notepadbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.notepadbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notepadbutton.Image = ((System.Drawing.Image)(resources.GetObject("notepadbutton.Image")));
            this.notepadbutton.Location = new System.Drawing.Point(310, 10);
            this.notepadbutton.Name = "notepadbutton";
            this.notepadbutton.Size = new System.Drawing.Size(62, 60);
            this.notepadbutton.TabIndex = 3;
            this.notepadbutton.Text = "         Notepad";
            this.notepadbutton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.notepadbutton.UseVisualStyleBackColor = true;
            this.notepadbutton.Click += new System.EventHandler(this.notepadbutton_Click);
            // 
            // markscalculatorbutton
            // 
            this.markscalculatorbutton.FlatAppearance.BorderSize = 0;
            this.markscalculatorbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.markscalculatorbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.markscalculatorbutton.Image = ((System.Drawing.Image)(resources.GetObject("markscalculatorbutton.Image")));
            this.markscalculatorbutton.Location = new System.Drawing.Point(185, 10);
            this.markscalculatorbutton.Name = "markscalculatorbutton";
            this.markscalculatorbutton.Size = new System.Drawing.Size(110, 60);
            this.markscalculatorbutton.TabIndex = 2;
            this.markscalculatorbutton.Text = "                     Marks Calculator";
            this.markscalculatorbutton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.markscalculatorbutton.UseVisualStyleBackColor = true;
            this.markscalculatorbutton.Click += new System.EventHandler(this.markscalculatorbutton_Click);
            // 
            // feecalculatorbutton
            // 
            this.feecalculatorbutton.FlatAppearance.BorderSize = 0;
            this.feecalculatorbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.feecalculatorbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feecalculatorbutton.Image = ((System.Drawing.Image)(resources.GetObject("feecalculatorbutton.Image")));
            this.feecalculatorbutton.Location = new System.Drawing.Point(83, 10);
            this.feecalculatorbutton.Name = "feecalculatorbutton";
            this.feecalculatorbutton.Size = new System.Drawing.Size(95, 60);
            this.feecalculatorbutton.TabIndex = 1;
            this.feecalculatorbutton.Text = "                    Fee Calculator";
            this.feecalculatorbutton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.feecalculatorbutton.UseVisualStyleBackColor = true;
            this.feecalculatorbutton.Click += new System.EventHandler(this.feecalculatorbutton_Click);
            // 
            // studentsbutton
            // 
            this.studentsbutton.FlatAppearance.BorderSize = 0;
            this.studentsbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.studentsbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentsbutton.Image = ((System.Drawing.Image)(resources.GetObject("studentsbutton.Image")));
            this.studentsbutton.Location = new System.Drawing.Point(10, 10);
            this.studentsbutton.Name = "studentsbutton";
            this.studentsbutton.Size = new System.Drawing.Size(63, 60);
            this.studentsbutton.TabIndex = 0;
            this.studentsbutton.Text = "         Students";
            this.studentsbutton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.studentsbutton.UseVisualStyleBackColor = true;
            this.studentsbutton.Click += new System.EventHandler(this.studentsbutton_Click);
            // 
            // welcomelabel
            // 
            this.welcomelabel.BackColor = System.Drawing.Color.White;
            this.welcomelabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.welcomelabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcomelabel.Location = new System.Drawing.Point(15, 115);
            this.welcomelabel.Name = "welcomelabel";
            this.welcomelabel.Size = new System.Drawing.Size(76, 23);
            this.welcomelabel.TabIndex = 4;
            this.welcomelabel.Text = "Welcome";
            this.welcomelabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // mainwelcomelabel
            // 
            this.mainwelcomelabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mainwelcomelabel.Location = new System.Drawing.Point(7, 135);
            this.mainwelcomelabel.Name = "mainwelcomelabel";
            this.mainwelcomelabel.Size = new System.Drawing.Size(670, 250);
            this.mainwelcomelabel.TabIndex = 6;
            this.mainwelcomelabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // statusbar
            // 
            this.statusbar.BackColor = System.Drawing.Color.Gainsboro;
            this.statusbar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clockLabel,
            this.timeLabel,
            this.loginasLabel,
            this.loginasvalueLabel,
            this.DateLabel});
            this.statusbar.Location = new System.Drawing.Point(0, 389);
            this.statusbar.Name = "statusbar";
            this.statusbar.Size = new System.Drawing.Size(684, 22);
            this.statusbar.TabIndex = 7;
            this.statusbar.Text = "statusStrip1";
            // 
            // clockLabel
            // 
            this.clockLabel.Name = "clockLabel";
            this.clockLabel.Size = new System.Drawing.Size(19, 17);
            this.clockLabel.Text = "🕘";
            // 
            // dateBox
            // 
            this.dateBox.Controls.Add(this.monthCalendar1);
            this.dateBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateBox.ForeColor = System.Drawing.Color.MediumBlue;
            this.dateBox.Location = new System.Drawing.Point(40, 176);
            this.dateBox.Name = "dateBox";
            this.dateBox.Size = new System.Drawing.Size(245, 195);
            this.dateBox.TabIndex = 8;
            this.dateBox.TabStop = false;
            this.dateBox.Text = "Select Date";
            // 
            // monthCalendar1
            // 
            this.monthCalendar1.Location = new System.Drawing.Point(8, 22);
            this.monthCalendar1.Name = "monthCalendar1";
            this.monthCalendar1.TabIndex = 0;
            this.monthCalendar1.TitleBackColor = System.Drawing.Color.SkyBlue;
            // 
            // notesBox
            // 
            this.notesBox.Controls.Add(this.notestextbox);
            this.notesBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notesBox.ForeColor = System.Drawing.Color.MediumBlue;
            this.notesBox.Location = new System.Drawing.Point(320, 176);
            this.notesBox.Name = "notesBox";
            this.notesBox.Size = new System.Drawing.Size(330, 195);
            this.notesBox.TabIndex = 9;
            this.notesBox.TabStop = false;
            this.notesBox.Text = "Quick Notes";
            // 
            // notestextbox
            // 
            this.notestextbox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.notestextbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.notestextbox.Location = new System.Drawing.Point(3, 17);
            this.notestextbox.Name = "notestextbox";
            this.notestextbox.Size = new System.Drawing.Size(324, 175);
            this.notestextbox.TabIndex = 0;
            this.notestextbox.Text = "This is a rich text box.\nYou can write any notes here.\nBold Text\nItalic Text\nUnde" +
    "rlined Text\n\nDifferent Colors!\n\nEnjoy using the system.";
            // 
            // welcomeheadinglabel
            // 
            this.welcomeheadinglabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcomeheadinglabel.ForeColor = System.Drawing.Color.DarkBlue;
            this.welcomeheadinglabel.Location = new System.Drawing.Point(12, 150);
            this.welcomeheadinglabel.Name = "welcomeheadinglabel";
            this.welcomeheadinglabel.Size = new System.Drawing.Size(660, 23);
            this.welcomeheadinglabel.TabIndex = 10;
            this.welcomeheadinglabel.Text = "Welcome to Student Management System";
            this.welcomeheadinglabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timeLabel
            // 
            this.timeLabel.AutoSize = false;
            this.timeLabel.Name = "timeLabel";
            this.timeLabel.Size = new System.Drawing.Size(150, 17);
            this.timeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // loginasLabel
            // 
            this.loginasLabel.Name = "loginasLabel";
            this.loginasLabel.Size = new System.Drawing.Size(54, 17);
            this.loginasLabel.Text = "Login as:";
            // 
            // loginasvalueLabel
            // 
            this.loginasvalueLabel.AutoSize = false;
            this.loginasvalueLabel.Name = "loginasvalueLabel";
            this.loginasvalueLabel.Size = new System.Drawing.Size(150, 17);
            this.loginasvalueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // DateLabel
            // 
            this.DateLabel.AutoSize = false;
            this.DateLabel.Name = "DateLabel";
            this.DateLabel.Size = new System.Drawing.Size(250, 17);
            this.DateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 411);
            this.Controls.Add(this.welcomeheadinglabel);
            this.Controls.Add(this.notesBox);
            this.Controls.Add(this.dateBox);
            this.Controls.Add(this.statusbar);
            this.Controls.Add(this.mainwelcomelabel);
            this.Controls.Add(this.welcomelabel);
            this.Controls.Add(this.buttonspanel);
            this.Controls.Add(this.menubar);
            this.MainMenuStrip = this.menubar;
            this.Name = "MainForm";
            this.Text = "Main Form";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menubar.ResumeLayout(false);
            this.menubar.PerformLayout();
            this.buttonspanel.ResumeLayout(false);
            this.statusbar.ResumeLayout(false);
            this.statusbar.PerformLayout();
            this.dateBox.ResumeLayout(false);
            this.notesBox.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menubar;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.Panel buttonspanel;
        private System.Windows.Forms.Button studentsbutton;
        private System.Windows.Forms.Button feecalculatorbutton;
        private System.Windows.Forms.Button markscalculatorbutton;
        private System.Windows.Forms.Button notepadbutton;
        private System.Windows.Forms.Button aboutbutton;
        private System.Windows.Forms.Button settingbutton;
        private System.Windows.Forms.Panel panelline;
        private System.Windows.Forms.Button exitbutton;
        private System.Windows.Forms.Label welcomelabel;
        private System.Windows.Forms.Label mainwelcomelabel;
        private System.Windows.Forms.StatusStrip statusbar;
        private System.Windows.Forms.GroupBox dateBox;
        private System.Windows.Forms.GroupBox notesBox;
        private System.Windows.Forms.Label welcomeheadinglabel;
        private System.Windows.Forms.RichTextBox notestextbox;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
        private System.Windows.Forms.MonthCalendar monthCalendar1;
        private System.Windows.Forms.ToolStripStatusLabel clockLabel;
        private System.Windows.Forms.ToolStripStatusLabel timeLabel;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolStripStatusLabel loginasLabel;
        private System.Windows.Forms.ToolStripStatusLabel loginasvalueLabel;
        private System.Windows.Forms.ToolStripStatusLabel DateLabel;
    }
}