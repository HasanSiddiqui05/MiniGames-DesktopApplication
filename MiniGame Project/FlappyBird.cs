using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniGame_Project
{
    public partial class FlappyBird : Form
    {
        int pipeSpeed = 7;
        int gravity = 5;
        int score = 0;

        bool gameOver = false;


        public FlappyBird()
        {
            InitializeComponent();
        }

        private void gamekeyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = -10;
            }

        }

        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = 10;
            }
            if (e.KeyCode == Keys.R && gameOver)
            {
                RestartGame();
            }
            if (e.KeyCode == Keys.B && gameOver)
            {
                this.Hide();
                Form1 form = new Form1();
                form.Show();
            }
        }        
      
        private void FlappyBird_Load(object sender, EventArgs e)
        {

        }

        private void gameTimerEvent(object sender, EventArgs e)
        {
            bird.Top += gravity;
            pipeBottom.Left -= pipeSpeed;
            pipeTop.Left -= pipeSpeed;
            scoreText.Text = "Score: " + score;

            if (pipeBottom.Left < -150)
            {
                pipeBottom.Left = 500;
                score++;
            }
            if (pipeTop.Left < -180)
            {
                pipeTop.Left = 740;
                score++;
            }

            if (bird.Bounds.IntersectsWith(pipeBottom.Bounds) ||
                bird.Bounds.IntersectsWith(pipeTop.Bounds) ||
                bird.Bounds.IntersectsWith(ground.Bounds) || bird.Top < -25
                )
            {
                endGame();
            }

            if (score > 7)
            {
                pipeSpeed = 11;
            }
        }
        private void endGame()
        {
            gameTimer.Stop();
            scoreText.Text += " Game Over!!! Press R to retry or B for Back ";
            gameOver = true;
        }

        private void RestartGame()
        {
            gameOver = false;

            bird.Location = new Point(46, 264);
            pipeTop.Left = 740;
            pipeBottom.Left = 500;

            score = 0;
            pipeSpeed = 7;
            scoreText.Text = " Score: 0";
            gameTimer.Start();
        }

    }
}
