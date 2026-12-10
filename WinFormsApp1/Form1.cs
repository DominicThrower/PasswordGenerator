using System.Text;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public int len;
        public string ValidChar = "abcdefghijklmnopqrstuvwxyz";
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if (numericUpDown1.Value == -1)
            {
                numericUpDown1.Value = 0;
            }
            else if (numericUpDown1.Value > 20)
            {
                numericUpDown1.Value = 20;
            }
            len = (int)numericUpDown1.Value;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
             if (checkBox2.Checked)
            {
                ValidChar += "1234567890";
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
           if (checkBox1.Checked)
            {
                ValidChar += "ABCDEFGHIJKLMONPQRSTUVWXYZ";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StringBuilder result = new StringBuilder();
            Random rand = new Random();
            while(0 < len--)
            {
                result.Append(ValidChar[rand.Next(ValidChar.Length)]);
            }
            textBox1.Text = result.ToString();

        }
    }
    }

