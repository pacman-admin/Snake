using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
/*
 * Copyright (c) 2026 Langdon Staab and Masha Gejo <snake@langdonstaab.ca>
 *
 * Permission to use, copy, modify, and distribute this software for any
 * purpose with or without fee is hereby granted, provided that the above
 * copyright notice and this permission notice appear in all copies.
 *
 * THE SOFTWARE IS PROVIDED "AS IS" AND THE AUTHOR DISCLAIMS ALL WARRANTIES
 * WITH REGARD TO THIS SOFTWARE INCLUDING ALL IMPLIED WARRANTIES OF
 * MERCHANTABILITY AND FITNESS. IN NO EVENT SHALL THE AUTHOR BE LIABLE FOR
 * ANY SPECIAL, DIRECT, INDIRECT, OR CONSEQUENTIAL DAMAGES OR ANY DAMAGES
 * WHATSOEVER RESULTING FROM LOSS OF USE, DATA OR PROFITS, WHETHER IN AN
 * ACTION OF CONTRACT, NEGLIGENCE OR OTHER TORTIOUS ACTION, ARISING OUT OF
 * OR IN CONNECTION WITH THE USE OR PERFORMANCE OF THIS SOFTWARE.
 */
namespace Snake
{
    public partial class Form1 : Form
    {
        //Static
        //public static readonly Image FOOD_IMAGE = errorProofLoadImg("apple.png");

        //2 plus a multiple of 3; must be an odd number
        public static readonly int GRID_SIZE = 23;
        public static readonly int SIZE = 16;


        //Global fields
        private readonly Scoreboard scoreboard;
        private readonly List<Snake> snakes;
        private Color snakeColour1;
        private Color snakeColour2;
        private Color snakeHeadColour1;
        private Color snakeHeadColour2;
        private Food food;

        //Init
        public Form1()
        {
            InitializeComponent();
            btnReset.Enabled = !btnStart.Enabled;
            btnPause.Enabled = btnReset.Enabled;
            scoreboard = Scoreboard.loadFromFile();
            showStatistics();
            food = Food.getHidden();
            snakes = new List<Snake>();
            updateGameSpeed();
            pbGame.Width = SIZE * GRID_SIZE;
            pbGame.Height = SIZE * GRID_SIZE;
            snakeColour1 = Color.Green;
            snakeColour2 = Color.Green;
            snakeHeadColour1 = Color.Red;
            snakeHeadColour2 = Color.Red;
        }


        /// <summary>
        /// Show a <see cref="ColorDialog"/> and return the <see cref="Color"/> selected by user
        /// </summary>
        /// <param name="currentColour">Color selected by user</param>
        /// <returns></returns>
        public static Color askColour(Color currentColour)
        {
            ColorDialog dialog = new ColorDialog();
            dialog.SolidColorOnly = true;
            dialog.Color = currentColour;
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                return dialog.Color;
            }
            return currentColour;
        }


        //Set the game speed to value of game speed slider
        private void updateGameSpeed()
        {
            int MAX_INTERVAL = 600;
            updateTimer.Interval = (int)Math.Ceiling(MAX_INTERVAL / (speedSlider.Value + 1d));
            Console.WriteLine(updateTimer.Interval);
        }

        //Record an outcome, show a prompt and update statistics
        private void handlePlayer1Win()
        {
            scoreboard.recordPlayer1Win();
            showStatistics();
            MessageBox.Show("GAME OVER" + "\n" + "PLAYER 1 WON!");
        }
        private void handlePlayer2Win()
        {
            scoreboard.recordplayer2Win();
            showStatistics();
            MessageBox.Show("GAME OVER" + "\n" + "PLAYER 2 WON!");
        }
        private void handleTie()
        {
            scoreboard.recordTie();
            showStatistics();
            MessageBox.Show("GAME OVER" + "\n" + "TIE!");
        }


        //Update statistics to the label and the chart
        private void showStatistics()
        {
            if (rbSingle.Checked)
            {
                lblScoreboard.Text = scoreboard.SinglePlayerToString();
                return;
            }
            if (rbTwoPlayer.Checked)
            {
                lblScoreboard.Text = scoreboard.TwoPlayerToString();
                return;
            }
            lblScoreboard.Text = scoreboard.ToString();
        }

