using Project_Tic_Tac_Toe_Game.Properties;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Project_Tic_Tac_Toe_Game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public Image PLayer1 = Resources.X;
        public Image Player2 = Resources.O;
        public Image Turn = null;
        public bool PlayerTurn = true;
        public byte Count = 0;

        public Image CheckCurrentPlay()
        {
            if (PlayerTurn)
            {
                PlayerTurn = false;
                lblPlayer.Text = "Player O";
                Count++;
                return Turn = PLayer1;
            }
            else
            {
                PlayerTurn = true;
                lblPlayer.Text = "Player X";
                Count++;
                return Turn = Player2;
            }
        }

        void HightLightWinner(Image Im, PictureBox pic1, PictureBox pic2, PictureBox pic3)
        {
            Image Win = Im;
            pic1.Image = Im;
            pic2.Image = Im;
            pic3.Image = Im;
        }

        void SwithPlayer(PictureBox pic1, PictureBox pic2, PictureBox pic3)
        {
            if (pic1.Image == PLayer1)
            {
                lblPlayerWin.Text = " Player X Win ";
                HightLightWinner(Resources.XWin, pic1, pic2, pic3);
                MessageBox.Show("Player X Win", "Winner", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblPlayerWin.Text = " Player O Win ";
                HightLightWinner(Resources.OWin, pic1, pic2, pic3);
                MessageBox.Show("Player O Win", "Winner", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        bool CheckWinner()
        {
            if ((pictureBox1.Image == pictureBox2.Image) && (pictureBox1.Image == pictureBox3.Image))
            {
                SwithPlayer(pictureBox1, pictureBox2, pictureBox3);
                return true;
            }
            else if ((pictureBox4.Image == pictureBox5.Image) && (pictureBox4.Image == pictureBox6.Image))
            {
                SwithPlayer(pictureBox4, pictureBox5, pictureBox6);
                return true;
            }
            else if ((pictureBox7.Image == pictureBox8.Image) && (pictureBox7.Image == pictureBox9.Image))
            {
                SwithPlayer(pictureBox7, pictureBox8, pictureBox9);
                return true;
            }
            else if ((pictureBox1.Image == pictureBox4.Image) && (pictureBox1.Image == pictureBox7.Image))
            {
                SwithPlayer(pictureBox1, pictureBox4, pictureBox7);
                return true;
            }
            else if ((pictureBox2.Image == pictureBox5.Image) && (pictureBox2.Image == pictureBox8.Image))
            {
                SwithPlayer(pictureBox5, pictureBox2, pictureBox8);
                return true;
            }
            else if ((pictureBox3.Image == pictureBox6.Image) && (pictureBox3.Image == pictureBox9.Image))
            {
                SwithPlayer(pictureBox6, pictureBox9, pictureBox3);
                return true;
            }
            else if ((pictureBox1.Image == pictureBox5.Image) && (pictureBox1.Image == pictureBox9.Image))
            {
                SwithPlayer(pictureBox1, pictureBox5, pictureBox9);
                return true;
            }
            else if ((pictureBox3.Image == pictureBox5.Image) && (pictureBox3.Image == pictureBox7.Image))
            {
                SwithPlayer(pictureBox5, pictureBox7, pictureBox3);
                return true;
            }
            else
            {
                if (Count == 9)
                {
                    MessageBox.Show("No Winner ", "Winner", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    Count = 0;
                    lblPlayerWin.Text = " No Winer";
                }
                return false;
            }
        }

        void BlockAllPicBox()
        {
            if (CheckWinner())
            {
                pictureBox2.Enabled = false;
                pictureBox3.Enabled = false;
                pictureBox4.Enabled = false;
                pictureBox5.Enabled = false;
                pictureBox6.Enabled = false;
                pictureBox7.Enabled = false;
                pictureBox8.Enabled = false;
                pictureBox9.Enabled = false;


            }
        }

        private void pictureBox_Click(object sender, EventArgs e)
        {
            ((PictureBox)sender).Image = CheckCurrentPlay();
            BlockAllPicBox();
            ((PictureBox)sender).Enabled = false;
        }


        private void button1_Click_1(object sender, EventArgs e)
        {

            lblPlayer.Text = "Player X";
            lblPlayerWin.Text = " In Progress";
            Count = 0;
            PlayerTurn = true;

            pictureBox1.Enabled = true;
            pictureBox2.Enabled = true;
            pictureBox3.Enabled = true;
            pictureBox4.Enabled = true;
            pictureBox5.Enabled = true;
            pictureBox6.Enabled = true;
            pictureBox7.Enabled = true;
            pictureBox8.Enabled = true;
            pictureBox9.Enabled = true;

            pictureBox1.Image = Resources._9;
            pictureBox2.Image = Resources._9;
            pictureBox3.Image = Resources._9;
            pictureBox4.Image = Resources._9;
            pictureBox5.Image = Resources._9;
            pictureBox6.Image = Resources._9;
            pictureBox7.Image = Resources._9;
            pictureBox8.Image = Resources._9;
            pictureBox9.Image = Resources._9;
        }
    }
}
