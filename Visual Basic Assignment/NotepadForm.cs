using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Visual_Basic_Assignment
{
    public partial class NotepadForm : Form
    {
        public NotepadForm()
        {
            InitializeComponent();
        }

        private void notepadTextBox_TextChanged(object sender, EventArgs e)
        {
            labelstatus.Text = "Characters: " + notepadTextBox.Text.Length;
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                notepadTextBox.Font = fontDialog1.Font;
            }
        }

        private void textColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                notepadTextBox.ForeColor = colorDialog1.Color;
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                notepadTextBox.Text = File.ReadAllText(openFileDialog1.FileName);
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog1.FileName, notepadTextBox.Text);
            }
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
           notepadTextBox.Clear();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            notepadTextBox.Cut();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            notepadTextBox.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            notepadTextBox.Paste();
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            notepadTextBox.SelectAll();
        }

        private void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (notepadTextBox.CanRedo)
            {
                notepadTextBox.Redo();
            }
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (notepadTextBox.CanUndo)
            {
                notepadTextBox.Undo();
            }
        }

        private void wordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            notepadTextBox.WordWrap = wordToolStripMenuItem.Checked;

            if (wordToolStripMenuItem.Checked)
            {
                notepadTextBox.ScrollBars = RichTextBoxScrollBars.Vertical;
            }
            else
            {
                notepadTextBox.ScrollBars = RichTextBoxScrollBars.Both;
            }
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog1.FileName, notepadTextBox.Text);
                MessageBox.Show("File Saved Successfully!", "Save As", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Simple Notepad\nCreated For the Student Management System", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            labeldatetime.Text = DateTime.Now.ToString("ddd, dd MMM yyyy hh:mm:ss tt");
        }
    }
}