        //Reset game
        private void btnReset_Click(object sender, EventArgs e)
        {
            updateTimer.Stop();
            btnStart.Enabled = true;
            rbSingle.Enabled = btnStart.Enabled;
            rbTwoPlayer.Enabled = btnStart.Enabled;
            btnReset.Enabled = !btnStart.Enabled;
            btnPause.Enabled = btnReset.Enabled;
            btnPause.Text = "Pause";
        }

        // Pause/resume game
        private void btnPause_Click(object sender, EventArgs e)
        {
            togglePaused();
        }

        //Switch between paused/running and update button text
        private void togglePaused()
        {
            //Coolest way to invert a boolean in the universe!
            updateTimer.Enabled ^= true;
            btnPause.Text = updateTimer.Enabled ? "Pause" : "Resume";
        }

        //Clear snakes, create snakes, start the game timer
        private void btnStart_Click(object sender, EventArgs e)
        {
            rbSingle.Enabled = false;
            rbTwoPlayer.Enabled = false;
            btnStart.Enabled = false;
            btnReset.Enabled = !btnStart.Enabled;
            btnPause.Enabled = btnReset.Enabled;
            snakes.Clear();
            if (rbSingle.Checked)
            {
                snakes.Add(new Snake(GRID_SIZE / 2, snakeColour1, snakeHeadColour1));
                lblScoreboard.Text = scoreboard.SinglePlayerToString();
            }
            else
            {
                snakes.Add(new Snake(GRID_SIZE / 3, snakeColour1, snakeHeadColour1));
                int snake2X = (GRID_SIZE - 2) / 3 * 2 + 1;
                snakes.Add(new Snake(snake2X, snakeColour2, snakeHeadColour2));
                lblScoreboard.Text = scoreboard.TwoPlayerToString();
            }
            placeFood();
            pbGame.Invalidate();
            updateTimer.Start();
        }

        //Update positions and redraw Snakes
        private void updateTimer_Tick(object sender, EventArgs e)
        {
            //foreach (Snake snake in snakes)
            //{
            //    snake.grow();
            //}
            snakes.ForEach((Snake s) => s.grow());

            foreach (Snake snake in snakes)
            {
                //Check collision with walls
                if (snake.collide())
                {
                    snake.stop();
                    //Snake ends with length one greater than it should,
                    //but nobody will see it, so who cares.
                }
                //Check collision with all snakes (including itself)
                foreach (Snake snake2 in snakes)
                {
                    int collisionOutcome = snake.collideWith(snake2);
                    if (collisionOutcome == -1)
                    {
                        snakes.ForEach((Snake s) => s.stop());
                        //Otherwise the snakes will both be 1 too long
                        snakes.ForEach((Snake s) => s.shrink());
                        pbGame.Invalidate();
                        doGameOver();
                        return;
                    }
                    if (collisionOutcome == 1)
                    {
                        snake.stop();
                    }
                }
            }

            //Someone (or everyone) died
            if (snakes[0].isDead() || snakes[snakes.Count - 1].isDead())
            {
                doGameOver();
                return;
            }

            foreach (Snake snake in snakes)
            {
                if (food.collide(snake.vertebrae[0]))
                {
                    placeFood();
                    scoreboard.recordHighScore(snake.vertebrae.Count);
                    continue;
                }
                snake.shrink();
            }

            pbGame.Invalidate();
        }

        private void doGameOver()
        {
            updateTimer.Stop();
            btnPause.Enabled = false;
            if (snakes.Count == 1 && snakes[0].isDead())
            {
                //scoreboard.recordHighScore(snakes[0].getLength());
                showStatistics();
                MessageBox.Show("You Died! \n" + "Your score was: " + snakes[0].getLength());
                return;
            }
            if (snakes.Count > 1)
            {
                if (snakes[0].isDead() && snakes[1].isDead())
                {
                    handleTie();
                    return;
                }
                if (snakes[0].isDead())
                {
                    handlePlayer2Win();
                    return;
                }
                if (snakes[1].isDead())
                {
                    handlePlayer1Win();
                    return;
                }
            }
        }

