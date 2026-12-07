using System.Drawing.Imaging;

namespace uygulama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Width = 1000;
            this.Height = 750;
            bm = new Bitmap(pic.Width, pic.Height);
            g = Graphics.FromImage(bm);
            g.Clear(Color.White);
            pic.Image = bm;
            p.StartCap = p.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            erase.StartCap = erase.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            AddToolButton("Yazı", 86, ToolText);
            AddToolButton("Renk\nal", 136, ToolEyedropper);

        }

        TextBox? activeText;

        void StartText(Point location)
        {
            CommitText();
            var tb = new TextBox
            {
                Location = location,
                Width = 250,
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = p.Color,
                Font = new Font(Font.FontFamily, 10f + p.Width * 2f)
            };
            tb.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    CommitText();
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    e.SuppressKeyPress = true;
                    CancelText();
                }
            };
            tb.LostFocus += (s, e) => CommitText();
            pic.Controls.Add(tb);
            tb.Focus();
            activeText = tb;
        }

        void CommitText()
        {
            if (activeText == null) return;
            TextBox tb = activeText;
            activeText = null;
            if (tb.Text.Length > 0)
            {
                SaveUndo();
                using var brush = new SolidBrush(tb.ForeColor);
                g.DrawString(tb.Text, tb.Font, brush, set_point(pic, tb.Location));
            }
            pic.Controls.Remove(tb);
            tb.Dispose();
            pic.Refresh();
        }

        void CancelText()
        {
            if (activeText == null) return;
            TextBox tb = activeText;
            activeText = null;
            pic.Controls.Remove(tb);
            tb.Dispose();
        }

        const int ToolText = 8;
        const int ToolEyedropper = 9;

        void AddToolButton(string text, int left, int tool)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(left, 22),
                Size = new Size(46, 53),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font(Font.FontFamily, 8f)
            };
            btn.FlatAppearance.MouseDownBackColor = Color.Maroon;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 0, 0);
            btn.Click += (s, e) => index = tool;
            panel1.Controls.Add(btn);
        }


        private void pictureBox2_Click(object sender, EventArgs e)
        {
            

        }
        Bitmap bm;
        Graphics g;
        bool paint = false;
        Point px, py;
        Pen p = new Pen(Color.Black, 1);
        Pen erase = new Pen(Color.White, 10);
        int x, y, sY, sX, cX, cY;
        int index;
        ColorDialog cd = new ColorDialog();
        Color new_color = Color.Black;

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pic_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }

        private void pic_MouseDown(object sender, MouseEventArgs e)
        {
            if (index > 0 && index < ToolText) SaveUndo();
            paint = true;
            py = e.Location;
            cX = e.X;
            cY = e.Y;

        }

        private void pic_MouseMove(object sender, MouseEventArgs e)
        {
            if (paint)
            {
                if (index == 1)
                {
                    px = e.Location;
                    g.DrawLine(p, px, py);
                    py = px;


                }
                if (index == 2)
                {
                    px = e.Location;
                    g.DrawLine(erase, px, py);
                    py = px;


                }

            }
            pic.Refresh();
            x = e.X;
            y = e.Y;
            sX = e.X - cX;
            sY = e.Y - cY;
        }

        private void pic_MouseUp(object sender, MouseEventArgs e)
        {
            paint = false;
            sX = x - cX;
            sY = y - cY;
            if (index == 3)
            {
                g.DrawEllipse(p, ShapeRect());

            }
            if (index == 4)
            {
                g.DrawRectangle(p, ShapeRect());

            }
            if (index == 5)
            {
                g.DrawLine(p, cX, cY, x, y);

            }
        }

        Rectangle ShapeRect()
        {
            return new Rectangle(Math.Min(cX, x), Math.Min(cY, y), Math.Abs(x - cX), Math.Abs(y - cY));
        }

        private void btn_pencil_Click(object sender, EventArgs e)
        {
            index = 1;
        }

        private void btn_eraser_Click(object sender, EventArgs e)
        {
            index = 2;
        }

        private void btn_ellipse_Click(object sender, EventArgs e)
        {
            index = 3;

        }

        private void btn_rect_Click(object sender, EventArgs e)
        {
            index = 4;

        }

        private void btn_line_Click(object sender, EventArgs e)
        {
            index = 5;
        }

        private void pic_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            if (paint)
            {
                if (index == 3)
                {
                    g.DrawEllipse(p, ShapeRect());

                }
                if (index == 4)
                {
                    g.DrawRectangle(p, ShapeRect());

                }
                if (index == 5)
                {
                    g.DrawLine(p, cX, cY, x, y);

                }
            }
        }

        private void btn_clear_Click(object sender, EventArgs e)
        {
            SaveUndo();
            g.Clear(Color.White);
            pic.Image = bm;
            pic.Refresh();
            index = 0;
        }

        const int MaxUndo = 20;
        readonly List<Bitmap> undo = new List<Bitmap>();

        void SaveUndo()
        {
            undo.Add((Bitmap)bm.Clone());
            if (undo.Count > MaxUndo)
            {
                undo[0].Dispose();
                undo.RemoveAt(0);
            }
        }

        void Undo()
        {
            if (undo.Count == 0) return;
            Bitmap previous = undo[undo.Count - 1];
            undo.RemoveAt(undo.Count - 1);
            g.Dispose();
            bm.Dispose();
            bm = previous;
            g = Graphics.FromImage(bm);
            pic.Image = bm;
            pic.Refresh();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Z))
            {
                Undo();
                return true;
            }
            if (keyData == (Keys.Control | Keys.S))
            {
                button1_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == (Keys.Control | Keys.O))
            {
                OpenImage();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        void OpenImage()
        {
            using var ofd = new OpenFileDialog();
            ofd.Filter = "Resimler (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp";
            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                // Read through a stream so the file is not locked after loading.
                using var fs = File.OpenRead(ofd.FileName);
                using var img = Image.FromStream(fs);

                float scale = Math.Min(1f, Math.Min((float)bm.Width / img.Width, (float)bm.Height / img.Height));
                int w = (int)(img.Width * scale);
                int h = (int)(img.Height * scale);

                SaveUndo();
                g.Clear(Color.White);
                g.DrawImage(img, 0, 0, w, h);
                pic.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Resim açılamadı: " + ex.Message, "Paint", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void color_Click(object sender, EventArgs e)
        {
            if (cd.ShowDialog() != DialogResult.OK) return;
            pic_color.BackColor = cd.Color;
            p.Color = cd.Color;
            new_color = cd.Color;
        }
        static Point set_point(PictureBox pb, Point pt)
        {
            float pX = 1f * pb.Image.Width / pb.Width;
            float pY = 1f * pb.Image.Height / pb.Height;

            return new Point((int)(pt.X * pX), (int)(pt.Y * pY));

        }

        private void color_picker_MouseClick(object sender, MouseEventArgs e)
        {
            Point point = set_point(color_picker, e.Location);
            pic_color.BackColor = ((Bitmap)color_picker.Image).GetPixel(point.X, point.Y);
            new_color = pic_color.BackColor;
            p.Color = pic_color.BackColor;
        }
        private void validate(Bitmap bm, Stack<Point> sp, int x, int y, Color old_color, Color new_color)
        {
            Color cx = bm.GetPixel(x, y);
            if (cx == old_color)
            {
                sp.Push(new Point(x, y));
                bm.SetPixel(x, y, new_color);
            }
        }
        public void Fill(Bitmap bm, int x, int y, Color new_clr)
        {
            Color old_color = bm.GetPixel(x, y);
            Stack<Point> pixel = new Stack<Point>();
            pixel.Push(new Point(x, y));
            bm.SetPixel(x, y, new_clr);
            if (old_color == new_clr) return;

            while (pixel.Count > 0)
            {
                Point pt = pixel.Pop();
                if (pt.X > 0 && pt.Y > 0 && pt.X < bm.Width - 1 && pt.Y < bm.Height - 1)
                {
                    validate(bm, pixel, pt.X - 1, pt.Y, old_color, new_clr);
                    validate(bm, pixel, pt.X, pt.Y - 1, old_color, new_clr);
                    validate(bm, pixel, pt.X + 1, pt.Y, old_color, new_clr);
                    validate(bm, pixel, pt.X, pt.Y + 1, old_color, new_clr);


                }


            }








        }

        private void pic_MouseClick(object sender, MouseEventArgs e)
        {
            if (index == 7)
            {
                Point point = set_point(pic, e.Location);
                Fill(bm, point.X, point.Y, new_color);
                pic.Refresh();
            }
            if (index == ToolText)
            {
                StartText(e.Location);
            }
            if (index == ToolEyedropper)
            {
                Point point = set_point(pic, e.Location);
                if (point.X < 0 || point.Y < 0 || point.X >= bm.Width || point.Y >= bm.Height) return;
                Color picked = bm.GetPixel(point.X, point.Y);
                pic_color.BackColor = picked;
                p.Color = picked;
                new_color = picked;
            }
        }

        private void btn_fill_Click(object sender, EventArgs e)
        {
            index = 7;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CommitText();
            using var sfd = new SaveFileDialog();
            sfd.Filter = "PNG (*.png)|*.png|JPEG (*.jpg)|*.jpg|Bitmap (*.bmp)|*.bmp";
            sfd.FileName = "cizim.png";
            if (sfd.ShowDialog() != DialogResult.OK) return;

            ImageFormat format = Path.GetExtension(sfd.FileName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => ImageFormat.Jpeg,
                ".bmp" => ImageFormat.Bmp,
                _ => ImageFormat.Png
            };
            using Bitmap btm = bm.Clone(new Rectangle(0, 0, bm.Width, bm.Height), bm.PixelFormat);
            btm.Save(sfd.FileName, format);
        }

        void SetWidth(int width)
        {
            p.Width = width;
            erase.Width = width * 4;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SetWidth(12);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SetWidth(3);
        }
        private void button3_Click(object sender, EventArgs e)
        {
            SetWidth(6);
        }
    }
}
