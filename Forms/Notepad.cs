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
            ToolStripMenuItem undoItem = new ToolStripMenuItem("Undo");
            undoItem.Click += new EventHandler(undoItem_Click);
            contextMenuStrip2.Items.Add(undoItem);

            ToolStripMenuItem cutItem = new ToolStripMenuItem("Cut");
            cutItem.Click += new EventHandler(cutItem_Click);
            contextMenuStrip2.Items.Add(cutItem);

            ToolStripMenuItem copyItem = new ToolStripMenuItem("Copy");
            copyItem.Click += new EventHandler(copyItem_Click);
            contextMenuStrip2.Items.Add(copyItem);

            ToolStripMenuItem pasteItem = new ToolStripMenuItem("Paste");
            pasteItem.Click += new EventHandler(pasteItem_Click);
            contextMenuStrip2.Items.Add(pasteItem);

            ToolStripMenuItem deleteItem = new ToolStripMenuItem("Delete");
            deleteItem.Click += new EventHandler(deleteItem_Click);
            contextMenuStrip2.Items.Add(deleteItem);

            contextMenuStrip2.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem selectAllItem = new ToolStripMenuItem("Select All");
            selectAllItem.Click += new EventHandler(selectAllItem_Click);
            contextMenuStrip2.Items.Add(selectAllItem);

            textBox1.ContextMenuStrip = contextMenuStrip2;

            this.FormClosing += new FormClosingEventHandler(Notepad_FormClosing);
        }

        private void Notepad_Load(object sender, EventArgs e)
        {
            textBox1.ScrollBars = ScrollBars.Both;
            textBox1.WordWrap = true;
            wordWrapToolStripMenuItem.Checked = true;
            UpdateTitle();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (suppressChange)
            {
                return;
            }
            modified = true;
            UpdateTitle();
        }

        private void SetText(string text)
        {
            suppressChange = true;
            textBox1.Text = text;
            suppressChange = false;
            modified = false;
            UpdateTitle();
        }

        private void UpdateTitle()
        {
            string name;
            if (currentPath == null)
            {
                name = "Untitled";
            }
            else
            {
                name = Path.GetFileName(currentPath);
            }

            string star;
            if (modified)
            {
                star = "*";
            }
            else
            {
                star = "";
            }

            this.Text = star + name + " - Notepad";
        }

        private bool ConfirmSave()
        {
            if (!modified)
            {
                return true;
            }

            DialogResult result = MessageBox.Show(
                "Save changes?",
                "Notepad",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                return Save(false);
            }
            if (result == DialogResult.Cancel)
            {
                return false;
            }
            return true;
        }

        private bool Save(bool saveAs)
        {
            string path = currentPath;

            if (saveAs || string.IsNullOrEmpty(path))
            {
                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Title = "Save As";
                dialog.Filter =
                    "Text files (*.txt)|*.txt|" +
                    "All files (*.*)|*.*|" +
                    "C# (*.cs)|*.cs|" +
                    "HTML (*.html)|*.html|" +
                    "XML (*.xml)|*.xml|" +
                    "JSON (*.json)|*.json|" +
                    "INI (*.ini)|*.ini";

                if (string.IsNullOrEmpty(path))
                {
                    dialog.FileName = "Untitled.txt";
                }
                else
                {
                    dialog.FileName = Path.GetFileName(path);
                }

                DialogResult r = dialog.ShowDialog();
                if (r != DialogResult.OK)
                {
                    return false;
                }
                path = dialog.FileName;
            }

            try
            {
                File.WriteAllText(path, textBox1.Text, Encoding.UTF8);
                currentPath = path;
                modified = false;
                UpdateTitle();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Save error: " + ex.Message);
                return false;
            }
        }
        private string Prompt(string label, string title)
        {
            Form form = new Form();
            form.Text = title;
            form.Width = 380;
            form.Height = 120;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterParent;

            Label lbl = new Label();
            lbl.Text = label;
            lbl.Left = 10;
            lbl.Top = 10;
            lbl.Width = 340;
            form.Controls.Add(lbl);

            TextBox tb = new TextBox();
            tb.Left = 10;
            tb.Top = 32;
            tb.Width = 340;
            form.Controls.Add(tb);

            Button okButton = new Button();
            okButton.Text = "OK";
            okButton.Left = 200;
            okButton.Top = 60;
            okButton.Width = 75;
            okButton.DialogResult = DialogResult.OK;
            form.Controls.Add(okButton);

            Button cancelButton = new Button();
            cancelButton.Text = "Cancel";
            cancelButton.Left = 280;
            cancelButton.Top = 60;
            cancelButton.Width = 75;
            cancelButton.DialogResult = DialogResult.Cancel;
            form.Controls.Add(cancelButton);

            form.AcceptButton = okButton;
            form.CancelButton = cancelButton;

            DialogResult result = form.ShowDialog();

            if (result == DialogResult.OK)
            {
                return tb.Text;
            }
            return null;
        }

        private void createToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ConfirmSave())
            {
                return;
            }

            SetText("");
            currentPath = null;
            UpdateTitle();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ConfirmSave())
            {
                return;
            }

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Open";
            dialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

            DialogResult r = dialog.ShowDialog();
            if (r != DialogResult.OK)
            {
                return;
            }

            try
            {
                string text = File.ReadAllText(dialog.FileName, Encoding.UTF8);
                SetText(text);
                currentPath = dialog.FileName;
                UpdateTitle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Open error: " + ex.Message);
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Save(false);
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Save(true);
        }

        private void linkParametrsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Drawing.Printing.PrintDocument doc = new System.Drawing.Printing.PrintDocument();
            PageSetupDialog dialog = new PageSetupDialog();
            dialog.Document = doc;

            try
            {
                dialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Drawing.Printing.PrintDocument doc = new System.Drawing.Printing.PrintDocument();
            string textToPrint = textBox1.Text;
            Font printFont = textBox1.Font;

            doc.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(
                delegate (object s, System.Drawing.Printing.PrintPageEventArgs args)
                {
                    args.Graphics.DrawString(
                        textToPrint,
                        printFont,
                        Brushes.Black,
                        args.MarginBounds,
                        StringFormat.GenericDefault);
                    args.HasMorePages = false;
                });

            PrintDialog dialog = new PrintDialog();
            dialog.Document = doc;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    doc.Print();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Print error: " + ex.Message);
                }
            }
        }

        private void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox1.CanUndo)
            {
                textBox1.Undo();
            }
        }

        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Cut();
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Copy();
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Paste();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.SelectedText = "";
        }

        private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.SelectAll();
        }

        private void searchBingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string query = textBox1.SelectedText;

            if (query == null || query.Trim() == "")
            {
                MessageBox.Show("Select some text first.");
                return;
            }

            string url = "https://www.bing.com/search?q=" + Uri.EscapeDataString(query);

            try
            {
                System.Diagnostics.Process.Start(url);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void findToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string query = Prompt("Find:", "Find");

            if (query == null || query == "")
            {
                return;
            }

            int index = textBox1.Text.IndexOf(query, StringComparison.CurrentCultureIgnoreCase);

            if (index < 0)
            {
                MessageBox.Show("Text not found.");
                return;
            }

            textBox1.Select(index, query.Length);
            textBox1.ScrollToCaret();
            textBox1.Focus();
        }

        private void findNextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string query = Prompt("Find next:", "Find");

            if (query == null || query == "")
            {
                return;
            }

            int start = textBox1.SelectionStart + textBox1.SelectionLength;

            if (start > textBox1.Text.Length)
            {
                start = textBox1.Text.Length;
            }

            int index = textBox1.Text.IndexOf(
                query,
                start,
                StringComparison.CurrentCultureIgnoreCase);

            if (index < 0)
            {
                MessageBox.Show("Text not found.");
                return;
            }

            textBox1.Select(index, query.Length);
            textBox1.ScrollToCaret();
            textBox1.Focus();
        }

        private void replaceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string findText = Prompt("Find:", "Replace");

            if (findText == null || findText == "")
            {
                return;
            }

            string replaceText = Prompt("Replace with:", "Replace");

            if (replaceText == null)
            {
                return;
            }

            string oldText = textBox1.Text;
            string newText = oldText.Replace(findText, replaceText);

            if (newText == oldText)
            {
                MessageBox.Show("Nothing to replace.");
                return;
            }

            SetText(newText);
            modified = true;
            UpdateTitle();
        }

        private void goToToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string input = Prompt("Go to line:", "Go To");

            if (input == null || input == "")
            {
                return;
            }

            int lineNumber;
            bool ok = int.TryParse(input, out lineNumber);

            if (!ok || lineNumber < 1)
            {
                return;
            }

            int position = 0;
            int currentLine = 1;

            foreach (char ch in textBox1.Text)
            {
                if (currentLine >= lineNumber)
                {
                    break;
                }
                if (ch == '\n')
                {
                    currentLine++;
                }
                position++;
            }

            if (position > textBox1.Text.Length)
            {
                position = textBox1.Text.Length;
            }

            textBox1.SelectionStart = position;
            textBox1.ScrollToCaret();
            textBox1.Focus();
        }

        private void dateTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string now = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            textBox1.SelectedText = now;
        }

        private void wordWrapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox1.WordWrap)
            {
                textBox1.WordWrap = false;
                wordWrapToolStripMenuItem.Checked = false;
            }
            else
            {
                textBox1.WordWrap = true;
                wordWrapToolStripMenuItem.Checked = true;
            }
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog dialog = new FontDialog();
            dialog.Font = textBox1.Font;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                textBox1.Font = dialog.Font;
            }
        }

        private void zoomInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            float newSize = textBox1.Font.Size + 1f;

            if (newSize > 72f)
            {
                newSize = 72f;
            }

            textBox1.Font = new Font(textBox1.Font.FontFamily, newSize, textBox1.Font.Style);
        }

        private void zoomOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            float newSize = textBox1.Font.Size - 1f;

            if (newSize < 6f)
            {
                newSize = 6f;
            }

            textBox1.Font = new Font(textBox1.Font.FontFamily, newSize, textBox1.Font.Style);
        }

        private void zoomResetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Font = new Font(textBox1.Font.FontFamily, 9f, textBox1.Font.Style);
        }

        private void statusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int chars = textBox1.TextLength;
            int lines = textBox1.Lines.Length;
            MessageBox.Show("Chars: " + chars + "\nLines: " + lines, "Status");
        }

        private void viewHelpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Notepad - educational project.\nAll menu items are functional.",
                "Help");
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Notepad\nVersion 1.0\nLesson4._1", "About");
        }

        private void undoItem_Click(object sender, EventArgs e)
        {
            if (textBox1.CanUndo)
            {
                textBox1.Undo();
            }
        }

        private void cutItem_Click(object sender, EventArgs e)
        {
            textBox1.Cut();
        }

        private void copyItem_Click(object sender, EventArgs e)
        {
            textBox1.Copy();
        }

        private void pasteItem_Click(object sender, EventArgs e)
        {
            textBox1.Paste();
        }

        private void deleteItem_Click(object sender, EventArgs e)
        {
            textBox1.SelectedText = "";
        }

        private void selectAllItem_Click(object sender, EventArgs e)
        {
            textBox1.SelectAll();
        }

        // ---------- Closing ----------

        private void Notepad_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!ConfirmSave())
            {
                e.Cancel = true;
            }
        }
    }
}