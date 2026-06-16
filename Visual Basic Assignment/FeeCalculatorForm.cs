using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Visual_Basic_Assignment
{
    public partial class FeeCalculatorForm : Form
    {
        public int tuition_fee;
        public int lab_fee;
        public int library_fee;
        public int transport_fee;
        public int other_charges;
        public float subtotal_fee;
        public float discount_percent;
        public float discount_amount;
        public float total_fee_with_discount;
        public float tax_percent;
        public float tax_amount;
        public float total_fee;

        public FeeCalculatorForm()
        {
            InitializeComponent();
        }

        private void calculatebutton_Click(object sender, EventArgs e)
        {
            tuition_fee = Convert.ToInt32(tuitionfeetextBox.Text);
            lab_fee = Convert.ToInt32(labfeetextBox.Text);
            library_fee = Convert.ToInt32(libraryfeetextBox.Text);
            transport_fee = Convert.ToInt32(transportfeetextBox.Text);
            other_charges = Convert.ToInt32(otherchargestextBox.Text);
            subtotal_fee = tuition_fee + lab_fee + library_fee + transport_fee + other_charges;
            discount_percent = (float)discountnumeric.Value;
            discount_amount = (subtotal_fee * discount_percent) / 100;
            total_fee_with_discount = subtotal_fee - discount_amount;
            tax_percent = (float)taxnumeric.Value;
            tax_amount = (total_fee_with_discount * tax_percent) / 100;
            total_fee = total_fee_with_discount + tax_amount;
            subtotal.Text = subtotal_fee.ToString("0.00");
            discountamount.Text = discount_amount.ToString("0.00");
            totalafterdiscount.Text = total_fee_with_discount.ToString("0.00");
            taxamount.Text = tax_amount.ToString("0.00");
            totalamount.Text = total_fee.ToString("0.00");
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            studentnametextBox.Clear();
            classcomboBox.SelectedIndex = -1;
            semestercomboBox.SelectedIndex = -1;
            tuitionfeetextBox.Clear();
            labfeetextBox.Clear();
            libraryfeetextBox.Clear();
            transportfeetextBox.Clear();
            otherchargestextBox.Clear();
            discountnumeric.Value = 0;
            taxnumeric.Value = 0;
            subtotal.Text = "";
            discountamount.Text = "";
            totalafterdiscount.Text = "";
            taxamount.Text = "";
            totalamount.Text = "";
        }

        private void closebutton_Click(object sender, EventArgs e)
        {
            MainForm f4 = new MainForm();
            f4.Show();
            this.Hide();
            clearbutton_Click(sender, e);
        }

        private void buttonsearch_Click(object sender, EventArgs e)
        {
            SqlConnection connect = new SqlConnection("Data Source=HASSAAN-PC\\SQLEXPRESS; Initial Catalog = StudentManagementSystemDB; Integrated Security=True");
            connect.Open();
            if (regnotextBox.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter Registration Number" , "Missing Information" , MessageBoxButtons.OK , MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM studentFees WHERE registrationNumber = @RegistrationNumber", connect);
                cmd.Parameters.AddWithValue("@RegistrationNumber", regnotextBox.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    studentnametextBox.Text = reader["studentName"].ToString();
                    classcomboBox.SelectedItem = reader["class"].ToString();
                    semestercomboBox.SelectedItem = reader["semester"].ToString();
                    tuitionfeetextBox.Text = reader["tuitionFees"].ToString();
                    labfeetextBox.Text = reader["labFees"].ToString();
                    libraryfeetextBox.Text = reader["libraryFees"].ToString();
                    transportfeetextBox.Text = reader["transportFees"].ToString();
                    otherchargestextBox.Text = reader["otherFees"].ToString();
                    subtotal.Text = reader["subtotalFees"].ToString();
                    discountamount.Text = reader["discountAmount"].ToString();
                    totalafterdiscount.Text = reader["totalfees"].ToString();
                    taxamount.Text = reader["taxamount"].ToString();
                    totalamount.Text = reader["grandTotal"].ToString();
                    discountnumeric.Value = Convert.ToDecimal(reader["discountPercent"]);
                    taxnumeric.Value = Convert.ToDecimal(reader["taxPercent"]);
                }
                else
                {
                    MessageBox.Show("No record found for the given Registration Number\nPLease Enter a Valid Registration Number Or Update the Record", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    reader.Close();
                }
                connect.Close();
            }
        }

        private void buttonupdate_Click(object sender, EventArgs e)
        {
            SqlConnection connect = new SqlConnection("Data Source=HASSAAN-PC\\SQLEXPRESS; Initial Catalog = StudentManagementSystemDB; Integrated Security=True");
            connect.Open();
            if (regnotextBox.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter Registration Number", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand check = new SqlCommand("SELECT feesId FROM studentFees WHERE registrationNumber = @RegistrationNumber", connect);
                check.Parameters.AddWithValue("@RegistrationNumber", regnotextBox.Text);
                var count = check.ExecuteScalar();
                if (count != null)
                {
                    SqlCommand cmd = new SqlCommand("UPDATE StudentFees SET studentName = @StudentName, class = @Class, semester = @semester, tuitionFees = @TuitionFees, labFees = @LabFees, libraryFees = @LibraryFees, transportFees = @TransportFees, otherfees = @OtherFees, subtotalfees = @SubtotalFees, discountPercent = @DiscountPercent, discountAmount = @DiscountAmount, totalfees = @totalFees, taxPercent = @TaxPercent, taxamount = @TaxAmount, grandTotal = @GrandTotal WHERE registrationNumber = @RegistrationNumber", connect);
                    cmd.Parameters.AddWithValue("@RegistrationNumber", regnotextBox.Text);
                    cmd.Parameters.AddWithValue("@StudentName", studentnametextBox.Text);
                    cmd.Parameters.AddWithValue("@Class", classcomboBox.SelectedItem);
                    cmd.Parameters.AddWithValue("@semester", semestercomboBox.SelectedItem);
                    cmd.Parameters.AddWithValue("@TuitionFees", tuitionfeetextBox.Text);
                    cmd.Parameters.AddWithValue("@LabFees", labfeetextBox.Text);
                    cmd.Parameters.AddWithValue("@LibraryFees", libraryfeetextBox.Text);
                    cmd.Parameters.AddWithValue("@TransportFees", transportfeetextBox.Text);
                    cmd.Parameters.AddWithValue("@OtherFees", otherchargestextBox.Text);
                    cmd.Parameters.AddWithValue("@SubtotalFees", subtotal.Text);
                    cmd.Parameters.AddWithValue("@DiscountPercent", discountnumeric.Value);
                    cmd.Parameters.AddWithValue("@DiscountAmount", discountamount.Text);
                    cmd.Parameters.AddWithValue("@TotalFees", totalafterdiscount.Text);
                    cmd.Parameters.AddWithValue("@TaxPercent", taxnumeric.Value);
                    cmd.Parameters.AddWithValue("@TaxAmount", taxamount.Text);
                    cmd.Parameters.AddWithValue("@GrandTotal", totalamount.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record Updated Successfully", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    SqlCommand cmdnew = new SqlCommand("INSERT INTO StudentFees (registrationNumber, studentName, class, semester, tuitionFees, labFees, libraryFees, transportFees, otherfees, subtotalfees, discountPercent, discountAmount, totalfees, taxPercent, taxamount, grandTotal) VALUES (@RegistrationNumber, @StudentName, @Class, @semester, @TuitionFees, @LabFees, @LibraryFees, @TransportFees, @OtherFees, @SubtotalFees, @DiscountPercent, @DiscountAmount, @TotalFees, @TaxPercent, @TaxAmount, @GrandTotal)", connect);
                    cmdnew.Parameters.AddWithValue("@RegistrationNumber", regnotextBox.Text);
                    cmdnew.Parameters.AddWithValue("@StudentName", studentnametextBox.Text);
                    cmdnew.Parameters.AddWithValue("@Class", classcomboBox.SelectedItem);
                    cmdnew.Parameters.AddWithValue("@semester", semestercomboBox.SelectedItem);
                    cmdnew.Parameters.AddWithValue("@TuitionFees", tuitionfeetextBox.Text);
                    cmdnew.Parameters.AddWithValue("@LabFees", labfeetextBox.Text);
                    cmdnew.Parameters.AddWithValue("@LibraryFees", libraryfeetextBox.Text);
                    cmdnew.Parameters.AddWithValue("@TransportFees", transportfeetextBox.Text);
                    cmdnew.Parameters.AddWithValue("@OtherFees", otherchargestextBox.Text);
                    cmdnew.Parameters.AddWithValue("@SubtotalFees", subtotal.Text);
                    cmdnew.Parameters.AddWithValue("@DiscountPercent", discountnumeric.Value);
                    cmdnew.Parameters.AddWithValue("@DiscountAmount", discountamount.Text);
                    cmdnew.Parameters.AddWithValue("@TotalFees", totalafterdiscount.Text);
                    cmdnew.Parameters.AddWithValue("@TaxPercent", taxnumeric.Value);
                    cmdnew.Parameters.AddWithValue("@TaxAmount", taxamount.Text);
                    cmdnew.Parameters.AddWithValue("@GrandTotal", totalamount.Text);
                    cmdnew.ExecuteNonQuery();
                    MessageBox.Show("There isn't any record found for the given Registration Number\nSo, New student has been added.", "New Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
        }
    }
}
