using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ignacio__Allen_Rafaelle_E.BSIT_2B
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string f_Name = Allen.Text;
            string l_Name = Ignacio.Text;

            Label111.Text = f_Name;
            Label222.Text = l_Name;

            Form2 next = new Form2();
            this.Hide();
            next.ShowDialog();
            MessageBox.Show(f_Name +l_Name);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
