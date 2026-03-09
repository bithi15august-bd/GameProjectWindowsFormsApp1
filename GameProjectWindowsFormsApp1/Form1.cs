using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameProjectWindowsFormsApp1
{
    public partial class Form1 : Form
    {

        int pipespeed = 8;
        int gravity = 5;
        int score = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void gametimer_event(object sender, EventArgs e)
        {
            flappybird.Top += gravity;
            pipebottom.Left -= pipespeed;
            pipetop.Left -= pipespeed;
            Scoretext.Text = "Score:"+ score;


            if (pipebottom.Left < -80)
            {

                pipebottom.Left = 950;
                score++;
            }


            if (pipetop.Left < -50)
            {

                pipetop.Left = 800;
                score++;
            }

            if (flappybird.Bounds.IntersectsWith(pipebottom.Bounds) ||
                flappybird.Bounds.IntersectsWith(pipetop.Bounds) ||
                flappybird.Bounds.IntersectsWith(ground.Bounds)
                )
            {
                endGame();
            }

            if(score > 5)
            {
                pipespeed = 15;
            }

            if(flappybird.Top < -25)
            {
                endGame();
            }
        }

        private void gamekeyisdown(object sender, KeyEventArgs e)
        {


            if (e.KeyCode == Keys.Space)

            {
                gravity = -5;
            }
        }

        private void gamekeyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)

            {
                gravity = 5;
            }
        }

        private void endGame()
        {
            gameTimer.Stop();
            Scoretext.Text += "  Game Over!!!";
        }
        
    }
}
