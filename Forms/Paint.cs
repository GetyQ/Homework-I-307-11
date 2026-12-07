using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Forms
{
    public partial class Paint : Form
    {
        private Bitmap bmp;
        private bool drawing = false;
        private Point startPt;
        private Point prevPt;
        private Color col = Color.Black;
        private int size = 3;
        private string tool = "pen";
        private bool fillShape = false;

        public Paint()
        {
            InitializeComponent();
            bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            pictureBox1.Image = bmp;
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (tool == "text")
            {
                string s = Microsoft.VisualBasic.Interaction.InputBox("Enter text", "Text");
                using (Graphics g = Graphics.FromImage(bmp))
                using (Brush b = new SolidBrush(col))
                using (Font f = new Font("Arial", size + 12))
                {
                    g.DrawString(s, f, b, e.Location);
                }
                pictureBox1.Refresh();
                return;
            }

            drawing = true;
            startPt = e.Location;
            prevPt = e.Location;
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!drawing) return;

            if (tool == "pen")
            {
                using (Graphics g = Graphics.FromImage(bmp))
                using (Pen p = new Pen(col, size))
                {
                    g.DrawLine(p, prevPt, e.Location);
                }
                prevPt = e.Location;
                pictureBox1.Refresh();
            }
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            if (!drawing) return;
            drawing = false;

            using (Graphics g = Graphics.FromImage(bmp))
            using (Pen p = new Pen(col, size))
            using (Brush b = new SolidBrush(col))
            {
                int x = Math.Min(startPt.X, e.X);
                int y = Math.Min(startPt.Y, e.Y);
                int w = Math.Abs(e.X - startPt.X);
                int h = Math.Abs(e.Y - startPt.Y);

                switch (tool)
                {
                    case "square":
                        int side = Math.Max(w, h);
                        g.DrawRectangle(p, x, y, side, side);
                        break;
                    case "ellipse":
                        if (fillShape) g.FillEllipse(b, x, y, w, h);
                        else g.DrawEllipse(p, x, y, w, h);
                        break;
                    case "triangle":
                        Point[] tri = { new Point(x + w / 2, y), new Point(x, y + h), new Point(x + w, y + h) };
                        if (fillShape) g.FillPolygon(b, tri);
                        else g.DrawPolygon(p, tri);
                        break;
                    case "diamond":
                        Point[] dia = { new Point(x + w / 2, y), new Point(x + w, y + h / 2), new Point(x + w / 2, y + h), new Point(x, y + h / 2) };
                        if (fillShape) g.FillPolygon(b, dia);
                        else g.DrawPolygon(p, dia);
                        break;
                    case "cross":
                        g.DrawLine(p, x, y, x + w, y + h);
                        g.DrawLine(p, x + w, y, x, y + h);
                        break;
                    case "star":
                        int cx = x + w / 2;
                        int cy = y + h / 2;
                        int r1 = Math.Min(w, h) / 2;
                        int r2 = r1 / 2;
                        Point[] pts = new Point[10];
                        for (int i = 0; i < 10; i++)
                        {
                            int r = (i % 2 == 0) ? r1 : r2;
                            double ang = -Math.PI / 2 + i * Math.PI / 5;
                            pts[i] = new Point(cx + (int)(Math.Cos(ang) * r), cy + (int)(Math.Sin(ang) * r));
                        }
                        if (fillShape) g.FillPolygon(b, pts);
                        else g.DrawPolygon(p, pts);
                        break;
                    case "line":
                        g.DrawLine(p, startPt, e.Location);
                        break;
                }
            }

            pictureBox1.Refresh();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog d = new SaveFileDialog();
            d.Filter = "PNG (*.png)|*.png";
            if (d.ShowDialog() == DialogResult.OK)
                bmp.Save(d.FileName, ImageFormat.Png);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            using (Graphics g = Graphics.FromImage(bmp))
                g.Clear(Color.White);
            pictureBox1.Refresh();
        }

        private void btnPen_Click(object sender, EventArgs e) { tool = "pen"; col = Color.Black; }
        private void btnEraser_Click(object sender, EventArgs e) { tool = "pen"; col = Color.White; }
        private void btnText_Click(object sender, EventArgs e) { tool = "text"; }
        private void btnFillOn_Click(object sender, EventArgs e) { fillShape = true; }
        private void btnFillOff_Click(object sender, EventArgs e) { fillShape = false; }
        private void btnFillBackColor_Click(object sender, EventArgs e)
        {
            using (Graphics g = Graphics.FromImage(bmp))
                g.Clear(col);
            pictureBox1.Refresh();
        }

        private void btnSize2_Click(object sender, EventArgs e) { size = 2; }
        private void btnSize4_Click(object sender, EventArgs e) { size = 4; }
        private void btnSize7_Click(object sender, EventArgs e) { size = 7; }
        private void btnSize12_Click(object sender, EventArgs e) { size = 12; }
        private void btnSize18_Click(object sender, EventArgs e) { size = 18; }
        private void btnSizeReset_Click(object sender, EventArgs e) { size = 3; }

        private void btnPalette_Click(object sender, EventArgs e)
        {
            ColorDialog d = new ColorDialog();
            d.Color = col;
            if (d.ShowDialog() == DialogResult.OK) col = d.Color;
        }

        private void btnBlack_Click(object sender, EventArgs e) { col = Color.Black; }
        private void btnRed_Click(object sender, EventArgs e) { col = Color.Red; }
        private void btnGreen_Click(object sender, EventArgs e) { col = Color.Green; }
        private void btnBlue_Click(object sender, EventArgs e) { col = Color.Blue; }
        private void btnYellow_Click(object sender, EventArgs e) { col = Color.Yellow; }
        private void btnOrange_Click(object sender, EventArgs e) { col = Color.Orange; }
        private void btnPurple_Click(object sender, EventArgs e) { col = Color.Purple; }
        private void btnWhite_Click(object sender, EventArgs e) { col = Color.White; }

        private void btnLine_Click(object sender, EventArgs e) { tool = "line"; }
        private void btnSquare_Click(object sender, EventArgs e) { tool = "square"; }
        private void btnEllipse_Click(object sender, EventArgs e) { tool = "ellipse"; }
        private void btnTriangle_Click(object sender, EventArgs e) { tool = "triangle"; }
        private void btnDiamond_Click(object sender, EventArgs e) { tool = "diamond"; }
        private void btnCross_Click(object sender, EventArgs e) { tool = "cross"; }
        private void btnStar_Click(object sender, EventArgs e) { tool = "star"; }

        private void newToolStripMenuItem_Click(object sender, EventArgs e) => btnClear_Click(sender, e);

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog d = new OpenFileDialog();
            d.Filter = "Image files (*.png;*.jpg;*.bmp)|*.png;*.jpg;*.bmp|All files (*.*)|*.*";
            if (d.ShowDialog() == DialogResult.OK)
            {
                bmp = new Bitmap(d.FileName);
                pictureBox1.Image = bmp;
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e) => btnSave_Click(sender, e);
        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e) => btnSave_Click(sender, e);

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PrintDialog d = new PrintDialog();
            d.ShowDialog();
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e) => btnPalette_Click(sender, e);

        private void zoomInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pictureBox1.Width = (int)(pictureBox1.Width * 1.2);
            pictureBox1.Height = (int)(pictureBox1.Height * 1.2);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void zoomOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pictureBox1.Width = (int)(pictureBox1.Width / 1.2);
            pictureBox1.Height = (int)(pictureBox1.Height / 1.2);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void zoomResetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            pictureBox1.Width = bmp.Width;
            pictureBox1.Height = bmp.Height;
            pictureBox1.SizeMode = PictureBoxSizeMode.Normal;
        }
    }
}