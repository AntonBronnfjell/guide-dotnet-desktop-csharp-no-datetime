using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Asesorias___Sin_DateTime
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 20/12/2020
            //
            //20
            //12
            //2020
            string[] fecha = textBox1.Text.Split('/');
            classDateTime classDateTime = new classDateTime(fecha[0], fecha[1], fecha[2]);
            MessageBox.Show(classDateTime.calcularFecha());
        }
    }
}
