using System.Text;

namespace WinFormsApp1
{
    public partial class PasswordGenerator : Form
    {
        public int len;
        public string ValidChar = "abcdefghijklmnopqrstuvwxyz";
        public PasswordGenerator()
        {
            InitializeComponent();
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(400, 250);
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
            if (checkBox1.Checked)
            {
                ValidChar = "abcdefghijklmnopqrstuvwxyz1234567890";
            }
            if (checkBox1.Checked && checkBox2.Checked)
            {
                ValidChar = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMONPQRSTUVWXYZ1234567890";

            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                ValidChar = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMONPQRSTUVWXYZ";
            }
            if (checkBox2.Checked && checkBox1.Checked)
            {
                ValidChar = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMONPQRSTUVWXYZ1234567890";

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int i = len;
            StringBuilder result = new StringBuilder();
            Random rand = new Random();
            while (0 < i--)
            {
                result.Append(ValidChar[rand.Next(ValidChar.Length)]);
            }
            textBox1.Text = result.ToString();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBox1.Text);
        }
    }
}

