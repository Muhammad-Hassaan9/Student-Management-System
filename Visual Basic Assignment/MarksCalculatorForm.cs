using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Visual_Basic_Assignment
{
    public partial class MarksCalculatorForm : Form
    {
        public int totalmarks;
        public int obtainedmarks;
        public float percentage;
        public int obtainedmarksbook1;
        public int obtainedmarksbook2;
        public int obtainedmarksbook3;
        public int obtainedmarksbook4;
        public int obtainedmarksbook5;
        public int totalmarksbook1;
        public int totalmarksbook2;
        public int totalmarksbook3;
        public int totalmarksbook4;
        public int totalmarksbook5;
        public float percentagebook1;
        public float percentagebook2;
        public float percentagebook3;
        public float percentagebook4;
        public float percentagebook5;

        public MarksCalculatorForm()
        {
            InitializeComponent();
        }

        private void calculateresultbutton_Click(object sender, EventArgs e)
        {
            obtainedmarksbook1 = int.Parse(obtainedmarks1textBox.Text);
            obtainedmarksbook2 = int.Parse(obtainedmarks2textBox.Text);
            obtainedmarksbook3 = int.Parse(obtainedmarks3textBox.Text);
            obtainedmarksbook4 = int.Parse(obtainedmarks4textBox.Text);
            obtainedmarksbook5 = int.Parse(obtainedmarks5textBox.Text);
            obtainedmarks = obtainedmarksbook1 + obtainedmarksbook2 + obtainedmarksbook3 + obtainedmarksbook4 + obtainedmarksbook5;
            totalmarksbook1 = int.Parse(totalmarks1textBox.Text);
            totalmarksbook2 = int.Parse(totalmarks2textBox.Text);
            totalmarksbook3 = int.Parse(totalmarks3textBox.Text);
            totalmarksbook4 = int.Parse(totalmarks4textBox.Text);
            totalmarksbook5 = int.Parse(totalmarks5textBox.Text);
            totalmarks = totalmarksbook1 + totalmarksbook2 + totalmarksbook3 + totalmarksbook4 + totalmarksbook5;
            percentagebook1 = (float)obtainedmarksbook1 / totalmarksbook1 * 100;
            percentagebook2 = (float)obtainedmarksbook2 / totalmarksbook2 * 100;
            percentagebook3 = (float)obtainedmarksbook3 / totalmarksbook3 * 100;
            percentagebook4 = (float)obtainedmarksbook4 / totalmarksbook4 * 100;
            percentagebook5 = (float)obtainedmarksbook5 / totalmarksbook5 * 100;
            percentagevalue1.Text = percentagebook1.ToString("0.00") + "%";
            percentagevalue2.Text = percentagebook2.ToString("0.00") + "%";
            percentagevalue3.Text = percentagebook3.ToString("0.00") + "%";
            percentagevalue4.Text = percentagebook4.ToString("0.00") + "%";
            percentagevalue5.Text = percentagebook5.ToString("0.00") + "%";
            percentage = (float)obtainedmarks / totalmarks * 100;
            totalmarksvalue.Text = totalmarks.ToString();
            obtainedmarksvalue.Text = obtainedmarks.ToString();
            percentagevalue.Text = percentage.ToString("0.00") + "%";

            if (percentage >= 90)
            {
                gradevalue.Text = "A+";
                remarksvalue.Text = "Excellent";
            }
            else if (percentage >= 80)
            {
                gradevalue.Text = "A";
                remarksvalue.Text = "Very Good";
            }
            else if (percentage >= 70)
            {
                gradevalue.Text = "B";
                remarksvalue.Text = "Good";
            }
            else if (percentage >= 60)
            {
                gradevalue.Text = "C";
                remarksvalue.Text = "Satisfactory";
            }
            else
            {
                gradevalue.Text = "F";
                remarksvalue.Text = "Fail Need Hardwork";
            }

        }

        private void clearbutton1_Click(object sender, EventArgs e)
        {
            studentnametextBox1.Clear();
            classcomboBox1.SelectedIndex = -1;
            semestercomboBox1.SelectedIndex = -1;
            subject1textBox.Clear();
            subject2textBox.Clear();
            subject3textBox.Clear();
            subject4textBox.Clear();
            subject5textBox.Clear();
            obtainedmarks1textBox.Clear();
            obtainedmarks2textBox.Clear();
            obtainedmarks3textBox.Clear();
            obtainedmarks4textBox.Clear();
            obtainedmarks5textBox.Clear();
            totalmarks1textBox.Clear();
            totalmarks2textBox.Clear();
            totalmarks3textBox.Clear();
            totalmarks4textBox.Clear();
            totalmarks5textBox.Clear();
            percentagevalue1.Text = "";
            percentagevalue2.Text = "";
            percentagevalue3.Text = "";
            percentagevalue4.Text = "";
            percentagevalue5.Text = "";
            totalmarksvalue.Text = "";
            obtainedmarksvalue.Text = "";
            percentagevalue.Text = "";
            gradevalue.Text = "";
            remarksvalue.Text = "";
        }

        private void closebutton1_Click(object sender, EventArgs e)
        {
            MainForm f5 = new MainForm();
            f5.Show();
            clearbutton1_Click(sender, e);
            this.Hide();
        }

        private void searchbutton_Click(object sender, EventArgs e)
        {
            SqlConnection connect = new SqlConnection("Data Source=HASSAAN-PC\\SQLEXPRESS; Initial Catalog = StudentManagementSystemDB; Integrated Security=True");
            connect.Open();
            if (regnotextBox.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a registration number.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Marks WHERE RegistrationNumber = @RegistrationNumber", connect);
                cmd.Parameters.AddWithValue("@RegistrationNumber", regnotextBox.Text.Trim());
                var count = cmd.ExecuteScalar();
                if (count != null)
                {
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        studentnametextBox1.Text = reader["studentName"].ToString();
                        classcomboBox1.SelectedItem = reader["class"].ToString();
                        semestercomboBox1.SelectedItem = reader["semester"].ToString();
                        subject1textBox.Text = reader["subjectName1"].ToString();
                        subject2textBox.Text = reader["subjectName2"].ToString();
                        subject3textBox.Text = reader["subjectName3"].ToString();
                        subject4textBox.Text = reader["subjectName4"].ToString();
                        subject5textBox.Text = reader["subjectName5"].ToString();
                        obtainedmarks1textBox.Text = reader["obtainedMarks1"].ToString();
                        obtainedmarks2textBox.Text = reader["obtainedMarks2"].ToString();
                        obtainedmarks3textBox.Text = reader["obtainedMarks3"].ToString();
                        obtainedmarks4textBox.Text = reader["obtainedMarks4"].ToString();
                        obtainedmarks5textBox.Text = reader["obtainedMarks5"].ToString();
                        totalmarks1textBox.Text = reader["totalMarks1"].ToString();
                        totalmarks2textBox.Text = reader["totalMarks2"].ToString();
                        totalmarks3textBox.Text = reader["totalMarks3"].ToString();
                        totalmarks4textBox.Text = reader["totalMarks4"].ToString();
                        totalmarks5textBox.Text = reader["totalMarks5"].ToString();
                        obtainedmarksvalue.Text = reader["grandObtainedMarks"].ToString();
                        totalmarksvalue.Text = reader["grandTotalMarks"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Please Enter Valid Registration Number.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    reader.Close();
                }
                connect.Close();
            }
        }

        private void updatebutton_Click(object sender, EventArgs e)
        {
            SqlConnection connect = new SqlConnection("Data Source=HASSAAN-PC\\SQLEXPRESS; Initial Catalog = StudentManagementSystemDB; Integrated Security=True");
            connect.Open();
            if (regnotextBox.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter Registration Number", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand check = new SqlCommand("SELECT marksId FROM StudentMarks WHERE registrationNumber = @RegistrationNumber", connect);
                check.Parameters.AddWithValue("@RegistrationNumber", regnotextBox.Text.Trim());
                var count = check.ExecuteScalar();
                if (count != null)
                {
                    SqlCommand cmd = new SqlCommand("UPDATE StudentMarks SET studentName = @studentName, class = @class, semester = @semester, subjectName1 = @subjectName1, subjectName2 = @subjectName2, subjectName3 = @subjectName3, subjectName4 = @subjectName4, subjectName5 = @subjectName5, obtainedMarks1 = @obtainedMarks1, obtainedMarks2 = @obtainedMarks2, obtainedMarks3 = @obtainedMarks3, obtainedMarks4 = @obtainedMarks4, obtainedMarks5 = @obtainedMarks5, totalMarks1 = @totalMarks1, totalMarks2 = @totalMarks2, totalMarks3 = @totalMarks3, totalMarks4 = @totalMarks4, totalMarks5 = @totalMarks5, grandObtainedMarks = @grandObtainedMarks, grandTotalMarks = @grandTotalMarks WHERE registrationNumber = @RegistrationNumber", connect);
                    cmd.Parameters.AddWithValue("@studentName", studentnametextBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@class", classcomboBox1.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@semester", semestercomboBox1.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@subjectName1", subject1textBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@subjectName2", subject2textBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@subjectName3", subject3textBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@subjectName4", subject4textBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@subjectName5", subject5textBox.Text.Trim());
                    cmd.Parameters.AddWithValue("@obtainedMarks1", int.Parse(obtainedmarks1textBox.Text.Trim()));
                    cmd.Parameters.AddWithValue("@obtainedMarks2", int.Parse(obtainedmarks2textBox.Text.Trim()));
                    cmd.Parameters.AddWithValue("@obtainedMarks3", int.Parse(obtainedmarks3textBox.Text.Trim()));
                    cmd.Parameters.AddWithValue("@obtainedMarks4", int.Parse(obtainedmarks4textBox.Text.Trim()));
                    cmd.Parameters.AddWithValue("@obtainedMarks5", int.Parse(obtainedmarks5textBox.Text.Trim()));
                    cmd.Parameters.AddWithValue("@totalMarks1", int.Parse(totalmarks1textBox.Text.Trim()));
                    cmd.Parameters.AddWithValue("@totalMarks2", int.Parse(totalmarks2textBox.Text.Trim()));
                    cmd.Parameters.AddWithValue("@totalMarks3", int.Parse(totalmarks3textBox.Text.Trim()));
                    cmd.Parameters.AddWithValue("@totalMarks4", int.Parse(totalmarks4textBox.Text.Trim()));
                    cmd.Parameters.AddWithValue("@totalMarks5", int.Parse(totalmarks5textBox.Text.Trim()));
                    cmd.Parameters.AddWithValue("@grandObtainedMarks", int.Parse(obtainedmarksvalue.Text.Trim()));
                    cmd.Parameters.AddWithValue("@grandTotalMarks", int.Parse(totalmarksvalue.Text.Trim()));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Marks updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    SqlCommand cmdnew = new SqlCommand("INSERT INTO StudentMarks (registrationNumber, studentName, class, semester, subjectName1, subjectName2, subjectName3, subjectName4, subjectName5, obtainedMarks1, obtainedMarks2, obtainedMarks3, obtainedMarks4, obtainedMarks5, totalMarks1, totalMarks2, totalMarks3, totalMarks4, totalMarks5, grandObtainedMarks, grandTotalMarks) VALUES (@registrationNumber, @studentName, @class, @semester, @subjectName1, @subjectName2, @subjectName3, @subjectName4, @subjectName5, @obtainedMarks1, @obtainedMarks2, @obtainedMarks3, @obtainedMarks4, @obtainedMarks5, @totalMarks1, @totalMarks2, @totalMarks3, @totalMarks4, @totalMarks5, @grandObtainedMarks, @grandTotalMarks)", connect);
                    cmdnew.Parameters.AddWithValue("@registrationNumber", regnotextBox.Text.Trim());
                    cmdnew.Parameters.AddWithValue("@studentName", studentnametextBox1.Text.Trim());
                    cmdnew.Parameters.AddWithValue("@class", classcomboBox1.SelectedItem.ToString());
                    cmdnew.Parameters.AddWithValue("@semester", semestercomboBox1.SelectedItem.ToString());
                    cmdnew.Parameters.AddWithValue("@subjectName1", subject1textBox.Text.Trim());
                    cmdnew.Parameters.AddWithValue("@subjectName2", subject2textBox.Text.Trim());
                    cmdnew.Parameters.AddWithValue("@subjectName3", subject3textBox.Text.Trim());
                    cmdnew.Parameters.AddWithValue("@subjectName4", subject4textBox.Text.Trim());
                    cmdnew.Parameters.AddWithValue("@subjectName5", subject5textBox.Text.Trim());
                    cmdnew.Parameters.AddWithValue("@obtainedMarks1", int.Parse(obtainedmarks1textBox.Text.Trim()));
                    cmdnew.Parameters.AddWithValue("@obtainedMarks2", int.Parse(obtainedmarks2textBox.Text.Trim()));
                    cmdnew.Parameters.AddWithValue("@obtainedMarks3", int.Parse(obtainedmarks3textBox.Text.Trim()));
                    cmdnew.Parameters.AddWithValue("@obtainedMarks4", int.Parse(obtainedmarks4textBox.Text.Trim()));
                    cmdnew.Parameters.AddWithValue("@obtainedMarks5", int.Parse(obtainedmarks5textBox.Text.Trim()));
                    cmdnew.Parameters.AddWithValue("@totalMarks1", int.Parse(totalmarks1textBox.Text.Trim()));
                    cmdnew.Parameters.AddWithValue("@totalMarks2", int.Parse(totalmarks2textBox.Text.Trim()));
                    cmdnew.Parameters.AddWithValue("@totalMarks3", int.Parse(totalmarks3textBox.Text.Trim()));
                    cmdnew.Parameters.AddWithValue("@totalMarks4", int.Parse(totalmarks4textBox.Text.Trim()));
                    cmdnew.Parameters.AddWithValue("@totalMarks5", int.Parse(totalmarks5textBox.Text.Trim()));
                    cmdnew.Parameters.AddWithValue("@grandObtainedMarks", int.Parse(obtainedmarksvalue.Text.Trim()));
                    cmdnew.Parameters.AddWithValue("@grandTotalMarks", int.Parse(totalmarksvalue.Text.Trim()));
                    cmdnew.ExecuteNonQuery();
                    MessageBox.Show("There is no student with that registration number\nNew Student with marks added", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
