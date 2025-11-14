using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Threading;

namespace DinoGame
{
    public class DinoForm : FormatException
    {
        // Game objects
        private Rectangle dino;
        private Rectangle obstacle;

        // Game variables
        private int gravity = 10;
        private int jumpSpeed = 0;
        private bool jumping = false;
        private int score = 0;
        private readonly Random rand = new Random();
        private readonly object MessageBoxIcon;

        public bool DoubleBuffered { get; }

        private int Width;
        private int Height;
        private object MessageBoxButtons;
        private object brown;
        private object Red;

        public string Text { get; private set; }
        public Action<object, KeyEventArgs> KeyDown { get; }
        public Action<object, KeyEventArgs> KeyUp { get; private set; }
        public Action<object, PaintEventArgs> Paint { get; private set; }



        public object Brushes { get; private set; }
        public Rectangle Dino { get => dino; set => dino = value; }
        public Rectangle Obstacle { get => obstacle; set => obstacle = value; }
        public int Gravity { get => gravity; set => gravity = value; }
        public int JumpSpeed { get => jumpSpeed; set => jumpSpeed = value; }
        public bool Jumping { get => jumping; set => jumping = value; }
        public int Score { get => score; set => score = value; }

        public Random Rand => rand;





        public object MessageBoxIcon1 => MessageBoxIcon;

        public int Width1 { get => Width; set => Width = value; }
        public int Height1 { get => Height; set => Height = value; }
        public object MessageBoxButtons1 { get => MessageBoxButtons; set => MessageBoxButtons = value; }
        public object Keys { get; private set; }

        public DinoForm(object messageBox)
        {
            try
            {
                // Form settings
                this.DoubleBuffered = true;
                this.Width = 800;
                this.Height = 300;
                this.Text = "Dino runner";

                // Initialize game objects
                dino = new Rectangle(50, 200, 40, 40);
                obstacle = new Rectangle(800, 220, 20, 40);



                // Event handlers
                this.KeyDown += KeyIsDown;
                this.KeyUp += KeyIsUp;
                this.Paint += DrawGame;
private void GameLoop(object sender, EventArgs e)
        {
            GameLoop(sender, e, MessageBoxButtons);
        }

        private void GameLoop(object sender, EventArgs e, object messageBoxButtons)
        {
            throw new NotImplementedException();
        }

        private void GameLoop(object sender, EventArgs e, Index messageBoxButtons)
        {
            try
            {
                // Apply gravity
                dino.Y += jumpSpeed;

                // Jumping logic
                if (jumping && dino.Y > 100)
                {
                    jumpSpeed = -gravity;
                }
                else
                {
                    jumpSpeed = gravity;
                }

                // Prevent falling below ground
                if (dino.Y > 200)
                {
                    dino.Y = 200;
                    jumpSpeed = 0;
                }

                // Move obstacle
                obstacle.X -= 10;
                if (obstacle.X < -20)
                {
                    obstacle.X = rand.Next(800, 1000);
                    score++;
                }

                // Collision detection
                if (dino.IntersectsWith(obstacle))
                {

                    object value = MessageBox.Show($"Game Over! Score: {score}", "Dino Game", messageBoxButtons.);

                }

                Invalidate(); // Code review comment -> Triggers Paint event; efficient for small number of objects.
            }


        }

        private void Invalidate()
        {
            throw new NotImplementedException();
        }

        private void DrawGame(object sender, PaintEventArgs e)
        {
            try
            {
                var g = e.Graphics;

                // Draw ground
                object value = g.FillRectangle(brown, 0, 240, Width, 20);

                // Draw dinosaur
                object value1 = g.FillRectangle(Red, dino);

                object Blue = null;
                // Draw obstacle
                object value2 = g.FillRectangle(Blue, obstacle);

                // Draw score
                g.DrawString($"Score: {score}", new Font("Arial", 16), Brushes.Black, 10, 10);
            }



        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            ArgumentNullException.ThrowIfNull(e);
            try
            {
                if (e.KeyCode == Keys.Space & dino.Y >= 200)
                {
                    jumping = true;
                }
            }
            catch (Exception ex) ;

            }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode != Keys.Space)
                {
                    return;
                }
                jumping = false;
            }





        }




        private class MessageBox
        {
            internal static void Show(string v1, string v2, object oK, object error)
            {
                throw new NotImplementedException();
            }
        }

        private class PaintEventArgs
        {
        }
    }


}
