using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lesson4._1
{
    public partial class Notepad : Form
    {
        private string currentPath = null;
        private bool modified = false;
        private bool suppressChange = false;

        public Notepad()
        {
            InitializeComponent();
            this.FormClosing += Notepad_FormClosing;
        }

        private void Notepad_Load(object sender, EventArgs e)
        {
            richTextBox1.WordWrap = true;
            wordWrapToolStripMenuItem.Checked = true;
            UpdateTitle();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            if (suppressChange) return;
            modified = true;
            UpdateTitle();
        }

        private void SetText(string text)
        {
            suppressChange = true;
            richTextBox1.Text = text;
            suppressChange = false;
            modified = false;
            UpdateTitle();
        }

        private void UpdateTitle()
        {
            string name = currentPath == null ? "Untitled" : Path.GetFileName(currentPath);
            string star = modified ? "*" : "";
            this.Text = star + name + " - Notepad";
        }

        private bool ConfirmSave()
        {
            if (!modified) return true;

            DialogResult result = MessageBox.Show(
                "Save changes?", "Notepad",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (result == DialogResult.Yes) return Save(false);
            if (result == DialogResult.Cancel) return false;
            return true;
        }

        private bool Save(bool saveAs)
        {
            string path = currentPath;

            if (saveAs || string.IsNullOrEmpty(path))
            {
                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Title = "Save As";
                dialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                dialog.FileName = string.IsNullOrEmpty(path) ? "Untitled.txt" : Path.GetFileName(path);

                if (dialog.ShowDialog() != DialogResult.OK) return false;
                path = dialog.FileName;
            }

            File.WriteAllText(path, richTextBox1.Text, Encoding.UTF8);
            currentPath = path;
            modified = false;
            UpdateTitle();
            return true;
        }

        private void createToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ConfirmSave()) return;
            SetText("");
            currentPath = null;
            UpdateTitle();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ConfirmSave()) return;

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Open";
            dialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

            if (dialog.ShowDialog() != DialogResult.OK) return;

            SetText(File.ReadAllText(dialog.FileName, Encoding.UTF8));
            currentPath = dialog.FileName;
            UpdateTitle();
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Save(false);
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Save(true);
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Drawing.Printing.PrintDocument doc = new System.Drawing.Printing.PrintDocument();
            doc.PrintPage += (s, args) =>
            {
                args.Graphics.DrawString(richTextBox1.Text, richTextBox1.Font,
                    Brushes.Black, args.MarginBounds);
            };

            new PrintDialog { Document = doc }.ShowDialog();
            doc.Print();
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBox1.CanUndo) richTextBox1.Undo();
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectedText = "";
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectAll();
        }

        private void wordWrapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.WordWrap = !richTextBox1.WordWrap;
            wordWrapToolStripMenuItem.Checked = richTextBox1.WordWrap;
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog dialog = new FontDialog();
            dialog.Font = richTextBox1.Font;
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.Font = dialog.Font;
            }
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColorDialog dialog = new ColorDialog();
            dialog.Color = richTextBox1.ForeColor;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.ForeColor = dialog.Color;
            }
        }

        private void zoomInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            float newSize = Math.Min(richTextBox1.Font.Size + 1f, 72f);
            richTextBox1.Font = new Font(richTextBox1.Font.FontFamily, newSize, richTextBox1.Font.Style);
        }

        private void zoomOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            float newSize = Math.Max(richTextBox1.Font.Size - 1f, 6f);
            richTextBox1.Font = new Font(richTextBox1.Font.FontFamily, newSize, richTextBox1.Font.Style);
        }

        private void zoomResetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Font = new Font(richTextBox1.Font.FontFamily, 9f, richTextBox1.Font.Style);
        }

        private void Notepad_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!ConfirmSave()) e.Cancel = true;
        }

        private void formatToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}