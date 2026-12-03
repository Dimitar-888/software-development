using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HelloFormApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string inpunt = textBox1.Text;

            int age = int.Parse(textBox2.Text);

            label1.Text = "Echo, " + inpunt + "!" + "You are " + age + " years old.";
            label4.Text = "Next year you will be " + (age + 1) + " years old";
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {   

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
