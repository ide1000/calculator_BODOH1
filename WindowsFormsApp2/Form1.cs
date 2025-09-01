using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double num1= Convert.ToDouble(textBox5.Text);
            double num2 = Convert.ToDouble(textBox7.Text);
            string op = textBox6.Text;
            double result = 0.0;
            
            if (op =="+")
                result = num1 + num2;
            else if (op == "-")
                   result= num1 - num2;
            else if (op == "*")
                result = num1 * num2;
            else if (op == "/")
            {
                if (num2 == 0)
                    MessageBox.Show("Cannot divide by zero");
                else
                    result = num1 / num2;
            }
            else
                MessageBox.Show("Invalid operator");
            textBox8.Text = result.ToString();






        }
    }
}
