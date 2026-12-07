namespace uygulama
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            button1 = new Button();
            color_picker = new PictureBox();
            btn_clear = new Button();
            btn_line = new Button();
            btn_rect = new Button();
            btn_ellipse = new Button();
            btn_eraser = new Button();
            btn_pencil = new Button();
            btn_fill = new Button();
            color = new Button();
            pic_color = new Button();
            pic = new PictureBox();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)color_picker).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(color_picker);
            panel1.Controls.Add(btn_clear);
            panel1.Controls.Add(btn_line);
            panel1.Controls.Add(btn_rect);
            panel1.Controls.Add(btn_ellipse);
            panel1.Controls.Add(btn_eraser);
            panel1.Controls.Add(btn_pencil);
            panel1.Controls.Add(btn_fill);
            panel1.Controls.Add(color);
            panel1.Controls.Add(pic_color);
            panel1.Cursor = Cursors.Hand;
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(984, 100);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // button1
            // 
            button1.FlatAppearance.MouseDownBackColor = Color.Maroon;
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 0, 0);
            button1.ForeColor = Color.White;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.Location = new Point(21, 22);
            button1.Name = "button1";
            button1.Size = new Size(58, 53);
            button1.TabIndex = 10;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // color_picker
            // 
            color_picker.Cursor = Cursors.Hand;
            color_picker.Image = (Image)resources.GetObject("color_picker.Image");
            color_picker.Location = new Point(807, 0);
            color_picker.Name = "color_picker";
            color_picker.Size = new Size(177, 103);
            color_picker.SizeMode = PictureBoxSizeMode.StretchImage;
            color_picker.TabIndex = 9;
            color_picker.TabStop = false;
            color_picker.Click += pictureBox2_Click;
            color_picker.MouseClick += color_picker_MouseClick;
            // 
            // btn_clear
            // 
            btn_clear.FlatAppearance.MouseDownBackColor = Color.Maroon;
            btn_clear.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 0, 0);
            btn_clear.ForeColor = Color.White;
            btn_clear.Image = (Image)resources.GetObject("btn_clear.Image");
            btn_clear.Location = new Point(698, 22);
            btn_clear.Name = "btn_clear";
            btn_clear.Size = new Size(58, 53);
            btn_clear.TabIndex = 8;
            btn_clear.UseVisualStyleBackColor = true;
            btn_clear.Click += btn_clear_Click;
            // 
            // btn_line
            // 
            btn_line.FlatAppearance.MouseDownBackColor = Color.Maroon;
            btn_line.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 0, 0);
            btn_line.ForeColor = Color.White;
            btn_line.Image = (Image)resources.GetObject("btn_line.Image");
            btn_line.Location = new Point(634, 22);
            btn_line.Name = "btn_line";
            btn_line.Size = new Size(58, 53);
            btn_line.TabIndex = 7;
            btn_line.UseVisualStyleBackColor = true;
            btn_line.Click += btn_line_Click;
            // 
            // btn_rect
            // 
            btn_rect.FlatAppearance.MouseDownBackColor = Color.Maroon;
            btn_rect.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 0, 0);
            btn_rect.ForeColor = Color.White;
            btn_rect.Image = (Image)resources.GetObject("btn_rect.Image");
            btn_rect.Location = new Point(570, 22);
            btn_rect.Name = "btn_rect";
            btn_rect.Size = new Size(58, 53);
            btn_rect.TabIndex = 6;
            btn_rect.UseVisualStyleBackColor = true;
            btn_rect.Click += btn_rect_Click;
            // 
            // btn_ellipse
            // 
            btn_ellipse.FlatAppearance.MouseDownBackColor = Color.Maroon;
            btn_ellipse.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 0, 0);
            btn_ellipse.ForeColor = Color.White;
            btn_ellipse.Image = (Image)resources.GetObject("btn_ellipse.Image");
            btn_ellipse.Location = new Point(506, 22);
            btn_ellipse.Name = "btn_ellipse";
            btn_ellipse.Size = new Size(58, 53);
            btn_ellipse.TabIndex = 5;
            btn_ellipse.UseVisualStyleBackColor = true;
            btn_ellipse.Click += btn_ellipse_Click;
            // 
            // btn_eraser
            // 
            btn_eraser.FlatAppearance.MouseDownBackColor = Color.Maroon;
            btn_eraser.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 0, 0);
            btn_eraser.ForeColor = Color.White;
            btn_eraser.Image = (Image)resources.GetObject("btn_eraser.Image");
            btn_eraser.Location = new Point(442, 22);
            btn_eraser.Name = "btn_eraser";
            btn_eraser.Size = new Size(58, 53);
            btn_eraser.TabIndex = 4;
            btn_eraser.UseVisualStyleBackColor = true;
            btn_eraser.Click += btn_eraser_Click;
            // 
            // btn_pencil
            // 
            btn_pencil.FlatAppearance.MouseDownBackColor = Color.Maroon;
            btn_pencil.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 0, 0);
            btn_pencil.ForeColor = Color.White;
            btn_pencil.Image = (Image)resources.GetObject("btn_pencil.Image");
            btn_pencil.Location = new Point(186, 22);
            btn_pencil.Name = "btn_pencil";
            btn_pencil.Size = new Size(58, 53);
            btn_pencil.TabIndex = 3;
            btn_pencil.UseVisualStyleBackColor = true;
            btn_pencil.Click += btn_pencil_Click;
            // 
            // btn_fill
            // 
            btn_fill.FlatAppearance.MouseDownBackColor = Color.Maroon;
            btn_fill.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 0, 0);
            btn_fill.ForeColor = Color.White;
            btn_fill.Image = (Image)resources.GetObject("btn_fill.Image");
            btn_fill.Location = new Point(378, 22);
            btn_fill.Name = "btn_fill";
            btn_fill.Size = new Size(58, 53);
            btn_fill.TabIndex = 2;
            btn_fill.UseVisualStyleBackColor = true;
            btn_fill.Click += btn_fill_Click;
            // 
            // color
            // 
            color.FlatAppearance.MouseDownBackColor = Color.Maroon;
            color.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 0, 0);
            color.ForeColor = Color.White;
            color.Image = (Image)resources.GetObject("color.Image");
            color.Location = new Point(314, 22);
            color.Name = "color";
            color.Size = new Size(58, 53);
            color.TabIndex = 1;
            color.UseVisualStyleBackColor = true;
            color.Click += color_Click;
            // 
            // pic_color
            // 
            pic_color.BackColor = Color.White;
            pic_color.Location = new Point(762, 31);
            pic_color.Name = "pic_color";
            pic_color.Size = new Size(39, 35);
            pic_color.TabIndex = 0;
            pic_color.UseVisualStyleBackColor = false;
            // 
            // pic
            // 
            pic.BackColor = Color.White;
            pic.Dock = DockStyle.Fill;
            pic.Location = new Point(0, 100);
            pic.Name = "pic";
            pic.Size = new Size(984, 611);
            pic.TabIndex = 1;
            pic.TabStop = false;
            pic.Paint += pic_Paint;
            pic.MouseClick += pic_MouseClick;
            pic.MouseDoubleClick += pic_MouseDoubleClick;
            pic.MouseDown += pic_MouseDown;
            pic.MouseMove += pic_MouseMove;
            pic.MouseUp += pic_MouseUp;
            // 
            // button2
            // 
            button2.FlatAppearance.MouseDownBackColor = Color.Maroon;
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 0, 0);
            button2.ForeColor = Color.White;
            button2.Image = (Image)resources.GetObject("button2.Image");
            button2.Location = new Point(250, 58);
            button2.Name = "button2";
            button2.Size = new Size(58, 17);
            button2.TabIndex = 11;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.FlatAppearance.MouseDownBackColor = Color.Maroon;
            button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 0, 0);
            button3.ForeColor = Color.White;
            button3.Image = (Image)resources.GetObject("button3.Image");
            button3.Location = new Point(250, 40);
            button3.Name = "button3";
            button3.Size = new Size(58, 17);
            button3.TabIndex = 12;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.FlatAppearance.MouseDownBackColor = Color.Maroon;
            button4.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 0, 0);
            button4.ForeColor = Color.White;
            button4.Image = (Image)resources.GetObject("button4.Image");
            button4.Location = new Point(250, 22);
            button4.Name = "button4";
            button4.Size = new Size(58, 17);
            button4.TabIndex = 13;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 711);
            Controls.Add(pic);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)color_picker).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btn_line;
        private Button btn_rect;
        private Button btn_ellipse;
        private Button btn_eraser;
        private Button btn_pencil;
        private Button btn_fill;
        private Button color;
        private Button pic_color;
        private PictureBox pic;
        private PictureBox color_picker;
        private Button btn_clear;
        private Button button1;
        private Button button4;
        private Button button3;
        private Button button2;
    }
}
