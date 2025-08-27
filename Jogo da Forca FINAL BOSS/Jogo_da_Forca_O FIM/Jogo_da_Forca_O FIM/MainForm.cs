using System;
using System.Drawing;
using System.Windows.Forms;

namespace Jogo_da_Forca_O_FIM
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        string palavra;
        string escondido = "";
        int erros = 0;

        void ButtonOKClick(object sender, EventArgs e)
        {
        	palavra = textBox1.Text;
            escondido = "";

            for (int i = 0; i < palavra.Length; i++)
            {
                escondido += "?";
            }

            label2.Text = escondido;
            label3.Text = "Adivinhe a Palavra:";

            label1.Visible = false;
            buttonOK.Visible = false;
            textBox1.Visible = false;
        }

        void Button1Click(object sender, EventArgs e)
        {	
        	char letra = 'A';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button1.BackColor = Color.Green;
        			button1.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button1.Enabled = false;
        		button1.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
      
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
        
        }
		void Button2Click(object sender, EventArgs e)
		{
        	char letra = 'B';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button2.BackColor = Color.Green;
        			button2.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button2.Enabled = false;
        		button2.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
         	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
        
		}
		void Button3Click(object sender, EventArgs e)
		{
			char letra = 'C';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button3.BackColor = Color.Green;
        			button3.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button3.Enabled = false;
        		button3.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        
         	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button4Click(object sender, EventArgs e)
		{
			char letra = 'D';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button4.BackColor = Color.Green;
        			button4.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button4.Enabled = false;
        		button4.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button5Click(object sender, EventArgs e)
		{
			char letra = 'E';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button5.BackColor = Color.Green;
        			button5.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button5.Enabled = false;
        		button5.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button6Click(object sender, EventArgs e)
		{
			char letra = 'F';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button6.BackColor = Color.Green;
        			button6.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button6.Enabled = false;
        		button6.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button7Click(object sender, EventArgs e)
		{
			char letra = 'G';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button7.BackColor = Color.Green;
					button7.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button7.Enabled = false;
        		button7.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button8Click(object sender, EventArgs e)
		{
			char letra = 'H';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button8.BackColor = Color.Green;
					button8.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button8.Enabled = false;
        		button8.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button9Click(object sender, EventArgs e)
		{
			char letra = 'I';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button9.BackColor = Color.Green;
					button9.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button9.Enabled = false;
        		button9.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button10Click(object sender, EventArgs e)
		{
			char letra = 'J';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button10.BackColor = Color.Green;
					button10.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button10.Enabled = false;
        		button10.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button11Click(object sender, EventArgs e)
		{
			char letra = 'K';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button11.BackColor = Color.Green;
					button11.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button11.Enabled = false;
        		button11.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
         	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button12Click(object sender, EventArgs e)
		{
			char letra = 'L';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button12.BackColor = Color.Green;
					button12.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button12.Enabled = false;
        		button12.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button13Click(object sender, EventArgs e)
		{
			char letra = 'N';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button13.BackColor = Color.Green;
					button13.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button13.Enabled = false;
        		button13.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button14Click(object sender, EventArgs e)
		{
			char letra = 'O';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button14.BackColor = Color.Green;
					button14.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button14.Enabled = false;
        		button14.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button15Click(object sender, EventArgs e)
		{
			char letra = 'P';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button15.BackColor = Color.Green;
					button15.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button15.Enabled = false;
        		button15.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button16Click(object sender, EventArgs e)
		{
			char letra = 'Q';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button16.BackColor = Color.Green;
					button16.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button16.Enabled = false;
        		button16.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button17Click(object sender, EventArgs e)
		{
			char letra = 'R';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button17.BackColor = Color.Green;
					button17.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button17.Enabled = false;
        		button17.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button18Click(object sender, EventArgs e)
		{
			char letra = 'S';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button18.BackColor = Color.Green;
					button18.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button18.Enabled = false;
        		button18.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button19Click(object sender, EventArgs e)
		{
			char letra = 'T';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button19.BackColor = Color.Green;
					button19.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button19.Enabled = false;
        		button19.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button20Click(object sender, EventArgs e)
		{
			char letra = 'U';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button20.BackColor = Color.Green;
					button20.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button20.Enabled = false;
        		button20.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button21Click(object sender, EventArgs e)
		{
			char letra = 'V';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button21.BackColor = Color.Green;
					button21.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button21.Enabled = false;
        		button21.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button22Click(object sender, EventArgs e)
		{
			char letra = 'W';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button22.BackColor = Color.Green;
					button22.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button22.Enabled = false;
        		button22.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button23Click(object sender, EventArgs e)
		{
			char letra = 'X';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button23.BackColor = Color.Green;
					button23.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button23.Enabled = false;
        		button23.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button24Click(object sender, EventArgs e)
		{
			char letra = 'Y';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button24.BackColor = Color.Green;
					button24.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button24.Enabled = false;
        		button24.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button25Click(object sender, EventArgs e)
		{
			char letra = 'Z';
        	string novoEscondido = "";
        	bool acertou = false;
        	
        	for (int i = 0; i < palavra.Length; i++)
        	{
        		if (palavra[i] == letra)
        		{
        			novoEscondido += letra;
        			acertou = true;
        			button25.BackColor = Color.Green;
					button25.Enabled = false;
           		}
        		else
        		{
        			novoEscondido += escondido[i];
        		}
        	}
        	
        	if (!acertou)
        	{
        		erros++;
        		pictureBox1.Load("erros" + erros + ".png");
        		button25.Enabled = false;
        		button25.BackColor = Color.Red;
        	}
			
			escondido = novoEscondido;
        	label2.Text = escondido;
        	label4.Text = "erros: " + erros;
        	
        	if (escondido == palavra)
			{
   			 	MessageBox.Show("Parabéns Você ganhou!");
   			 	label3.Text = "Parabens Você ganhou!";
			}

			
			if (erros >= 7)
			{
   	 			MessageBox.Show("Você perdeu! A palavra era: " + palavra);
   	 			label3.Text = "Você perdeu! A palavra era: " + palavra;
			}
		}
		void Button26Click(object sender, EventArgs e)
		{
			Application.Restart();
		}
    }
}