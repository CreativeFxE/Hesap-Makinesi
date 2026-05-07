using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hesap_Makinesi
{
    public partial class Claculator : Form
    {
        double first_number = 0;
        char sign;
        bool first = false;
        public Claculator()
        {
            InitializeComponent();
        }

        private void number_click(object sender, EventArgs e)
        {
            if (label1.Text == "0" && (sender as Button).Text == "0")
            {
                label1.Text = "";
                first = false;
            }
            if (first)
            {
                label2.Text = first_number.ToString();
                label1.Text = "";
                first = false;
            }

            label1.Text += (sender as Button).Text;
        }

        private void process_Click(object sender, EventArgs e)
        {
            if (sign == '+')
            {
                label1.Text= Convert.ToString(first_number + Convert.ToDouble(label1.Text));
            }
            else if (sign == '-')
            {
                label1.Text = Convert.ToString(first_number - Convert.ToDouble(label1.Text));
            }
            else if (sign == 'X')
            {
                label1.Text = Convert.ToString(first_number * Convert.ToDouble(label1.Text));
            }
            else if (sign == '/')
            {
                label1.Text = Convert.ToString(first_number / Convert.ToDouble(label1.Text));
            }
            else if (sign == '%')
            {
                label1.Text = Convert.ToString(first_number % Convert.ToDouble(label1.Text));
            }
        }

        private void sign_Click(object sender, EventArgs e)
        {

            first = true;
            first_number = Double.Parse(label1.Text);
            
            sign = (sender as Button).Text[0];
        }

        private void transform_Click(object sender, EventArgs e)
        {
            label1.Text = Convert.ToString(Convert.ToDouble(label1.Text)*(-1));
        }

        private void C_Click(object sender, EventArgs e)
        {
            label1.Text = "";
            label2.Text = "";
            first_number = 0;
        }
    }
}
