using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class frmCalcular : Form
    {
        //variaveis global 
        float n1, n2, n3, n4, media;
        public frmCalcular()
        {
            InitializeComponent();
        }

        private void Calculadora_Load(object sender, EventArgs e)
        {
            dtDate.Text=DateTime.Now.ToString();
            lblNome.Text = Program.usuario;
        }
        public void resultado() 
        {
            n1 = float.Parse(txtNota1.Text);
            n2 = float.Parse(txtNota2.Text);
            n3 = float.Parse(txtNota3.Text);
            n4 = float.Parse(txtNota4.Text);

            media = (n1 + n2 + n3 + n4) / 4;

            lblMedia.Text = media.ToString();


        }
      
        public void mediaAluno()
        {
            if (media < 7)
            {
                lblStatus.Text = "Reprovado";
            }
            else if (media == 7)
            {
                lblStatus.Text = "Aprovado com o minimo";
            }
            else if (media > 7)
            {
                lblStatus.Text = "Aprovado, parabéns";
            }


        }

        private void lblNome_Click(object sender, EventArgs e) 
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            resultado();
            mediaAluno();
        }

        private void label6_Click_1(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
