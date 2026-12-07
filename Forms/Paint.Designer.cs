using System.Drawing;

namespace Forms
{
    partial class Paint
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            newToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            saveAsToolStripMenuItem = new ToolStripMenuItem();
            printToolStripMenuItem = new ToolStripMenuItem();
            formatToolStripMenuItem = new ToolStripMenuItem();
            colorToolStripMenuItem = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            zoomToolStripMenuItem = new ToolStripMenuItem();
            zoomInToolStripMenuItem = new ToolStripMenuItem();
            zoomOutToolStripMenuItem = new ToolStripMenuItem();
            zoomResetToolStripMenuItem = new ToolStripMenuItem();
            panelFile = new Panel();
            btnSave = new Button();
            labelFile = new Label();
            panelTools = new Panel();
            btnPen = new Button();
            btnEraser = new Button();
            btnClear = new Button();
            btnText = new Button();
            btnFillOn = new Button();
            btnFillOff = new Button();
            labelTools = new Label();
            panelSize = new Panel();
            btnSize2 = new Button();
            btnSize4 = new Button();
            btnSize7 = new Button();
            btnSize12 = new Button();
            btnSize18 = new Button();
            btnSizeReset = new Button();
            labelSize = new Label();
            panelPalette = new Panel();
            btnPalette = new Button();
            labelPalette = new Label();
            panelShapes = new Panel();
            btnLine = new Button();
            btnSquare = new Button();
            btnEllipse = new Button();
            btnDiamond = new Button();
            btnCross = new Button();
            btnStar = new Button();
            btnTriangle = new Button();
            btnFillBackColor = new Button();
            labelShapes = new Label();
            panelColors = new Panel();
            btnBlack = new Button();
            btnRed = new Button();
            btnGreen = new Button();
            btnBlue = new Button();
            btnYellow = new Button();
            btnOrange = new Button();
            btnPurple = new Button();
            btnWhite = new Button();
            labelColors = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            menuStrip1.SuspendLayout();
            panelFile.SuspendLayout();
            panelTools.SuspendLayout();
            panelSize.SuspendLayout();
            panelPalette.SuspendLayout();
            panelShapes.SuspendLayout();
            panelColors.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Location = new Point(12, 105);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(776, 428);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.MouseDown += pictureBox1_MouseDown;
            pictureBox1.MouseMove += pictureBox1_MouseMove;
            pictureBox1.MouseUp += pictureBox1_MouseUp;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, formatToolStripMenuItem, viewToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem, newToolStripMenuItem, saveToolStripMenuItem, saveAsToolStripMenuItem, printToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(114, 22);
            openToolStripMenuItem.Text = "&Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // newToolStripMenuItem
            // 
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.Size = new Size(114, 22);
            newToolStripMenuItem.Text = "&New";
            newToolStripMenuItem.Click += newToolStripMenuItem_Click;
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(114, 22);
            saveToolStripMenuItem.Text = "&Save";
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            // 
            // saveAsToolStripMenuItem
            // 
            saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            saveAsToolStripMenuItem.Size = new Size(114, 22);
            saveAsToolStripMenuItem.Text = "Save &As";
            saveAsToolStripMenuItem.Click += saveAsToolStripMenuItem_Click;
            // 
            // printToolStripMenuItem
            // 
            printToolStripMenuItem.Name = "printToolStripMenuItem";
            printToolStripMenuItem.Size = new Size(114, 22);
            printToolStripMenuItem.Text = "&Print";
            printToolStripMenuItem.Click += printToolStripMenuItem_Click;
            // 
            // formatToolStripMenuItem
            // 
            formatToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { colorToolStripMenuItem });
            formatToolStripMenuItem.Name = "formatToolStripMenuItem";
            formatToolStripMenuItem.Size = new Size(57, 20);
            formatToolStripMenuItem.Text = "F&ormat";
            // 
            // colorToolStripMenuItem
            // 
            colorToolStripMenuItem.Name = "colorToolStripMenuItem";
            colorToolStripMenuItem.Size = new Size(107, 22);
            colorToolStripMenuItem.Text = "&Color...";
            colorToolStripMenuItem.Click += colorToolStripMenuItem_Click;
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { zoomToolStripMenuItem });
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(44, 20);
            viewToolStripMenuItem.Text = "&View";
            // 
            // zoomToolStripMenuItem
            // 
            zoomToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { zoomInToolStripMenuItem, zoomOutToolStripMenuItem, zoomResetToolStripMenuItem });
            zoomToolStripMenuItem.Name = "zoomToolStripMenuItem";
            zoomToolStripMenuItem.Size = new Size(106, 22);
            zoomToolStripMenuItem.Text = "&Zoom";
            // 
            // zoomInToolStripMenuItem
            // 
            zoomInToolStripMenuItem.Name = "zoomInToolStripMenuItem";
            zoomInToolStripMenuItem.Size = new Size(137, 22);
            zoomInToolStripMenuItem.Text = "Zoom &In";
            zoomInToolStripMenuItem.Click += zoomInToolStripMenuItem_Click;
            // 
            // zoomOutToolStripMenuItem
            // 
            zoomOutToolStripMenuItem.Name = "zoomOutToolStripMenuItem";
            zoomOutToolStripMenuItem.Size = new Size(137, 22);
            zoomOutToolStripMenuItem.Text = "Zoom &Out";
            zoomOutToolStripMenuItem.Click += zoomOutToolStripMenuItem_Click;
            // 
            // zoomResetToolStripMenuItem
            // 
            zoomResetToolStripMenuItem.Name = "zoomResetToolStripMenuItem";
            zoomResetToolStripMenuItem.Size = new Size(137, 22);
            zoomResetToolStripMenuItem.Text = "&Reset Zoom";
            zoomResetToolStripMenuItem.Click += zoomResetToolStripMenuItem_Click;
            // 
            // panelFile
            // 
            panelFile.Controls.Add(btnSave);
            panelFile.Controls.Add(labelFile);
            panelFile.Location = new Point(12, 27);
            panelFile.Name = "panelFile";
            panelFile.Size = new Size(62, 72);
            panelFile.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(12, 14);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(41, 44);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // labelFile
            // 
            labelFile.AutoSize = true;
            labelFile.Location = new Point(6, 74);
            labelFile.Name = "labelFile";
            labelFile.Size = new Size(27, 15);
            labelFile.TabIndex = 3;
            labelFile.Text = "File";
            // 
            // panelTools
            // 
            panelTools.Controls.Add(btnPen);
            panelTools.Controls.Add(btnEraser);
            panelTools.Controls.Add(btnClear);
            panelTools.Controls.Add(btnText);
            panelTools.Controls.Add(btnFillOn);
            panelTools.Controls.Add(btnFillOff);
            panelTools.Controls.Add(labelTools);
            panelTools.Location = new Point(80, 27);
            panelTools.Name = "panelTools";
            panelTools.Size = new Size(116, 72);
            panelTools.TabIndex = 3;
            // 
            // btnPen
            // 
            btnPen.Location = new Point(12, 7);
            btnPen.Name = "btnPen";
            btnPen.Size = new Size(27, 28);
            btnPen.TabIndex = 12;
            btnPen.Text = "Pen";
            btnPen.UseVisualStyleBackColor = true;
            btnPen.Click += btnPen_Click;
            // 
            // btnEraser
            // 
            btnEraser.Location = new Point(45, 7);
            btnEraser.Name = "btnEraser";
            btnEraser.Size = new Size(27, 28);
            btnEraser.TabIndex = 13;
            btnEraser.Text = "Ers";
            btnEraser.UseVisualStyleBackColor = true;
            btnEraser.Click += btnEraser_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(78, 7);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(27, 28);
            btnClear.TabIndex = 14;
            btnClear.Text = "CL";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnText
            // 
            btnText.Location = new Point(12, 39);
            btnText.Name = "btnText";
            btnText.Size = new Size(27, 28);
            btnText.TabIndex = 15;
            btnText.Text = "Txt";
            btnText.UseVisualStyleBackColor = true;
            btnText.Click += btnText_Click;
            // 
            // btnFillOn
            // 
            btnFillOn.Location = new Point(45, 39);
            btnFillOn.Name = "btnFillOn";
            btnFillOn.Size = new Size(27, 28);
            btnFillOn.TabIndex = 16;
            btnFillOn.Text = "Fill+";
            btnFillOn.UseVisualStyleBackColor = true;
            btnFillOn.Click += btnFillOn_Click;
            // 
            // btnFillOff
            // 
            btnFillOff.Location = new Point(78, 39);
            btnFillOff.Name = "btnFillOff";
            btnFillOff.Size = new Size(27, 28);
            btnFillOff.TabIndex = 17;
            btnFillOff.Text = "Fill-";
            btnFillOff.UseVisualStyleBackColor = true;
            btnFillOff.Click += btnFillOff_Click;
            // 
            // labelTools
            // 
            labelTools.AutoSize = true;
            labelTools.Location = new Point(37, 74);
            labelTools.Name = "labelTools";
            labelTools.Size = new Size(37, 15);
            labelTools.TabIndex = 3;
            labelTools.Text = "Tools";
            // 
            // panelSize
            // 
            panelSize.Controls.Add(btnSize2);
            panelSize.Controls.Add(btnSize4);
            panelSize.Controls.Add(btnSize7);
            panelSize.Controls.Add(btnSize12);
            panelSize.Controls.Add(btnSize18);
            panelSize.Controls.Add(btnSizeReset);
            panelSize.Controls.Add(labelSize);
            panelSize.Location = new Point(202, 27);
            panelSize.Name = "panelSize";
            panelSize.Size = new Size(116, 72);
            panelSize.TabIndex = 4;
            // 
            // btnSize2
            // 
            btnSize2.Location = new Point(12, 7);
            btnSize2.Name = "btnSize2";
            btnSize2.Size = new Size(27, 28);
            btnSize2.TabIndex = 18;
            btnSize2.Text = "2";
            btnSize2.UseVisualStyleBackColor = true;
            btnSize2.Click += btnSize2_Click;
            // 
            // btnSize4
            // 
            btnSize4.Location = new Point(45, 7);
            btnSize4.Name = "btnSize4";
            btnSize4.Size = new Size(27, 28);
            btnSize4.TabIndex = 19;
            btnSize4.Text = "4";
            btnSize4.UseVisualStyleBackColor = true;
            btnSize4.Click += btnSize4_Click;
            // 
            // btnSize7
            // 
            btnSize7.Location = new Point(78, 7);
            btnSize7.Name = "btnSize7";
            btnSize7.Size = new Size(27, 28);
            btnSize7.TabIndex = 20;
            btnSize7.Text = "7";
            btnSize7.UseVisualStyleBackColor = true;
            btnSize7.Click += btnSize7_Click;
            // 
            // btnSize12
            // 
            btnSize12.Location = new Point(12, 39);
            btnSize12.Name = "btnSize12";
            btnSize12.Size = new Size(27, 28);
            btnSize12.TabIndex = 21;
            btnSize12.Text = "12";
            btnSize12.UseVisualStyleBackColor = true;
            btnSize12.Click += btnSize12_Click;
            // 
            // btnSize18
            // 
            btnSize18.Location = new Point(45, 39);
            btnSize18.Name = "btnSize18";
            btnSize18.Size = new Size(27, 28);
            btnSize18.TabIndex = 22;
            btnSize18.Text = "18";
            btnSize18.UseVisualStyleBackColor = true;
            btnSize18.Click += btnSize18_Click;
            // 
            // btnSizeReset
            // 
            btnSizeReset.Location = new Point(78, 39);
            btnSizeReset.Name = "btnSizeReset";
            btnSizeReset.Size = new Size(27, 28);
            btnSizeReset.TabIndex = 23;
            btnSizeReset.Text = "Rst";
            btnSizeReset.UseVisualStyleBackColor = true;
            btnSizeReset.Click += btnSizeReset_Click;
            // 
            // labelSize
            // 
            labelSize.AutoSize = true;
            labelSize.Location = new Point(37, 74);
            labelSize.Name = "labelSize";
            labelSize.Size = new Size(29, 15);
            labelSize.TabIndex = 3;
            labelSize.Text = "Size";
            // 
            // panelPalette
            // 
            panelPalette.Controls.Add(btnPalette);
            panelPalette.Controls.Add(labelPalette);
            panelPalette.Location = new Point(324, 27);
            panelPalette.Name = "panelPalette";
            panelPalette.Size = new Size(62, 72);
            panelPalette.TabIndex = 5;
            // 
            // btnPalette
            // 
            btnPalette.Location = new Point(12, 14);
            btnPalette.Name = "btnPalette";
            btnPalette.Size = new Size(42, 44);
            btnPalette.TabIndex = 5;
            btnPalette.Text = "Palette";
            btnPalette.UseVisualStyleBackColor = true;
            btnPalette.Click += btnPalette_Click;
            // 
            // labelPalette
            // 
            labelPalette.AutoSize = true;
            labelPalette.Location = new Point(6, 74);
            labelPalette.Name = "labelPalette";
            labelPalette.Size = new Size(43, 15);
            labelPalette.TabIndex = 3;
            labelPalette.Text = "Palette";
            // 
            // panelShapes
            // 
            panelShapes.Controls.Add(btnLine);
            panelShapes.Controls.Add(btnSquare);
            panelShapes.Controls.Add(btnEllipse);
            panelShapes.Controls.Add(btnDiamond);
            panelShapes.Controls.Add(btnCross);
            panelShapes.Controls.Add(btnStar);
            panelShapes.Controls.Add(btnTriangle);
            panelShapes.Controls.Add(btnFillBackColor);
            panelShapes.Controls.Add(labelShapes);
            panelShapes.Location = new Point(392, 27);
            panelShapes.Name = "panelShapes";
            panelShapes.Size = new Size(161, 72);
            panelShapes.TabIndex = 6;
            // 
            // btnLine
            // 
            btnLine.Location = new Point(18, 6);
            btnLine.Name = "btnLine";
            btnLine.Size = new Size(27, 28);
            btnLine.TabIndex = 18;
            btnLine.Text = "/";
            btnLine.UseVisualStyleBackColor = true;
            btnLine.Click += btnLine_Click;
            // 
            // btnSquare
            // 
            btnSquare.Location = new Point(51, 6);
            btnSquare.Name = "btnSquare";
            btnSquare.Size = new Size(27, 28);
            btnSquare.TabIndex = 19;
            btnSquare.Text = "□";
            btnSquare.UseVisualStyleBackColor = true;
            btnSquare.Click += btnSquare_Click;
            // 
            // btnEllipse
            // 
            btnEllipse.Location = new Point(84, 6);
            btnEllipse.Name = "btnEllipse";
            btnEllipse.Size = new Size(27, 28);
            btnEllipse.TabIndex = 20;
            btnEllipse.Text = "○";
            btnEllipse.UseVisualStyleBackColor = true;
            btnEllipse.Click += btnEllipse_Click;
            // 
            // btnTriangle
            // 
            btnTriangle.Location = new Point(117, 6);
            btnTriangle.Name = "btnTriangle";
            btnTriangle.Size = new Size(27, 28);
            btnTriangle.TabIndex = 24;
            btnTriangle.Text = "△";
            btnTriangle.UseVisualStyleBackColor = true;
            btnTriangle.Click += btnTriangle_Click;
            // 
            // btnDiamond
            // 
            btnDiamond.Location = new Point(18, 38);
            btnDiamond.Name = "btnDiamond";
            btnDiamond.Size = new Size(27, 28);
            btnDiamond.TabIndex = 21;
            btnDiamond.Text = "◇";
            btnDiamond.UseVisualStyleBackColor = true;
            btnDiamond.Click += btnDiamond_Click;
            // 
            // btnCross
            // 
            btnCross.Location = new Point(51, 38);
            btnCross.Name = "btnCross";
            btnCross.Size = new Size(27, 28);
            btnCross.TabIndex = 22;
            btnCross.Text = "x";
            btnCross.UseVisualStyleBackColor = true;
            btnCross.Click += btnCross_Click;
            // 
            // btnStar
            // 
            btnStar.Location = new Point(84, 38);
            btnStar.Name = "btnStar";
            btnStar.Size = new Size(27, 28);
            btnStar.TabIndex = 23;
            btnStar.Text = "☆";
            btnStar.UseVisualStyleBackColor = true;
            btnStar.Click += btnStar_Click;
            // 
            // btnFillBackColor
            // 
            btnFillBackColor.Location = new Point(117, 38);
            btnFillBackColor.Name = "btnFillBackColor";
            btnFillBackColor.Size = new Size(27, 28);
            btnFillBackColor.TabIndex = 25;
            btnFillBackColor.Text = "~";
            btnFillBackColor.UseVisualStyleBackColor = true;
            btnFillBackColor.Click += btnFillBackColor_Click;
            // 
            // labelShapes
            // 
            labelShapes.AutoSize = true;
            labelShapes.Location = new Point(60, 74);
            labelShapes.Name = "labelShapes";
            labelShapes.Size = new Size(43, 15);
            labelShapes.TabIndex = 3;
            labelShapes.Text = "Shapes";
            // 
            // panelColors
            // 
            panelColors.Controls.Add(btnBlack);
            panelColors.Controls.Add(btnRed);
            panelColors.Controls.Add(btnGreen);
            panelColors.Controls.Add(btnBlue);
            panelColors.Controls.Add(btnYellow);
            panelColors.Controls.Add(btnOrange);
            panelColors.Controls.Add(btnPurple);
            panelColors.Controls.Add(btnWhite);
            panelColors.Controls.Add(labelColors);
            panelColors.Location = new Point(559, 27);
            panelColors.Name = "panelColors";
            panelColors.Size = new Size(161, 72);
            panelColors.TabIndex = 7;
            // 
            // btnBlack
            // 
            btnBlack.BackColor = Color.Black;
            btnBlack.Location = new Point(17, 6);
            btnBlack.Name = "btnBlack";
            btnBlack.Size = new Size(27, 28);
            btnBlack.TabIndex = 26;
            btnBlack.UseVisualStyleBackColor = false;
            btnBlack.Click += btnBlack_Click;
            // 
            // btnRed
            // 
            btnRed.BackColor = Color.Red;
            btnRed.Location = new Point(50, 6);
            btnRed.Name = "btnRed";
            btnRed.Size = new Size(27, 28);
            btnRed.TabIndex = 27;
            btnRed.UseVisualStyleBackColor = false;
            btnRed.Click += btnRed_Click;
            // 
            // btnGreen
            // 
            btnGreen.BackColor = Color.Green;
            btnGreen.Location = new Point(83, 6);
            btnGreen.Name = "btnGreen";
            btnGreen.Size = new Size(27, 28);
            btnGreen.TabIndex = 28;
            btnGreen.UseVisualStyleBackColor = false;
            btnGreen.Click += btnGreen_Click;
            // 
            // btnBlue
            // 
            btnBlue.BackColor = Color.Blue;
            btnBlue.Location = new Point(116, 6);
            btnBlue.Name = "btnBlue";
            btnBlue.Size = new Size(27, 28);
            btnBlue.TabIndex = 29;
            btnBlue.UseVisualStyleBackColor = false;
            btnBlue.Click += btnBlue_Click;
            // 
            // btnYellow
            // 
            btnYellow.BackColor = Color.Yellow;
            btnYellow.Location = new Point(17, 38);
            btnYellow.Name = "btnYellow";
            btnYellow.Size = new Size(27, 28);
            btnYellow.TabIndex = 30;
            btnYellow.UseVisualStyleBackColor = false;
            btnYellow.Click += btnYellow_Click;
            // 
            // btnOrange
            // 
            btnOrange.BackColor = Color.Orange;
            btnOrange.Location = new Point(50, 38);
            btnOrange.Name = "btnOrange";
            btnOrange.Size = new Size(27, 28);
            btnOrange.TabIndex = 31;
            btnOrange.UseVisualStyleBackColor = false;
            btnOrange.Click += btnOrange_Click;
            // 
            // btnPurple
            // 
            btnPurple.BackColor = Color.Purple;
            btnPurple.Location = new Point(83, 38);
            btnPurple.Name = "btnPurple";
            btnPurple.Size = new Size(27, 28);
            btnPurple.TabIndex = 32;
            btnPurple.UseVisualStyleBackColor = false;
            btnPurple.Click += btnPurple_Click;
            // 
            // btnWhite
            // 
            btnWhite.BackColor = Color.White;
            btnWhite.Location = new Point(116, 38);
            btnWhite.Name = "btnWhite";
            btnWhite.Size = new Size(27, 28);
            btnWhite.TabIndex = 33;
            btnWhite.UseVisualStyleBackColor = false;
            btnWhite.Click += btnWhite_Click;
            // 
            // labelColors
            // 
            labelColors.AutoSize = true;
            labelColors.Location = new Point(60, 74);
            labelColors.Name = "labelColors";
            labelColors.Size = new Size(41, 15);
            labelColors.TabIndex = 3;
            labelColors.Text = "Colors";
            // 
            // Paint
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 545);
            Controls.Add(panelColors);
            Controls.Add(panelShapes);
            Controls.Add(panelPalette);
            Controls.Add(panelSize);
            Controls.Add(panelTools);
            Controls.Add(panelFile);
            Controls.Add(pictureBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Paint";
            Text = "Paint";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panelFile.ResumeLayout(false);
            panelFile.PerformLayout();
            panelTools.ResumeLayout(false);
            panelTools.PerformLayout();
            panelSize.ResumeLayout(false);
            panelSize.PerformLayout();
            panelPalette.ResumeLayout(false);
            panelPalette.PerformLayout();
            panelShapes.ResumeLayout(false);
            panelShapes.PerformLayout();
            panelColors.ResumeLayout(false);
            panelColors.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private ToolStripMenuItem printToolStripMenuItem;
        private ToolStripMenuItem formatToolStripMenuItem;
        private ToolStripMenuItem colorToolStripMenuItem;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem zoomToolStripMenuItem;
        private ToolStripMenuItem zoomInToolStripMenuItem;
        private ToolStripMenuItem zoomOutToolStripMenuItem;
        private ToolStripMenuItem zoomResetToolStripMenuItem;
        private Panel panelFile;
        private Button btnSave;
        private Label labelFile;
        private Panel panelTools;
        private Button btnPen;
        private Button btnEraser;
        private Button btnClear;
        private Button btnText;
        private Button btnFillOn;
        private Button btnFillOff;
        private Label labelTools;
        private Panel panelSize;
        private Button btnSize2;
        private Button btnSize4;
        private Button btnSize7;
        private Button btnSize12;
        private Button btnSize18;
        private Button btnSizeReset;
        private Label labelSize;
        private Panel panelPalette;
        private Button btnPalette;
        private Label labelPalette;
        private Panel panelShapes;
        private Button btnLine;
        private Button btnSquare;
        private Button btnEllipse;
        private Button btnTriangle;
        private Button btnDiamond;
        private Button btnCross;
        private Button btnStar;
        private Button btnFillBackColor;
        private Label labelShapes;
        private Panel panelColors;
        private Button btnBlack;
        private Button btnRed;
        private Button btnGreen;
        private Button btnBlue;
        private Button btnYellow;
        private Button btnOrange;
        private Button btnPurple;
        private Button btnWhite;
        private Label labelColors;
    }
}