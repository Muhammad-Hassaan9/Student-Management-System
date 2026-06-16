namespace Visual_Basic_Assignment
{
    partial class FeeCalculatorForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FeeCalculatorForm));
            this.studentinformationBox = new System.Windows.Forms.GroupBox();
            this.datePicker = new System.Windows.Forms.DateTimePicker();
            this.semestercomboBox = new System.Windows.Forms.ComboBox();
            this.classcomboBox = new System.Windows.Forms.ComboBox();
            this.datelabel = new System.Windows.Forms.Label();
            this.semesterlabel = new System.Windows.Forms.Label();
            this.classlabel = new System.Windows.Forms.Label();
            this.studentnametextBox = new System.Windows.Forms.TextBox();
            this.studentnamelabel = new System.Windows.Forms.Label();
            this.feedetailbox = new System.Windows.Forms.GroupBox();
            this.otherchargestextBox = new System.Windows.Forms.TextBox();
            this.otherchargeslabel = new System.Windows.Forms.Label();
            this.transportfeetextBox = new System.Windows.Forms.TextBox();
            this.transportfeelabel = new System.Windows.Forms.Label();
            this.libraryfeetextBox = new System.Windows.Forms.TextBox();
            this.libraryfeelabel = new System.Windows.Forms.Label();
            this.labfeetextBox = new System.Windows.Forms.TextBox();
            this.labfeelabel = new System.Windows.Forms.Label();
            this.tuitionfeetextBox = new System.Windows.Forms.TextBox();
            this.tuitionfeelabel = new System.Windows.Forms.Label();
            this.calculationbox = new System.Windows.Forms.GroupBox();
            this.grandtotallabel = new System.Windows.Forms.Label();
            this.totalamount = new System.Windows.Forms.Label();
            this.taxamount = new System.Windows.Forms.Label();
            this.discountamount = new System.Windows.Forms.Label();
            this.totalafterdiscount = new System.Windows.Forms.Label();
            this.subtotal = new System.Windows.Forms.Label();
            this.taxnumeric = new System.Windows.Forms.NumericUpDown();
            this.discountnumeric = new System.Windows.Forms.NumericUpDown();
            this.taxamountlabel = new System.Windows.Forms.Label();
            this.discountamountlabel = new System.Windows.Forms.Label();
            this.taxpercentlabel = new System.Windows.Forms.Label();
            this.discountpercentlabel = new System.Windows.Forms.Label();
            this.totalafterdiscountlabel = new System.Windows.Forms.Label();
            this.subtotallabel = new System.Windows.Forms.Label();
            this.panelline1 = new System.Windows.Forms.Panel();
            this.buttonspanel1 = new System.Windows.Forms.Panel();
            this.buttonsearch = new System.Windows.Forms.Button();
            this.buttonupdate = new System.Windows.Forms.Button();
            this.closebutton = new System.Windows.Forms.Button();
            this.clearbutton = new System.Windows.Forms.Button();
            this.calculatebutton = new System.Windows.Forms.Button();
            this.regnotextBox = new System.Windows.Forms.TextBox();
            this.regnolabel = new System.Windows.Forms.Label();
            this.studentinformationBox.SuspendLayout();
            this.feedetailbox.SuspendLayout();
            this.calculationbox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.taxnumeric)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.discountnumeric)).BeginInit();
            this.buttonspanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // studentinformationBox
            // 
            this.studentinformationBox.Controls.Add(this.datePicker);
            this.studentinformationBox.Controls.Add(this.semestercomboBox);
            this.studentinformationBox.Controls.Add(this.classcomboBox);
            this.studentinformationBox.Controls.Add(this.datelabel);
            this.studentinformationBox.Controls.Add(this.semesterlabel);
            this.studentinformationBox.Controls.Add(this.classlabel);
            this.studentinformationBox.Controls.Add(this.studentnametextBox);
            this.studentinformationBox.Controls.Add(this.studentnamelabel);
            this.studentinformationBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentinformationBox.ForeColor = System.Drawing.Color.MediumBlue;
            this.studentinformationBox.Location = new System.Drawing.Point(12, 12);
            this.studentinformationBox.Name = "studentinformationBox";
            this.studentinformationBox.Size = new System.Drawing.Size(270, 150);
            this.studentinformationBox.TabIndex = 9;
            this.studentinformationBox.TabStop = false;
            this.studentinformationBox.Text = "Student Information";
            // 
            // datePicker
            // 
            this.datePicker.CustomFormat = "  MM/dd/yyyy";
            this.datePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.datePicker.Location = new System.Drawing.Point(109, 115);
            this.datePicker.Name = "datePicker";
            this.datePicker.Size = new System.Drawing.Size(145, 22);
            this.datePicker.TabIndex = 14;
            // 
            // semestercomboBox
            // 
            this.semestercomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.semestercomboBox.FormattingEnabled = true;
            this.semestercomboBox.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8"});
            this.semestercomboBox.Location = new System.Drawing.Point(109, 85);
            this.semestercomboBox.Name = "semestercomboBox";
            this.semestercomboBox.Size = new System.Drawing.Size(145, 24);
            this.semestercomboBox.TabIndex = 13;
            // 
            // classcomboBox
            // 
            this.classcomboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.classcomboBox.FormattingEnabled = true;
            this.classcomboBox.Items.AddRange(new object[] {
            "BSCS",
            "BSSE",
            "BSIT",
            "BSAI",
            "BSDS",
            "BSBI"});
            this.classcomboBox.Location = new System.Drawing.Point(109, 55);
            this.classcomboBox.Name = "classcomboBox";
            this.classcomboBox.Size = new System.Drawing.Size(145, 24);
            this.classcomboBox.TabIndex = 12;
            // 
            // datelabel
            // 
            this.datelabel.ForeColor = System.Drawing.Color.Black;
            this.datelabel.Location = new System.Drawing.Point(9, 115);
            this.datelabel.Name = "datelabel";
            this.datelabel.Size = new System.Drawing.Size(100, 21);
            this.datelabel.TabIndex = 6;
            this.datelabel.Text = "Date:";
            this.datelabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // semesterlabel
            // 
            this.semesterlabel.ForeColor = System.Drawing.Color.Black;
            this.semesterlabel.Location = new System.Drawing.Point(9, 85);
            this.semesterlabel.Name = "semesterlabel";
            this.semesterlabel.Size = new System.Drawing.Size(100, 21);
            this.semesterlabel.TabIndex = 4;
            this.semesterlabel.Text = "Semester:";
            this.semesterlabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // classlabel
            // 
            this.classlabel.ForeColor = System.Drawing.Color.Black;
            this.classlabel.Location = new System.Drawing.Point(9, 55);
            this.classlabel.Name = "classlabel";
            this.classlabel.Size = new System.Drawing.Size(100, 21);
            this.classlabel.TabIndex = 2;
            this.classlabel.Text = "Class:";
            this.classlabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // studentnametextBox
            // 
            this.studentnametextBox.Location = new System.Drawing.Point(109, 25);
            this.studentnametextBox.Name = "studentnametextBox";
            this.studentnametextBox.Size = new System.Drawing.Size(145, 22);
            this.studentnametextBox.TabIndex = 1;
            // 
            // studentnamelabel
            // 
            this.studentnamelabel.ForeColor = System.Drawing.Color.Black;
            this.studentnamelabel.Location = new System.Drawing.Point(9, 25);
            this.studentnamelabel.Name = "studentnamelabel";
            this.studentnamelabel.Size = new System.Drawing.Size(100, 21);
            this.studentnamelabel.TabIndex = 0;
            this.studentnamelabel.Text = "Student Name:";
            this.studentnamelabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // feedetailbox
            // 
            this.feedetailbox.Controls.Add(this.otherchargestextBox);
            this.feedetailbox.Controls.Add(this.otherchargeslabel);
            this.feedetailbox.Controls.Add(this.transportfeetextBox);
            this.feedetailbox.Controls.Add(this.transportfeelabel);
            this.feedetailbox.Controls.Add(this.libraryfeetextBox);
            this.feedetailbox.Controls.Add(this.libraryfeelabel);
            this.feedetailbox.Controls.Add(this.labfeetextBox);
            this.feedetailbox.Controls.Add(this.labfeelabel);
            this.feedetailbox.Controls.Add(this.tuitionfeetextBox);
            this.feedetailbox.Controls.Add(this.tuitionfeelabel);
            this.feedetailbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.feedetailbox.ForeColor = System.Drawing.Color.MediumBlue;
            this.feedetailbox.Location = new System.Drawing.Point(12, 175);
            this.feedetailbox.Name = "feedetailbox";
            this.feedetailbox.Size = new System.Drawing.Size(270, 183);
            this.feedetailbox.TabIndex = 10;
            this.feedetailbox.TabStop = false;
            this.feedetailbox.Text = "Fee Details";
            // 
            // otherchargestextBox
            // 
            this.otherchargestextBox.Location = new System.Drawing.Point(130, 145);
            this.otherchargestextBox.Name = "otherchargestextBox";
            this.otherchargestextBox.Size = new System.Drawing.Size(124, 22);
            this.otherchargestextBox.TabIndex = 11;
            // 
            // otherchargeslabel
            // 
            this.otherchargeslabel.ForeColor = System.Drawing.Color.Black;
            this.otherchargeslabel.Location = new System.Drawing.Point(9, 145);
            this.otherchargeslabel.Name = "otherchargeslabel";
            this.otherchargeslabel.Size = new System.Drawing.Size(100, 21);
            this.otherchargeslabel.TabIndex = 10;
            this.otherchargeslabel.Text = "Other Charges:";
            this.otherchargeslabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // transportfeetextBox
            // 
            this.transportfeetextBox.Location = new System.Drawing.Point(130, 115);
            this.transportfeetextBox.Name = "transportfeetextBox";
            this.transportfeetextBox.Size = new System.Drawing.Size(124, 22);
            this.transportfeetextBox.TabIndex = 9;
            // 
            // transportfeelabel
            // 
            this.transportfeelabel.ForeColor = System.Drawing.Color.Black;
            this.transportfeelabel.Location = new System.Drawing.Point(9, 115);
            this.transportfeelabel.Name = "transportfeelabel";
            this.transportfeelabel.Size = new System.Drawing.Size(100, 21);
            this.transportfeelabel.TabIndex = 8;
            this.transportfeelabel.Text = "Transport Fee:";
            this.transportfeelabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // libraryfeetextBox
            // 
            this.libraryfeetextBox.Location = new System.Drawing.Point(130, 85);
            this.libraryfeetextBox.Name = "libraryfeetextBox";
            this.libraryfeetextBox.Size = new System.Drawing.Size(124, 22);
            this.libraryfeetextBox.TabIndex = 7;
            // 
            // libraryfeelabel
            // 
            this.libraryfeelabel.ForeColor = System.Drawing.Color.Black;
            this.libraryfeelabel.Location = new System.Drawing.Point(9, 85);
            this.libraryfeelabel.Name = "libraryfeelabel";
            this.libraryfeelabel.Size = new System.Drawing.Size(100, 21);
            this.libraryfeelabel.TabIndex = 6;
            this.libraryfeelabel.Text = "Library Fee:";
            this.libraryfeelabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labfeetextBox
            // 
            this.labfeetextBox.Location = new System.Drawing.Point(130, 55);
            this.labfeetextBox.Name = "labfeetextBox";
            this.labfeetextBox.Size = new System.Drawing.Size(124, 22);
            this.labfeetextBox.TabIndex = 5;
            // 
            // labfeelabel
            // 
            this.labfeelabel.ForeColor = System.Drawing.Color.Black;
            this.labfeelabel.Location = new System.Drawing.Point(9, 55);
            this.labfeelabel.Name = "labfeelabel";
            this.labfeelabel.Size = new System.Drawing.Size(100, 21);
            this.labfeelabel.TabIndex = 4;
            this.labfeelabel.Text = "Lab Fee:";
            this.labfeelabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tuitionfeetextBox
            // 
            this.tuitionfeetextBox.Location = new System.Drawing.Point(130, 25);
            this.tuitionfeetextBox.Name = "tuitionfeetextBox";
            this.tuitionfeetextBox.Size = new System.Drawing.Size(124, 22);
            this.tuitionfeetextBox.TabIndex = 3;
            // 
            // tuitionfeelabel
            // 
            this.tuitionfeelabel.ForeColor = System.Drawing.Color.Black;
            this.tuitionfeelabel.Location = new System.Drawing.Point(9, 25);
            this.tuitionfeelabel.Name = "tuitionfeelabel";
            this.tuitionfeelabel.Size = new System.Drawing.Size(100, 21);
            this.tuitionfeelabel.TabIndex = 2;
            this.tuitionfeelabel.Text = "Tuition Fee:";
            this.tuitionfeelabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // calculationbox
            // 
            this.calculationbox.Controls.Add(this.grandtotallabel);
            this.calculationbox.Controls.Add(this.totalamount);
            this.calculationbox.Controls.Add(this.taxamount);
            this.calculationbox.Controls.Add(this.discountamount);
            this.calculationbox.Controls.Add(this.totalafterdiscount);
            this.calculationbox.Controls.Add(this.subtotal);
            this.calculationbox.Controls.Add(this.taxnumeric);
            this.calculationbox.Controls.Add(this.discountnumeric);
            this.calculationbox.Controls.Add(this.taxamountlabel);
            this.calculationbox.Controls.Add(this.discountamountlabel);
            this.calculationbox.Controls.Add(this.taxpercentlabel);
            this.calculationbox.Controls.Add(this.discountpercentlabel);
            this.calculationbox.Controls.Add(this.totalafterdiscountlabel);
            this.calculationbox.Controls.Add(this.subtotallabel);
            this.calculationbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calculationbox.ForeColor = System.Drawing.Color.MediumBlue;
            this.calculationbox.Location = new System.Drawing.Point(300, 12);
            this.calculationbox.Name = "calculationbox";
            this.calculationbox.Size = new System.Drawing.Size(370, 300);
            this.calculationbox.TabIndex = 11;
            this.calculationbox.TabStop = false;
            this.calculationbox.Text = "Calculation";
            // 
            // grandtotallabel
            // 
            this.grandtotallabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grandtotallabel.ForeColor = System.Drawing.Color.Black;
            this.grandtotallabel.Location = new System.Drawing.Point(0, 240);
            this.grandtotallabel.Name = "grandtotallabel";
            this.grandtotallabel.Size = new System.Drawing.Size(180, 30);
            this.grandtotallabel.TabIndex = 19;
            this.grandtotallabel.Text = "Grand Total:";
            // 
            // totalamount
            // 
            this.totalamount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.totalamount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.totalamount.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalamount.ForeColor = System.Drawing.Color.DarkBlue;
            this.totalamount.Location = new System.Drawing.Point(190, 235);
            this.totalamount.Name = "totalamount";
            this.totalamount.Size = new System.Drawing.Size(170, 40);
            this.totalamount.TabIndex = 18;
            this.totalamount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // taxamount
            // 
            this.taxamount.ForeColor = System.Drawing.Color.Green;
            this.taxamount.Location = new System.Drawing.Point(250, 175);
            this.taxamount.Name = "taxamount";
            this.taxamount.Size = new System.Drawing.Size(110, 22);
            this.taxamount.TabIndex = 17;
            this.taxamount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // discountamount
            // 
            this.discountamount.ForeColor = System.Drawing.Color.Green;
            this.discountamount.Location = new System.Drawing.Point(253, 80);
            this.discountamount.Name = "discountamount";
            this.discountamount.Size = new System.Drawing.Size(110, 22);
            this.discountamount.TabIndex = 16;
            this.discountamount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // totalafterdiscount
            // 
            this.totalafterdiscount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.totalafterdiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.totalafterdiscount.ForeColor = System.Drawing.Color.Black;
            this.totalafterdiscount.Location = new System.Drawing.Point(154, 120);
            this.totalafterdiscount.Name = "totalafterdiscount";
            this.totalafterdiscount.Size = new System.Drawing.Size(120, 22);
            this.totalafterdiscount.TabIndex = 15;
            // 
            // subtotal
            // 
            this.subtotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.subtotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.subtotal.ForeColor = System.Drawing.Color.Black;
            this.subtotal.Location = new System.Drawing.Point(154, 25);
            this.subtotal.Name = "subtotal";
            this.subtotal.Size = new System.Drawing.Size(120, 22);
            this.subtotal.TabIndex = 14;
            // 
            // taxnumeric
            // 
            this.taxnumeric.Location = new System.Drawing.Point(154, 170);
            this.taxnumeric.Name = "taxnumeric";
            this.taxnumeric.Size = new System.Drawing.Size(60, 22);
            this.taxnumeric.TabIndex = 13;
            // 
            // discountnumeric
            // 
            this.discountnumeric.Location = new System.Drawing.Point(154, 70);
            this.discountnumeric.Name = "discountnumeric";
            this.discountnumeric.Size = new System.Drawing.Size(60, 22);
            this.discountnumeric.TabIndex = 12;
            // 
            // taxamountlabel
            // 
            this.taxamountlabel.ForeColor = System.Drawing.Color.Black;
            this.taxamountlabel.Location = new System.Drawing.Point(250, 150);
            this.taxamountlabel.Name = "taxamountlabel";
            this.taxamountlabel.Size = new System.Drawing.Size(110, 22);
            this.taxamountlabel.TabIndex = 11;
            this.taxamountlabel.Text = "Tax Amount:";
            this.taxamountlabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // discountamountlabel
            // 
            this.discountamountlabel.ForeColor = System.Drawing.Color.Black;
            this.discountamountlabel.Location = new System.Drawing.Point(250, 55);
            this.discountamountlabel.Name = "discountamountlabel";
            this.discountamountlabel.Size = new System.Drawing.Size(110, 22);
            this.discountamountlabel.TabIndex = 10;
            this.discountamountlabel.Text = "Discount Amount:";
            this.discountamountlabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // taxpercentlabel
            // 
            this.taxpercentlabel.ForeColor = System.Drawing.Color.Black;
            this.taxpercentlabel.Location = new System.Drawing.Point(6, 170);
            this.taxpercentlabel.Name = "taxpercentlabel";
            this.taxpercentlabel.Size = new System.Drawing.Size(130, 22);
            this.taxpercentlabel.TabIndex = 9;
            this.taxpercentlabel.Text = "Tax (%):";
            this.taxpercentlabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // discountpercentlabel
            // 
            this.discountpercentlabel.ForeColor = System.Drawing.Color.Black;
            this.discountpercentlabel.Location = new System.Drawing.Point(6, 70);
            this.discountpercentlabel.Name = "discountpercentlabel";
            this.discountpercentlabel.Size = new System.Drawing.Size(130, 22);
            this.discountpercentlabel.TabIndex = 8;
            this.discountpercentlabel.Text = "Discount (%):";
            this.discountpercentlabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // totalafterdiscountlabel
            // 
            this.totalafterdiscountlabel.ForeColor = System.Drawing.Color.Black;
            this.totalafterdiscountlabel.Location = new System.Drawing.Point(6, 120);
            this.totalafterdiscountlabel.Name = "totalafterdiscountlabel";
            this.totalafterdiscountlabel.Size = new System.Drawing.Size(130, 22);
            this.totalafterdiscountlabel.TabIndex = 6;
            this.totalafterdiscountlabel.Text = "Total After Discount:";
            this.totalafterdiscountlabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // subtotallabel
            // 
            this.subtotallabel.ForeColor = System.Drawing.Color.Black;
            this.subtotallabel.Location = new System.Drawing.Point(6, 25);
            this.subtotallabel.Name = "subtotallabel";
            this.subtotallabel.Size = new System.Drawing.Size(130, 22);
            this.subtotallabel.TabIndex = 4;
            this.subtotallabel.Text = "Sub Total:";
            this.subtotallabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelline1
            // 
            this.panelline1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelline1.Location = new System.Drawing.Point(300, 230);
            this.panelline1.Name = "panelline1";
            this.panelline1.Size = new System.Drawing.Size(370, 2);
            this.panelline1.TabIndex = 18;
            // 
            // buttonspanel1
            // 
            this.buttonspanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.buttonspanel1.Controls.Add(this.buttonsearch);
            this.buttonspanel1.Controls.Add(this.buttonupdate);
            this.buttonspanel1.Controls.Add(this.closebutton);
            this.buttonspanel1.Controls.Add(this.clearbutton);
            this.buttonspanel1.Controls.Add(this.calculatebutton);
            this.buttonspanel1.Location = new System.Drawing.Point(0, 370);
            this.buttonspanel1.Name = "buttonspanel1";
            this.buttonspanel1.Size = new System.Drawing.Size(684, 70);
            this.buttonspanel1.TabIndex = 19;
            // 
            // buttonsearch
            // 
            this.buttonsearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonsearch.ForeColor = System.Drawing.Color.Black;
            this.buttonsearch.Location = new System.Drawing.Point(145, 11);
            this.buttonsearch.Name = "buttonsearch";
            this.buttonsearch.Size = new System.Drawing.Size(120, 45);
            this.buttonsearch.TabIndex = 24;
            this.buttonsearch.Text = " Search";
            this.buttonsearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonsearch.UseVisualStyleBackColor = true;
            this.buttonsearch.Click += new System.EventHandler(this.buttonsearch_Click);
            // 
            // buttonupdate
            // 
            this.buttonupdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonupdate.ForeColor = System.Drawing.Color.Black;
            this.buttonupdate.Location = new System.Drawing.Point(11, 11);
            this.buttonupdate.Name = "buttonupdate";
            this.buttonupdate.Size = new System.Drawing.Size(120, 45);
            this.buttonupdate.TabIndex = 23;
            this.buttonupdate.Text = " Update";
            this.buttonupdate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buttonupdate.UseVisualStyleBackColor = true;
            this.buttonupdate.Click += new System.EventHandler(this.buttonupdate_Click);
            // 
            // closebutton
            // 
            this.closebutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.closebutton.ForeColor = System.Drawing.Color.Black;
            this.closebutton.Image = ((System.Drawing.Image)(resources.GetObject("closebutton.Image")));
            this.closebutton.Location = new System.Drawing.Point(559, 11);
            this.closebutton.Name = "closebutton";
            this.closebutton.Size = new System.Drawing.Size(120, 45);
            this.closebutton.TabIndex = 22;
            this.closebutton.Text = "  Close";
            this.closebutton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.closebutton.UseVisualStyleBackColor = true;
            this.closebutton.Click += new System.EventHandler(this.closebutton_Click);
            // 
            // clearbutton
            // 
            this.clearbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clearbutton.ForeColor = System.Drawing.Color.Black;
            this.clearbutton.Image = ((System.Drawing.Image)(resources.GetObject("clearbutton.Image")));
            this.clearbutton.Location = new System.Drawing.Point(422, 11);
            this.clearbutton.Name = "clearbutton";
            this.clearbutton.Size = new System.Drawing.Size(120, 45);
            this.clearbutton.TabIndex = 21;
            this.clearbutton.Text = "  Clear";
            this.clearbutton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.clearbutton.UseVisualStyleBackColor = true;
            this.clearbutton.Click += new System.EventHandler(this.clearbutton_Click);
            // 
            // calculatebutton
            // 
            this.calculatebutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calculatebutton.ForeColor = System.Drawing.Color.Green;
            this.calculatebutton.Image = ((System.Drawing.Image)(resources.GetObject("calculatebutton.Image")));
            this.calculatebutton.Location = new System.Drawing.Point(286, 11);
            this.calculatebutton.Name = "calculatebutton";
            this.calculatebutton.Size = new System.Drawing.Size(120, 45);
            this.calculatebutton.TabIndex = 20;
            this.calculatebutton.Text = "  Calculate";
            this.calculatebutton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.calculatebutton.UseVisualStyleBackColor = true;
            this.calculatebutton.Click += new System.EventHandler(this.calculatebutton_Click);
            // 
            // regnotextBox
            // 
            this.regnotextBox.Location = new System.Drawing.Point(436, 325);
            this.regnotextBox.Multiline = true;
            this.regnotextBox.Name = "regnotextBox";
            this.regnotextBox.Size = new System.Drawing.Size(145, 21);
            this.regnotextBox.TabIndex = 21;
            // 
            // regnolabel
            // 
            this.regnolabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.regnolabel.ForeColor = System.Drawing.Color.Black;
            this.regnolabel.Location = new System.Drawing.Point(325, 325);
            this.regnolabel.Name = "regnolabel";
            this.regnolabel.Size = new System.Drawing.Size(111, 21);
            this.regnolabel.TabIndex = 20;
            this.regnolabel.Text = "Registration Number:";
            this.regnolabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FeeCalculatorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 441);
            this.Controls.Add(this.regnotextBox);
            this.Controls.Add(this.regnolabel);
            this.Controls.Add(this.buttonspanel1);
            this.Controls.Add(this.panelline1);
            this.Controls.Add(this.calculationbox);
            this.Controls.Add(this.feedetailbox);
            this.Controls.Add(this.studentinformationBox);
            this.Name = "FeeCalculatorForm";
            this.Text = "Fee Calculator";
            this.studentinformationBox.ResumeLayout(false);
            this.studentinformationBox.PerformLayout();
            this.feedetailbox.ResumeLayout(false);
            this.feedetailbox.PerformLayout();
            this.calculationbox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.taxnumeric)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.discountnumeric)).EndInit();
            this.buttonspanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox studentinformationBox;
        private System.Windows.Forms.GroupBox feedetailbox;
        private System.Windows.Forms.GroupBox calculationbox;
        private System.Windows.Forms.TextBox studentnametextBox;
        private System.Windows.Forms.Label studentnamelabel;
        private System.Windows.Forms.Label datelabel;
        private System.Windows.Forms.Label semesterlabel;
        private System.Windows.Forms.Label classlabel;
        private System.Windows.Forms.DateTimePicker datePicker;
        private System.Windows.Forms.ComboBox semestercomboBox;
        private System.Windows.Forms.ComboBox classcomboBox;
        private System.Windows.Forms.TextBox tuitionfeetextBox;
        private System.Windows.Forms.Label tuitionfeelabel;
        private System.Windows.Forms.TextBox otherchargestextBox;
        private System.Windows.Forms.Label otherchargeslabel;
        private System.Windows.Forms.TextBox transportfeetextBox;
        private System.Windows.Forms.Label transportfeelabel;
        private System.Windows.Forms.TextBox libraryfeetextBox;
        private System.Windows.Forms.Label libraryfeelabel;
        private System.Windows.Forms.TextBox labfeetextBox;
        private System.Windows.Forms.Label labfeelabel;
        private System.Windows.Forms.Label subtotallabel;
        private System.Windows.Forms.Label discountpercentlabel;
        private System.Windows.Forms.Label totalafterdiscountlabel;
        private System.Windows.Forms.Label taxpercentlabel;
        private System.Windows.Forms.Label discountamountlabel;
        private System.Windows.Forms.Label taxamountlabel;
        private System.Windows.Forms.NumericUpDown discountnumeric;
        private System.Windows.Forms.NumericUpDown taxnumeric;
        private System.Windows.Forms.Label subtotal;
        private System.Windows.Forms.Label totalafterdiscount;
        private System.Windows.Forms.Label discountamount;
        private System.Windows.Forms.Label taxamount;
        private System.Windows.Forms.Panel panelline1;
        private System.Windows.Forms.Label grandtotallabel;
        private System.Windows.Forms.Label totalamount;
        private System.Windows.Forms.Panel buttonspanel1;
        private System.Windows.Forms.Button calculatebutton;
        private System.Windows.Forms.Button closebutton;
        private System.Windows.Forms.Button clearbutton;
        private System.Windows.Forms.Button buttonsearch;
        private System.Windows.Forms.Button buttonupdate;
        private System.Windows.Forms.TextBox regnotextBox;
        private System.Windows.Forms.Label regnolabel;
    }
}