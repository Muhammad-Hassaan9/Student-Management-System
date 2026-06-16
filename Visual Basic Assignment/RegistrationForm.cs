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
    public partial class RegistrationForm : Form
    {
        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void submitbutton_Click(object sender, EventArgs e)
        {
            SqlConnection connect = new SqlConnection("Data Source=HASSAAN-PC\\SQLEXPRESS; Initial Catalog = StudentManagementSystemDB; Integrated Security=True");
            connect.Open();

            if (fullnametextBox.Text == "" || usernametextBox1.Text == "" || gendercomboBox.Text == "" || emailtextBox.Text == "" || passwordtextBox1.Text == "" ||  confirmpasswordtextBox.Text == "")
            {
                MessageBox.Show("Please fill all the fields." , "Missing Information" , MessageBoxButtons.OK , MessageBoxIcon.Warning);
            }

            else if (passwordtextBox1.Text != confirmpasswordtextBox.Text)
            {
                MessageBox.Show("Passwords do not match. Please try again.", "Password Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlCommand cmd = new SqlCommand("SELECT id FROM Users WHERE username = @username OR email = @email", connect);
                cmd.Parameters.AddWithValue("@username", usernametextBox1.Text);
                cmd.Parameters.AddWithValue("@email", emailtextBox.Text);
                var userexist = cmd.ExecuteScalar();
                if (userexist != null)
                {
                    MessageBox.Show("Username or email already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    SqlCommand insertcmd = new SqlCommand("INSERT INTO Users (fullname, username, gender, email, Password) VALUES (@name, @username, @gender, @email, @password)", connect);
                    insertcmd.Parameters.AddWithValue("@name", fullnametextBox.Text);
                    insertcmd.Parameters.AddWithValue("@username", usernametextBox1.Text);
                    insertcmd.Parameters.AddWithValue("@gender", gendercomboBox.Text);
                    insertcmd.Parameters.AddWithValue("@email", emailtextBox.Text);
                    insertcmd.Parameters.AddWithValue("@password", passwordtextBox1.Text);
                    var result = insertcmd.ExecuteNonQuery();
                    if (result != 0)
                    {
                        LoginForm login1 = new LoginForm();
                        MessageBox.Show("Registration successful!\nYou can login now.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        login1.Show();
                        clearbutton_Click(sender, e);
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Registration failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    
                }
            }

            connect.Close();
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            fullnametextBox.Clear();
            usernametextBox1.Clear();
            gendercomboBox.SelectedIndex = -1;
            emailtextBox.Clear();
            passwordtextBox1.Clear();
            confirmpasswordtextBox.Clear();
            fullnametextBox.Focus();
        }

        private void cancelbutton1_Click(object sender, EventArgs e)
        {
            LoginForm login2 = new LoginForm();
            login2.Show();
            this.Hide();
        }
    }
}
