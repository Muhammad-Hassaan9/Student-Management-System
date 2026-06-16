using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Visual_Basic_Assignment
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void feecalculatorbutton_Click(object sender, EventArgs e)
        {
            FeeCalculatorForm f2 = new FeeCalculatorForm();
            f2.Show();
            this.Hide();
        }

        private void markscalculatorbutton_Click(object sender, EventArgs e)
        {
            MarksCalculatorForm f3 = new MarksCalculatorForm();
            f3.Show();
            this.Hide();
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void aboutbutton_Click(object sender, EventArgs e)
        {
            AboutForm af = new AboutForm();
            af.Show();
            this.Hide();
        }

        private void notepadbutton_Click(object sender, EventArgs e)
        {
            NotepadForm np = new NotepadForm();
            np.Show();
        }

        private void settingbutton_Click(object sender, EventArgs e)
        {
            SettingForm sf = new SettingForm();
            sf.Show();
            this.Hide();
        }

        private void studentsbutton_Click(object sender, EventArgs e)
        {
            StudentForm sf = new StudentForm();
            sf.Show();
            this.Hide();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timeLabel.Text = DateTime.Now.ToString("hh:mm:ss tt");
            DateLabel.Text = DateTime.Now.ToString("dddd, MMM dd, yyyy");
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            loginasvalueLabel.Text = LoginForm.userName;
        }
    }
}
