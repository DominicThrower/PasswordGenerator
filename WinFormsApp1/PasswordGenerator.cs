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

        //Password Generator Title
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        //"Length" Label
        private void label1_Click(object sender, EventArgs e)
        {

        }
        //Length Slider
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
        //Include Numbers Checkbox
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            UpdateValidCharacters();
        }

        //Include Uppercase Letters Checkbox
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            UpdateValidCharacters();
        }

        private void UpdateValidCharacters()
        {
            StringBuilder validCharacters = new StringBuilder("abcdefghijklmnopqrstuvwxyz");
            if (checkBox2.Checked)
            {
                validCharacters.Append("ABCDEFGHIJKLMNOPQRSTUVWXYZ");
            }
            if (checkBox1.Checked)
            {
                validCharacters.Append("0123456789");
            }

            ValidChar = validCharacters.ToString();
        }

        //Generate Password Button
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

        //Copy Password Button
        private async void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == string.Empty)
            {
                textBox1.Text = "No password to copy.";
            }
            Clipboard.SetText(textBox1.Text);
            button2.Text = "Copied!";
            await Task.Delay(1000);
            button2.Text = "Copy";
        }
    }
}

