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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void tukuna_Click(object sender, EventArgs e)
        {
            Form1 next = new Form1();
            this.Hide();
            next.ShowDialog();
        }
    }
}
