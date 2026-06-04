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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            BreakOutGame breakoutgame = new BreakOutGame();
            breakoutgame.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            FlappyBird flappy = new FlappyBird();
            flappy.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            TRex trex = new TRex();
            trex.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
