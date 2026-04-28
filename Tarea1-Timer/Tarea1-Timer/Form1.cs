using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tarea1_Timer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int Contador = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
           // if (Contador < 100)
            //{
               // Contador++;
                //txtcontador.Text = Convert.ToString(Contador);
                //progressBar1.Increment(1);
            //}
            //else
            //{
                //timer1.Stop();
            //}

            //La segunda forma de realizarlo
            if  (progressBar1.Value < 100 )
            {
                progressBar1.Increment(1);
                txtcontador.Text = Convert.ToString(progressBar1.Value);
            }
            else
            {
                timer1.Stop();
            }

        }

        private void btniniciar_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void btndetener_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }
    }
}
