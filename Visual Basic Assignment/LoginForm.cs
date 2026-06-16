using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Visual_Basic_Assignment
{
    public partial class LoginForm : Form
    {
        public static string userName;
        public LoginForm()
        {
            InitializeComponent();
        }

        private void loginbutton_Click(object sender, EventArgs e)
        {
            SqlConnection connect = new SqlConnection("Data Source=HASSAAN-PC\\SQLEXPRESS; Initial Catalog = StudentManagementSystemDB; Integrated Security=True");
            connect.Open();
            if (usernametextBox.Text.Trim() == "" || passwordtextBox.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter Username and Password", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (usernametextBox.Text.Trim() != "" && passwordtextBox.Text.Trim() != "")
            {
                SqlCommand cmd = new SqlCommand("SELECT id FROM Users WHERE username = @username AND Password = @password",connect);
                cmd.Parameters.AddWithValue("@username", usernametextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@password", passwordtextBox.Text.Trim());
                var userexist = cmd.ExecuteScalar();
                if (userexist == null)
                {
                    MessageBox.Show("User Does not exist\nPlease Register frist and then login", "User Not Found", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    RegistrationForm registernow = new RegistrationForm();
                    registernow.Show();
                    this.Hide();
                }
                else
                {
                    userName = usernametextBox.Text.Trim();
                    MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MainForm mainformnow = new MainForm();
                    mainformnow.Show();
                    this.Hide();
                }

            }
            else
            {
                MessageBox.Show("Invalid username or password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            connect.Close();
        }

        private void remembermecheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (remembermecheckBox.Checked)
            {
                usernametextBox.Text = "admin";
                passwordtextBox.Focus();
            }
        }

        private void cancelbutton_Click(object sender, EventArgs e)
        {
            usernametextBox.Text = "";
            passwordtextBox.Text = "";
        }

        private void newuserlabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegistrationForm register = new RegistrationForm();
            register.Show();
            this.Hide();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            usernametextBox.Focus();
        }
    }
}
