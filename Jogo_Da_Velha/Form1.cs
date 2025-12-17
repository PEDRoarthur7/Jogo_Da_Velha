namespace Jogo_Da_Velha
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            placar();
        }
        int y = 0;
        int o = 0;
        int empate = 0;
        private const string V = "X";
        private const string F = "O";
        bool x = true;
        int cont = 0;
        private void automatic()
        {
            Random rand = new Random();
            int r = rand.Next(1, 9);
            Button btn = (Button)Controls["button" + r];

            if (btn.Text == "")
            {
                btn.Text = F;
                this.cont++;
                x = true;
                checar();
            }
            else { automatic(); }
        }
        private void reiniciartudin()
        {
            x = true;
            button1.Text = "";
            button2.Text = "";
            button3.Text = "";
            button4.Text = "";
            button5.Text = "";
            button6.Text = "";
            button7.Text = "";
            button8.Text = "";
            button9.Text = "";
            cont = 0;
        }
        private void placar()
        {
            label1.Text = $"X = {y}";
            label2.Text = $"O = {o}";
            label3.Text = $"Empate = {empate}";
        }
        private void button11_Click(object sender, EventArgs e)
        {
            y = 0;
            label1.Text = $"X = {y}";
            o = 0;
            label2.Text = $"O = {o}";
            empate = 0;
            label3.Text = $"Empate = {empate}";
        }

        private void velha()
        {
            checar();
            if (cont == 9)
            {
                MessageBox.Show("DEU VELHA!!!");
                empate++;
                label3.Text = $"Empate = {empate}";
                reiniciartudin();
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            if (x == true)
            {
                button1.Text = V;
                x = false;
            }
            cont++;
            checar();
            velha();
            if (x == false)
            {
                automatic();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (x == true)
            {
                button2.Text = V;
                x = false;
            }
            cont++;
            checar();
            velha();
            if (x == false)
            {
                automatic();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (x == true)
            {
                button3.Text = V;
                x = false;
            }
            cont++;
            checar();
            velha();
            if (x == false)
            {
                automatic();
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (x == true)
            {
                button4.Text = V;
                x = false;
            }
            cont++;
            checar();
            velha();
            if (x == false)
            {
                automatic();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (x == true)
            {
                button5.Text = V;
                x = false;
            }
            cont++;
            checar();
            velha();
            if (x == false)
            {
                automatic();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (x == true)
            {
                button6.Text = V;
                x = false;
            }
            cont++;
            checar();
            velha();
            if (x == false)
            {
                automatic();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (x == true)
            {
                button7.Text = V;
                x = false;
            }
            cont++;
            checar();
            velha();
            if (x == false)
            {
                automatic();
            }

        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (x == true)
            {
                button8.Text = V;
                x = false;
            }
            cont++;
            checar();
            velha();
            if (x == false)
            {
                automatic();
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (x == true)
            {
                button9.Text = V;
                x = false;
            }
            cont++;
            checar();
            velha();
            if (x == false)
            {
                automatic();
            }

        }

        private void button10_Click(object sender, EventArgs e)
        {
            reiniciartudin();

        }
        private void checar()
        {
            if (button1.Text != "")
            {
                if (button1.Text == button2.Text)
                {

                    if (button2.Text == button3.Text)
                    {
                        MessageBox.Show(button1.Text + " GANHOU!!");
                        if (button1.Text == "X")
                        {
                            y++;
                            label1.Text = $"X = {y}";
                        }
                        else
                        {
                            o++;
                            label2.Text = $"O = {o}";
                        }

                        reiniciartudin();
                    }
                }
            }
            if (button4.Text != "")
            {
                if (button4.Text == button5.Text)
                {

                    if (button5.Text == button6.Text)
                    {
                        MessageBox.Show(button4.Text + " GANHOU!!");
                        if (button4.Text == "X")
                        {
                            y++;
                            label1.Text = $"X = {y}";
                        }
                        else
                        {
                            o++;
                            label2.Text = $"O = {o}";
                        }
                        reiniciartudin();
                    }
                }
            }
            if (button7.Text != "")
            {
                if (button7.Text == button8.Text)
                {

                    if (button8.Text == button9.Text)
                    {
                        MessageBox.Show(button7.Text + " GANHOU!!");
                        if (button7.Text == "X")
                        {
                            y++;
                            label1.Text = $"X = {y}";
                        }
                        else
                        {
                            o++;
                            label2.Text = $"O = {o}";
                        }

                        reiniciartudin();
                    }
                }
            }
            if (button1.Text != "")
            {
                if (button1.Text == button4.Text)
                {

                    if (button4.Text == button7.Text)
                    {
                        MessageBox.Show(button1.Text + " GANHOU!!");
                        if (button1.Text == "X")
                        {
                            y++;
                            label1.Text = $"X = {y}";
                        }
                        else
                        {
                            o++;
                            label2.Text = $"O = {o}";
                        }
                        reiniciartudin();
                    }
                }
            }
            if (button2.Text != "")
            {
                if (button2.Text == button5.Text)
                {

                    if (button5.Text == button8.Text)
                    {
                        MessageBox.Show(button2.Text + " GANHOU!!");
                        if (button2.Text == "X")
                        {
                            y++;
                            label1.Text = $"X = {y}";
                        }
                        else
                        {
                            o++;
                            label2.Text = $"O = {o}";
                        }
                        reiniciartudin();
                    }
                }
            }
            if (button3.Text != "")
            {
                if (button3.Text == button6.Text)
                {

                    if (button6.Text == button9.Text)
                    {
                        MessageBox.Show(button3.Text + " GANHOU!!");
                        if (button3.Text == "X")
                        {
                            y++;
                            label1.Text = $"X = {y}";
                        }
                        else
                        {
                            o++;
                            label2.Text = $"O = {o}";
                        }
                        reiniciartudin();
                    }
                }
            }
            if (button1.Text != "")
            {
                if (button1.Text == button5.Text)
                {

                    if (button5.Text == button9.Text)
                    {
                        MessageBox.Show(button1.Text + " GANHOU!!");
                        if (button1.Text == "X")
                        {
                            y++;
                            label1.Text = $"X = {y}";
                        }
                        else
                        {
                            o++;
                            label2.Text = $"O = {o}";
                        }
                        reiniciartudin();
                    }
                }
            }
            if (button3.Text != "")
            {
                if (button3.Text == button5.Text)
                {

                    if (button5.Text == button7.Text)
                    {
                        MessageBox.Show(button3.Text + " GANHOU!!");
                        if (button3.Text == "X")
                        {
                            y++;
                            label1.Text = $"X = {y}";
                        }
                        else
                        {
                            o++;
                            label2.Text = $"O = {o}";
                        }
                        reiniciartudin();
                    }
                }
            }

        }
    }
}



    