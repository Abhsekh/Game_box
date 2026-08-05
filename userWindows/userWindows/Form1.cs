using System;
using System.Drawing;
using System.Windows.Forms;

namespace userWindows
{
    public partial class Form1 : Form
    {
        private Timer animationTimer;
        private int xPos = 0;
        private int yPos = 100;
        private int xSpeed = 4;
        private int ySpeed = 3;
        private int ballWidth = 50;
        private int ballHeight = 50;

        public Form1()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.None;
            TopMost= true;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;

            WindowState = FormWindowState.Maximized;

            BackColor = Color.Lime;
            TransparencyKey = Color.Lime;

            DoubleBuffered = true;

            animationTimer = new Timer();
            animationTimer.Interval = 16;
            animationTimer.Tick += Animate;
            animationTimer.Start();
        }

        private void Animate(object sender, EventArgs e)
        {
            //xPos += xSpeed;
            //yPos += ySpeed;

            //if (xPos > ClientSize.Width - ballWidth || xPos < 0)
            //    xSpeed = -xSpeed;

            //if (yPos > ClientSize.Height - ballHeight || yPos < 0)
            //    ySpeed = -ySpeed;

            //Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            using (Brush brush = new SolidBrush(Color.Red))
            using (Brush brush1 = new SolidBrush(Color.Black))
            {
                e.Graphics.FillEllipse(brush, xPos, yPos, ballWidth, ballHeight);
                e.Graphics.FillEllipse(brush1, xPos+((ballWidth/3)), yPos+(ballHeight/3), ballWidth/10, ballHeight/10);
                e.Graphics.FillEllipse(brush1, xPos+(2*(ballWidth/3)), yPos+(ballHeight/3), ballWidth/10, ballHeight/10);
                e.Graphics.FillRectangle(brush1, xPos + (1*(ballWidth / 3))+ballHeight/30, yPos + (2 * (ballHeight / 3)), ballWidth / 3, ballHeight / 10);
                //e.Graphics.DrawRectangle(Pens.Black, xPos, yPos, 50, 50);
            }
        }
    }
}