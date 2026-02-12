using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace arslangm
{
    public partial class Form1 : Form
    {

        Boolean checker;
        int plusone;
        int totalMoves = 0;

        void Enable_False()
      {

            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
            button6.Enabled = false;
            button7.Enabled = false;
            button8.Enabled = false;
            button9.Enabled = false;

      }


        void score()
        {
            if (button1.Text == "X" && button2.Text == "X" && button3.Text == "X")
            {

                button1.BackColor = Color.Red;
                button2.BackColor = Color.Red;
                button3.BackColor = Color.Red;

                MessageBox.Show("THE WINNER IS PLAYER X","TIC TAC",MessageBoxButtons.OK,MessageBoxIcon.Information);

                plusone = int.Parse(lblPlayerX.Text);
                lblPlayerX.Text=Convert.ToString(plusone + 1);
                Enable_False();


            }
            if (button1.Text == "X" && button4.Text == "X" && button7.Text == "X")
            {

                button1.BackColor = Color.Red;
                button4.BackColor = Color.Red;
                button7.BackColor = Color.Red;

                MessageBox.Show("THE WINNER IS PLAYER X", "TIC TAC", MessageBoxButtons.OK, MessageBoxIcon.Information);

                plusone = int.Parse(lblPlayerX.Text);
                lblPlayerX.Text = Convert.ToString(plusone + 1);
                Enable_False();


            }
            if (button1.Text == "X" && button5.Text == "X" && button9.Text == "X")
            {

                button1.BackColor = Color.Red;
                button5.BackColor = Color.Red;
                button9.BackColor = Color.Red;

                MessageBox.Show("THE WINNER IS PLAYER X", "TIC TAC", MessageBoxButtons.OK, MessageBoxIcon.Information);

                plusone = int.Parse(lblPlayerX.Text);
                lblPlayerX.Text = Convert.ToString(plusone + 1);
                Enable_False();

            }
            if (button3.Text == "X" && button5.Text == "X" && button7.Text == "X")
            {

                button3.BackColor = Color.Red;
                button5.BackColor = Color.Red;
                button7.BackColor = Color.Red;

                MessageBox.Show("THE WINNER IS PLAYER X", "TIC TAC", MessageBoxButtons.OK, MessageBoxIcon.Information);

                plusone = int.Parse(lblPlayerX.Text);
                lblPlayerX.Text = Convert.ToString(plusone + 1);
                Enable_False();


            }
            if (button2.Text == "X" && button5.Text == "X" && button8.Text == "X")
            {

                button2.BackColor = Color.Red;
                button5.BackColor = Color.Red;
                button8.BackColor = Color.Red;

                MessageBox.Show("THE WINNER IS PLAYER X", "TIC TAC", MessageBoxButtons.OK, MessageBoxIcon.Information);

                plusone = int.Parse(lblPlayerX.Text);
                lblPlayerX.Text = Convert.ToString(plusone + 1);
                Enable_False();


            }
            if (button3.Text == "X" && button6.Text == "X" && button9.Text == "X")
            {

                button3.BackColor = Color.Red;
                button6.BackColor = Color.Red;
                button9.BackColor = Color.Red;

                MessageBox.Show("THE WINNER IS PLAYER X", "TIC TAC", MessageBoxButtons.OK, MessageBoxIcon.Information);

                plusone = int.Parse(lblPlayerX.Text);
                lblPlayerX.Text = Convert.ToString(plusone + 1);
                Enable_False();


            }
            if (button4.Text == "X" && button5.Text == "X" && button6.Text == "X")
            {

                button4.BackColor = Color.Red;
                button5.BackColor = Color.Red;
                button6.BackColor = Color.Red;

                MessageBox.Show("THE WINNER IS PLAYER X", "TIC TAC", MessageBoxButtons.OK, MessageBoxIcon.Information);

                plusone = int.Parse(lblPlayerX.Text);
                lblPlayerX.Text = Convert.ToString(plusone + 1);
                Enable_False();


            }
            if (button7.Text == "X" && button8.Text == "X" && button9.Text == "X")
            {

                button7.BackColor = Color.Red;
                button8.BackColor = Color.Red;
                button9.BackColor = Color.Red;

                MessageBox.Show("THE WINNER IS PLAYER X", "TIC TAC", MessageBoxButtons.OK, MessageBoxIcon.Information);

                plusone = int.Parse(lblPlayerX.Text);
                lblPlayerX.Text = Convert.ToString(plusone + 1);
                Enable_False();


            }
            //END FOR chances OF X 
        
            if (button1.Text == "O" && button2.Text == "O" && button3.Text == "O")
            {

                button1.BackColor = Color.Red;
                button2.BackColor = Color.Red;
                button3.BackColor = Color.Red;

                MessageBox.Show("THE WINNER IS PLAYER O", "TIC TAC", MessageBoxButtons.OK, MessageBoxIcon.Information);

                plusone = int.Parse(lblPlayerO.Text);
                lblPlayerO.Text = Convert.ToString(plusone + 1);
                Enable_False();


            }
            if (button1.Text == "O" && button4.Text == "O" && button7.Text == "O")
            {

                button1.BackColor = Color.Red;
                button4.BackColor = Color.Red;
                button7.BackColor = Color.Red;

                MessageBox.Show("THE WINNER IS PLAYER O", "TIC TAC", MessageBoxButtons.OK, MessageBoxIcon.Information);

                plusone = int.Parse(lblPlayerO.Text);
                lblPlayerO.Text = Convert.ToString(plusone + 1);
                Enable_False();


            }
            if (button1.Text == "O" && button5.Text == "O" && button9.Text == "O")
            {

                button1.BackColor = Color.Red;
                button5.BackColor = Color.Red;
                button9.BackColor = Color.Red;

                MessageBox.Show("THE WINNER IS PLAYER O", "TIC TAC", MessageBoxButtons.OK, MessageBoxIcon.Information);

                plusone = int.Parse(lblPlayerO.Text);
                lblPlayerO.Text = Convert.ToString(plusone + 1);
                Enable_False();

            }
            if (button3.Text == "O" && button5.Text == "O" && button7.Text == "O")
            {

                button3.BackColor = Color.Red;
                button5.BackColor = Color.Red;
                button7.BackColor = Color.Red;

                MessageBox.Show("THE WINNER IS PLAYER O", "TIC TAC", MessageBoxButtons.OK, MessageBoxIcon.Information);

                plusone = int.Parse(lblPlayerO.Text);
                lblPlayerO.Text = Convert.ToString(plusone + 1);
                Enable_False();


            }
            if (button2.Text == "O" && button5.Text == "O" && button8.Text == "O")
            {

                button2.BackColor = Color.Red;
                button5.BackColor = Color.Red;
                button8.BackColor = Color.Red;

                MessageBox.Show("THE WINNER IS PLAYER O", "TIC TAC", MessageBoxButtons.OK, MessageBoxIcon.Information);

                plusone = int.Parse(lblPlayerO.Text);
                lblPlayerO.Text = Convert.ToString(plusone + 1);
                Enable_False();


            }
            if (button3.Text == "O" && button6.Text == "O" && button9.Text == "O")
            {

                button3.BackColor = Color.Red;
                button6.BackColor = Color.Red;
                button9.BackColor = Color.Red;

                MessageBox.Show("THE WINNER IS PLAYER O", "TIC TAC", MessageBoxButtons.OK, MessageBoxIcon.Information);

                plusone = int.Parse(lblPlayerO.Text);
                lblPlayerO.Text = Convert.ToString(plusone + 1);
                Enable_False();


            }
            if (button4.Text == "O" && button5.Text == "O" && button6.Text == "O")
            {

                button4.BackColor = Color.Red;
                button5.BackColor = Color.Red;
                button6.BackColor = Color.Red;

                MessageBox.Show("THE WINNER IS PLAYER O", "TIC TAC", MessageBoxButtons.OK, MessageBoxIcon.Information);

                plusone = int.Parse(lblPlayerO.Text);
                lblPlayerO.Text = Convert.ToString(plusone + 1);
                Enable_False();


            }
            if (button7.Text == "O" && button8.Text == "O" && button9.Text == "O")
            {

                button7.BackColor = Color.Red;
                button8.BackColor = Color.Red;
                button9.BackColor = Color.Red;

                MessageBox.Show("THE WINNER IS PLAYER O", "TIC TAC", MessageBoxButtons.OK, MessageBoxIcon.Information);

                plusone = int.Parse(lblPlayerO.Text);
                lblPlayerO.Text = Convert.ToString(plusone + 1);
                Enable_False();


            }


            if (totalMoves == 9)
            {
                MessageBox.Show("ITS A TIE", "TIC TAC", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        }





        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (checker == false)
            {

                button9.Text = "X";
                checker = true;
            }
            else
            {
                button9.Text = "O";
                checker = false;

            }
            totalMoves++;
            button9.Enabled = false;
            score();

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;
            button6.Enabled = true;
            button7.Enabled = true;
            button8.Enabled = true;
            button9.Enabled = true;
           
            button1.Text = ""; button2.Text = ""; button3.Text = ""; 
            button4.Text = ""; button5.Text = ""; button6.Text = ""; 
            button7.Text = ""; button8.Text = ""; button9.Text = "";

              
            button1.BackColor = Color.WhiteSmoke; button2.BackColor = Color.WhiteSmoke; button3.BackColor = Color.WhiteSmoke;
            button4.BackColor = Color.WhiteSmoke; button5.BackColor = Color.WhiteSmoke; button6.BackColor = Color.WhiteSmoke;
            button7.BackColor = Color.WhiteSmoke; button8.BackColor = Color.WhiteSmoke; button9.BackColor = Color.WhiteSmoke;

            totalMoves = 0;

            checker = false;


        }
        private void button12_Click(object sender, EventArgs e)
        {
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;
            button6.Enabled = true;
            button7.Enabled = true;
            button8.Enabled = true;
            button9.Enabled = true;

            button1.Text = ""; button2.Text = ""; button3.Text = "";
            button4.Text = ""; button5.Text = ""; button6.Text = "";
            button7.Text = ""; button8.Text = ""; button9.Text = "";



            lblPlayerX.Text = "0";
            lblPlayerO.Text = "0";

            totalMoves = 0;

            checker = false;

            button1.BackColor = Color.WhiteSmoke; button2.BackColor = Color.WhiteSmoke; button3.BackColor = Color.WhiteSmoke;
            button4.BackColor = Color.WhiteSmoke; button5.BackColor = Color.WhiteSmoke; button6.BackColor = Color.WhiteSmoke;
            button7.BackColor = Color.WhiteSmoke; button8.BackColor = Color.WhiteSmoke; button9.BackColor = Color.WhiteSmoke;






        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (checker == false)
            {

                button7.Text = "X";
                checker = true;
            }
            else
            {
                button7.Text = "O";
                checker = false;

            }
            totalMoves++;
            button7.Enabled = false;
            score();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(checker == false)
            {

                button1.Text = "X";
                checker = true;
            }
            else
            {
                button1.Text = "O";
                checker = false;

            }
            totalMoves++;
            button1.Enabled = false;
            score();
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (checker == false)
            {

                button2.Text = "X";
                checker = true;
            }
            else
            {
                button2.Text = "O";
                checker = false;

            }
            totalMoves++;
            button2.Enabled = false;
            score();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (checker == false)
            {

                button3.Text = "X";
                checker = true;
            }
            else
            {
                button3.Text = "O";
                checker = false;

            }
            totalMoves++;
            button3.Enabled = false;
            score();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (checker == false)
            {

                button4.Text = "X";
                checker = true;
            }
            else
            {
                button4.Text = "O";
                checker = false;

            }
            totalMoves++;
            button4.Enabled = false;
            score();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (checker == false)
            {

                button5.Text = "X";
                checker = true;
            }
            else
            {
                button5.Text = "O";
                checker = false;

            }
            totalMoves++;
            button5.Enabled = false;
            score();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (checker == false)
            {

                button6.Text = "X";
                checker = true;
            }
            else
            {
                button6.Text = "O";
                checker = false;

            }
            totalMoves++;
            button6.Enabled = false;
            score();

        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (checker == false)
            {

                button8.Text = "X";
                checker = true;
            }
            else
            {
                button8.Text = "O";
                checker = false;

            }
            totalMoves++;
            button8.Enabled = false;
            score();

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {
            try
            {

                DialogResult iExit;
                iExit = MessageBox.Show("confirm if you want to exit", "Tic Tac", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (iExit == DialogResult.Yes) { 
                
                Application.Exit();
                }

            }
            catch(Exception ex)
            {

                MessageBox.Show(ex.Message,"Tic Tac",MessageBoxButtons.OK,MessageBoxIcon.Information);

            }
            

            
        }

        private void lblPlayerX_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
