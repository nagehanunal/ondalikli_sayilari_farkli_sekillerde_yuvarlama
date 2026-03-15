using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ondalikli_sayilari_farkli_sekillerde_yuvarlama
{
    public partial class Form1 : Form
    {
        double a=0.0;
        public Form1()
        {
            InitializeComponent();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                a = Convert.ToDouble(textBox1.Text);
            }
            catch (FormatException ex) { MessageBox.Show(ex.ToString()); }
            label2.Text = Math.Round(a).ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                a = Convert.ToDouble(textBox1.Text);
            }
            catch (FormatException ex) { MessageBox.Show(ex.ToString()); }
            label3.Text = Math.Ceiling(a).ToString();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                a = Convert.ToDouble(textBox1.Text);
            }
            catch (FormatException  ex) { MessageBox.Show(ex.ToString()); }
            label4.Text = Math.Floor(a).ToString();

        }
    }
}