        //Save the statistics as the form closes
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Console.WriteLine("Saving High Score...");
            try
            {
                scoreboard.save();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not save highscore\n" + ex);
            }
        }


        /// <summary>
        /// Allows a user to pick a new <see cref="Color"/> for Player 1
        /// </summary>
        private void btnHeadColour1_Click(object sender, EventArgs e)
        {
            snakeHeadColour1 = askColour(snakeHeadColour1);
        }

        /// <summary>
        /// Allows a user to pick a new <see cref="Color"/> for Player 2
        /// </summary>
        private void btnHeadColour2_Click(object sender, EventArgs e)
        {
            snakeHeadColour2 = askColour(snakeHeadColour2);
        }

        /// <summary>
        /// Allows a user to pick a new <see cref="Color"/> for Player 1
        /// </summary>
        private void btnChangeColour1_Click(object sender, EventArgs e)
        {
            snakeColour1 = askColour(snakeColour1);
        }

        /// <summary>
        /// Allows a user to pick a new <see cref="Color"/> for Player 2
        /// </summary>
        private void btnChangeColour2_Click(object sender, EventArgs e)
        {
            snakeColour2 = askColour(snakeColour2);
        }

        //Update canvas
        private void pbGame_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.Black);
            food.draw(e.Graphics);
            foreach (Snake snake in snakes)
            {
                snake.draw(e.Graphics);
            }
        }

        //Handle change of game speed slider
        private void speedSlider_Scroll(object sender, EventArgs e)
        {
            updateGameSpeed();
        }


        //Handle key input
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            //Fix arrow keys
            e.Handled = true;

            if (snakes.Count < 1)
            {
                return;
            }

            //Handle keypresses
            //(I miss List<T>.getFirst() and List<T>.getLast() so much!!!)
            switch (e.KeyCode)
            {
                case Keys.W:
                    snakes[0].up();
                    return;
                //case Keys.NumPad8:
                case Keys.Up:
                    //case Keys.Home:
                    snakes[snakes.Count - 1].up();
                    return;
                case Keys.D:
                    snakes[0].right();
                    return;
                case Keys.Right:
                    //case Keys.PageDown:
                    //case Keys.NumPad6:
                    snakes[snakes.Count - 1].right();
                    return;
                case Keys.S:
                    snakes[0].down();
                    return;
                //case Keys.NumPad5:
                //case Keys.End:
                case Keys.Down:
                    snakes[snakes.Count - 1].down();
                    return;
                case Keys.A:
                    snakes[0].left();
                    return;
                //case Keys.NumPad4:
                //case Keys.Delete:
                case Keys.Left:
                    snakes[snakes.Count - 1].left();
                    return;
                case Keys.Space:
                case Keys.Pause:
                case Keys.Enter:
                    if (btnPause.Enabled)
                    {
                        togglePaused();
                    }
                    return;
            }
        }


        /// <summary>
        /// Set the food to a random location that not occupied by any <see cref="Snake"/>
        /// </summary>
        private void placeFood()
        {
            bool keepTrying = true;
            Food newFood = Food.create();
            while (keepTrying)
            {
                foreach (Snake s in snakes)
                {
                    if (keepTrying = newFood.collide(s))
                    {
                        newFood = Food.create();
                        break;
                    }
                }
            }
            food = newFood;
        }

        /// <summary>
        /// Food is eaten by a <see cref="Snake"/>, ultimately resulting in its growth
        /// </summary>
        private sealed class Food
        {
            private static readonly Color FRUIT_COLOUR = Color.DarkRed;
            private static readonly Random rndGen = new Random();
            private readonly int x, y;

            private Food() : this(rndGen.Next(GRID_SIZE), rndGen.Next(GRID_SIZE)) { }
            private Food(int fX, int fY)
            {
                x = fX;
                y = fY;
            }

            //Create a new food that is randomly placed anywhere in the grid, except the corners 
            public static Food create()
            {
                Food f = new Food();
                //Can't be located in a corner!
                while ((f.x <= 0 || f.x >= GRID_SIZE - 1) && (f.y <= 0 || f.y >= GRID_SIZE - 1))
                {
                    f = new Food();
                }
                return f;
            }

            public static Food getHidden()
            {
                return new Food(-1, -1);
            }
            public void draw(Graphics g)
            {
                //g.DrawImageUnscaled(FOOD_IMAGE, x, y);
                g.FillEllipse(new SolidBrush(FRUIT_COLOUR), x * SIZE, y * SIZE, SIZE, SIZE);
            }
            public bool collide(Snake snake)
            {
                foreach (BodyPart p in snake.vertebrae)
                {
                    if (collide(p))
                    {
                        return true;
                    }
                }

                return false;
            }

            /// <summary>
            /// Check if the supplied <see cref="BodyPart"/> has the same coordinates as this Food does
            /// (Ms. Emami, I'm aware that this is a total hack, but it works!!)
            /// </summary>
            /// <param name="part"></param>
            /// <returns>Whether or not the passed <see cref="BodyPart"/> has the same coordinates as this <see cref="Food"/> </returns>
            public bool collide(BodyPart part)
            {
                return new BodyPart(x, y) == part;
            }
        }

        /// <summary>
        /// BodyParts comprise the <see cref="Snake"/>
        /// </summary>
        private sealed class BodyPart
        {
            public readonly int x, y;
            public Color c;
            public BodyPart(int xPos, int yPos) : this(xPos, yPos, Color.Red) { }
            public BodyPart(int xPos, int yPos, Color bodyColour)
            {
                x = xPos;
                y = yPos;
                c = bodyColour;
            }
            public void draw(Graphics g)
            {
                g.FillRectangle(new SolidBrush(c), x * SIZE, y * SIZE, SIZE, SIZE);
            }
            public static bool operator ==(BodyPart a, BodyPart b)
            {
                return a.x == b.x && a.y == b.y;
            }
            public static bool operator !=(BodyPart a, BodyPart b)
            {
                return !(a == b);
            }
            public override bool Equals(object obj)
            {
                BodyPart other = (BodyPart)obj;
                return x == other.x && y == other.y;
            }
            public override int GetHashCode()
            {
                long id = x << 32 + y;
                return id.GetHashCode();
            }
        }

        /// <summary>
        /// class for the Snake
        /// </summary>
        private class Snake
        {
            //Must not be greater than GRID_SIZE/2, rounded up
            private static readonly int INITIAL_LENGTH = 3;
            public readonly List<BodyPart> vertebrae = new List<BodyPart>();
            private readonly Color headColour = Color.Red;
            private readonly Color bodyColour = Color.Green;
            private Dir dir = Dir.UP;
            private Dir nextDir = Dir.UP;
            public Snake(int initialX) : this(initialX, Color.Green, Color.Red) { }
            public Snake(int initialX, Color bodyColour) : this(initialX, bodyColour, Color.Red) { }
            public Snake(int initialX, Color bodyColour, Color headColour)
            {
                if (bodyColour == null)
                {
                    throw new ArgumentNullException("Neither colour may be null");
                }
                this.bodyColour = bodyColour;
                this.headColour = headColour;
                vertebrae.Add(new BodyPart(initialX, GRID_SIZE >> 1, headColour));
                for (int i = 1; i < INITIAL_LENGTH; i++)
                {
                    vertebrae.Add(new BodyPart(initialX, (GRID_SIZE >> 1) + i, bodyColour));
                }
            }
            public int getLength()
            {
                return vertebrae.Count;
            }
            public bool isDead()
            {
                return dir == Dir.STOPPED;
            }
            public bool collide()
            {
                if (vertebrae[0].x < 0)
                {
                    return true;
                }

                if (vertebrae[0].y < 0)
                {
                    return true;
                }

                if (vertebrae[0].x >= GRID_SIZE)
                {
                    return true;
                }

                if (vertebrae[0].y >= GRID_SIZE)
                {
                    return true;
                }

                return false;
            }
            public bool collideWith()
            {
                return collideWith(this) == 1;
            }
            public int collideWith(Snake other)
            {
                //Check head-head collision
                //Head-head collision is impossible if the snakes are going in the same direction
                //(only possible if the "other" Snake is actually this Snake)
                if (other.dir != this.dir && (vertebrae[0] == other.vertebrae[0]))
                {
                    return -1;
                }
                for (int i = 1; i < other.vertebrae.Count; i++)
                {
                    if (vertebrae[0] == other.vertebrae[i])
                    {
                        return 1;
                    }
                }
                return 0;
            }
            public void move()
            {
                grow();
                shrink();
            }
            public void shrink()
            {
                vertebrae.RemoveAt(vertebrae.Count - 1);
            }
            public void grow()
            {
                dir = nextDir;
                switch (dir)
                {
                    case Dir.UP:
                        vertebrae.Insert(0, new BodyPart(vertebrae[0].x, vertebrae[0].y - 1, headColour));
                        break;
                    case Dir.RIGHT:
                        vertebrae.Insert(0, new BodyPart(vertebrae[0].x + 1, vertebrae[0].y, headColour));
                        break;
                    case Dir.DOWN:
                        vertebrae.Insert(0, new BodyPart(vertebrae[0].x, vertebrae[0].y + 1, headColour));
                        break;
                    case Dir.LEFT:
                        vertebrae.Insert(0, new BodyPart(vertebrae[0].x - 1, vertebrae[0].y, headColour));
                        break;
                    default:
                        return;
                }
                vertebrae[1].c = bodyColour;
            }
            public void draw(Graphics g)
            {
                foreach (BodyPart vertebra in vertebrae)
                {
                    vertebra.draw(g);
                }
            }
            public void up()
            {
                //Don't crash into self
                if (dir == Dir.DOWN)
                {
                    return;
                }

                nextDir = Dir.UP;
            }
            public void right()
            {
                //Don't crash into self
                if (dir == Dir.LEFT)
                {
                    return;
                }

                nextDir = Dir.RIGHT;
            }
            public void down()
            {
                //Don't crash into self
                if (dir == Dir.UP)
                {
                    return;
                }

                nextDir = Dir.DOWN;
            }
            public void left()
            {
                //Don't crash into self
                if (dir == Dir.RIGHT)
                {
                    return;
                }

                nextDir = Dir.LEFT;
            }
            public void stop()
            {
                nextDir = Dir.STOPPED;
                dir = Dir.STOPPED;
            }
            private enum Dir
            {
                UP, RIGHT, DOWN, LEFT, STOPPED
            }
        }

        /// <summary>
        /// Stores the number of wins for each <see cref="Snake"/> and the ties between them
        /// Values reset to 0 by <see cref="resetScoreboard"/>
        /// </summary>
        private sealed class Scoreboard
        {
            private static readonly string SAVE_FILENAME = "highscore.dat";
            private int ties;
            private int tWins;
            private int hWins;
            private int highscore;
            private Scoreboard() : this(0)
            {
                ties = 0;
                tWins = 0;
                hWins = 0;
            }
            private Scoreboard(int prevHighscore)
            {
                highscore = 0;
                if (prevHighscore > 0)
                {
                    highscore = prevHighscore;
                }
            }

            /// <summary>
            /// Load saved highscore from the file and create a new <see cref="Scoreboard"/> object with that highscore
            /// </summary>
            /// <returns>A new <see cref="Scoreboard"/> object with values loaded from the file, or,
            /// if an <see cref="Exception"/> is encountered,
            /// return a new, empty <see cref="Scoreboard"/> object.</returns>
            public static Scoreboard loadFromFile()
            {
                try
                {
                    using (BinaryReader reader = new BinaryReader(new FileStream(SAVE_FILENAME, FileMode.Open)))
                    {
                        try
                        {
                            return new Scoreboard(reader.ReadInt32());
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine("Could not load Scoreboard from file\n" + e);
                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("Could not load Scoreboard from file\n" + e);
                }
                return new Scoreboard();
            }
            public void recordTie()
            {
                ties++;
            }
            public void recordPlayer1Win()
            {
                tWins++;
            }
            public void recordplayer2Win()
            {
                hWins++;
            }
            public void recordHighScore(int bodyLength)
            {
                if (bodyLength < 1)
                {
                    throw new ArgumentOutOfRangeException("Final body length must be at least 1");
                }

                if (bodyLength > GRID_SIZE * GRID_SIZE)
                {
                    highscore = GRID_SIZE * GRID_SIZE;
                }

                highscore = Math.Max(bodyLength, highscore);
            }
            public int getPlayer1Wins()
            {
                return tWins;
            }
            public int getplayer2Wins()
            {
                return hWins;
            }
            public int getTies()
            {
                return ties;
            }
            public override string ToString()
            {
                return SinglePlayerToString() + "\n" +
                    TwoPlayerToString();
            }
            public string TwoPlayerToString()
            {
                return "PLAYER 1: " + tWins + "\n" +
               "PLAYER 2: " + hWins + "\n" +
               "TIES: " + ties;
            }
            public string SinglePlayerToString()
            {
                return "HIGH SCORE " + highscore;
            }
            public void resetScoreboard()
            {
                ties = 0;
                tWins = 0;
                hWins = 0;
            }
            public void save()
            {
                if (highscore > 0)
                {
                    using (BinaryWriter writer = new BinaryWriter(new FileStream(SAVE_FILENAME, FileMode.Create)))
                    {
                        writer.Write(highscore);
                    }
                    Console.WriteLine("Successfully saved high score");
                }
            }
        }
    }
}