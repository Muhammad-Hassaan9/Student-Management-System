using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Visual_Basic_Assignment
{
    public partial class SettingForm : Form
    {
        public string currentUser = LoginForm.userName;
        public SettingForm()
        {
            InitializeComponent();
        }

        private void closebutton_Click(object sender, EventArgs e)
        {
            MainForm mainF = new MainForm();
            mainF.Show();
            this.Hide();
        }

        private void SettingForm_Load(object sender, EventArgs e)
        {
            SqlConnection connect = new SqlConnection("Data Source=HASSAAN-PC\\SQLEXPRESS; Initial Catalog = StudentManagementSystemDB; Integrated Security=True");
            connect.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE username = @username", connect);
            cmd.Parameters.AddWithValue("@username", currentUser);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                fullnametextBox.Text = reader["fullname"].ToString();
                usernametextBox.Text = reader["username"].ToString();
                emailtextBox.Text = reader["email"].ToString();
            }
            else
            {
                MessageBox.Show("Error Occurs while Fetching Data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            reader.Close();
            connect.Close();
        }

        private void updatepfbutton_Click(object sender, EventArgs e)
        {
            if (fullnametextBox.Text.Trim() == "" || usernametextBox.Text.Trim() == "" || emailtextBox.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all the fields", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                SqlConnection connect = new SqlConnection("Data Source=HASSAAN-PC\\SQLEXPRESS; Initial Catalog = StudentManagementSystemDB; Integrated Security=True");
                connect.Open();
                SqlCommand updatecmd = new SqlCommand("UPDATE Users SET fullname = @fullname, username = @username, email = @email WHERE username = @currentUser", connect);
                updatecmd.Parameters.AddWithValue("@fullname", fullnametextBox.Text);
                updatecmd.Parameters.AddWithValue("@username", usernametextBox.Text);
                updatecmd.Parameters.AddWithValue("@email", emailtextBox.Text);
                updatecmd.Parameters.AddWithValue("@currentUser", currentUser);
                updatecmd.ExecuteNonQuery();
                SettingForm_Load(sender, e);
                MessageBox.Show("Profile updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                connect.Close();
            }
        }

        private void updatepassbutton_Click(object sender, EventArgs e)
        {
            SqlConnection connect = new SqlConnection("Data Source=HASSAAN-PC\\SQLEXPRESS; Initial Catalog = StudentManagementSystemDB; Integrated Security=True");
            connect.Open();
            if (currentpasstextBox.Text.Trim() == "" || newpasstextBox.Text.Trim() == "" || confirmpasstextBox.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all the passwords fields", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                SqlCommand check = new SqlCommand("SELECT password FROM Users WHERE username = @username", connect);
                check.Parameters.AddWithValue("@username", currentUser);
                SqlDataReader reader = check.ExecuteReader();
                if (reader.Read())
                {
                    if (reader["password"].ToString() == currentpasstextBox.Text)
                    {
                        if (newpasstextBox.Text == confirmpasstextBox.Text)
                        {
                            reader.Close();
                            SqlCommand update = new SqlCommand("UPDATE Users SET password = @password WHERE username = @username", connect);
                            update.Parameters.AddWithValue("@password", newpasstextBox.Text);
                            update.Parameters.AddWithValue("@username", currentUser);
                            update.ExecuteNonQuery();
                            MessageBox.Show("Password updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("New password and confirm password do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Current password is incorrect.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("User not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                reader.Close();
                connect.Close();
            }
        }
    }
}
