////using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace graphics_screen

{
//    public partial class Form1 : Form
//    {
//        public Form1()
//        {
//            InitializeComponent();
//        }

//        private void Form1_Load(object sender, EventArgs e)
//        {

//        }
//    }
//



    public partial class Form1 : Form
    {
        // A simple class describing one moving ball
        class Ball
        {
            public float X, Y;      // position
            public float DX, DY;    // speed (pixels per tick)
            public int Size;        // diameter
            public Color Color;
        }

        List<Ball> balls = new List<Ball>();
        Random rnd = new Random();
        Timer timer1 = new Timer();   // (or drag a Timer from the Toolbox and name it timer1)

        public Form1()
        {
            InitializeComponent();

            // Form without border / title bar, maximized
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;   // removes flicker
            this.KeyPreview = true;       // so the form receives key presses

            // Events (you can also create them from the Properties > Events window)
            this.Load += Form1_Load;
            this.Paint += Form1_Paint;
            this.KeyDown += Form1_KeyDown;
            this.MouseClick += Form1_MouseClick;

            timer1.Interval = 20;         // ~50 frames per second
            timer1.Tick += timer1_Tick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Create 25 balls with random position, speed, size and color
            for (int i = 0; i < 25; i++)
            {
                Ball b = new Ball();
                b.Size = rnd.Next(20, 80);
                b.X = rnd.Next(0, this.ClientSize.Width - b.Size);
                b.Y = rnd.Next(0, this.ClientSize.Height - b.Size);
                b.DX = rnd.Next(-6, 7);
                b.DY = rnd.Next(-6, 7);
                if (b.DX == 0) b.DX = 3;
                if (b.DY == 0) b.DY = 3;
                b.Color = Color.FromArgb(rnd.Next(80, 256), rnd.Next(80, 256), rnd.Next(80, 256));
                balls.Add(b);
            }
            timer1.Start();
        }

        // Timer only UPDATES the data, then asks the form to repaint
        private void timer1_Tick(object sender, EventArgs e)
        {
            foreach (Ball b in balls)
            {
                b.X += b.DX;
                b.Y += b.DY;

                // Bounce on the edges of the screen
                if (b.X < 0) { b.X = 0; b.DX = -b.DX; }
                if (b.X + b.Size > this.ClientSize.Width) { b.X = this.ClientSize.Width - b.Size; b.DX = -b.DX; }
                if (b.Y < 0) { b.Y = 0; b.DY = -b.DY; }
                if (b.Y + b.Size > this.ClientSize.Height) { b.Y = this.ClientSize.Height - b.Size; b.DY = -b.DY; }
            }
            this.Refresh();   // triggers the Paint event
        }

        // All the DRAWING is inside Paint, using e.Graphics (persistent)
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Lines linking each ball to the next one
            using (Pen linePen = new Pen(Color.FromArgb(60, 255, 255, 255), 1))
            {
                for (int i = 0; i < balls.Count - 1; i++)
                {
                    g.DrawLine(linePen,
                        balls[i].X + balls[i].Size / 2, balls[i].Y + balls[i].Size / 2,
                        balls[i + 1].X + balls[i + 1].Size / 2, balls[i + 1].Y + balls[i + 1].Size / 2);
                }
            }

            // The balls
            foreach (Ball b in balls)
            {
                using (Brush brush = new SolidBrush(b.Color))
                using (Pen pen = new Pen(Color.White, 2))
                {
                    g.FillEllipse(brush, b.X, b.Y, b.Size, b.Size);
                    g.DrawEllipse(pen, b.X, b.Y, b.Size, b.Size);
                }
            }
        }

        // Exit with Escape or a mouse click (no title bar => no close button)
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) this.Close();
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            this.Close();
        }
    }
}