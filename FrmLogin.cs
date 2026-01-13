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
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtnome.Text))
            {
                MessageBox.Show("Digite um nome");
            return;
            }

            
                if (txtsenha.Text.Trim() == "123")
                {

                MessageBox.Show("Digite a senha");
                return;

            }

            Program.usuario =txtnome.Text;

            frmCalcular frm = new frmCalcular();
            frm.ShowDialog();

            this.Close();


        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
