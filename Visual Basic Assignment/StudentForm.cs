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
    public partial class StudentForm : Form
    {
        public StudentForm()
        {
            InitializeComponent();
        }

        private void closebutton_Click(object sender, EventArgs e)
        {
            MainForm M_f = new MainForm();
            M_f.Show();
            this.Hide();
        }

        private void deletebutton_Click(object sender, EventArgs e)
        {
            SqlConnection connect = new SqlConnection("Data Source=HASSAAN-PC\\SQLEXPRESS; Initial Catalog = StudentManagementSystemDB; Integrated Security=True");
            connect.Open();

        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            fullnametextBox.Clear();
            regnotextBox.Clear();
            agetextBox.Clear();
            emailtextBox.Clear();
            degreecomboBox.SelectedIndex = -1;
            addresstextBox.Clear();
            if (maleradioButton.Checked)
            {
                
            }
            else if (femaleradioButton.Checked)
            {

            }
            else
            {

            }
        }

        private void updatebutton_Click(object sender, EventArgs e)
        {
            SqlConnection connect = new SqlConnection("Data Source=HASSAAN-PC\\SQLEXPRESS; Initial Catalog = StudentManagementSystemDB; Integrated Security=True");
            connect.Open();
        }
    }
}
