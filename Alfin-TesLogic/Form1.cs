using System;
using System.Linq;
using System.Windows.Forms;

namespace Alfin_TesLogic
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

          
            txtNumber.KeyPress += TxtNumber_KeyPress;
            txtNumber.TextChanged += TxtNumber_TextChanged;
            btnHitung.Click += BtnHitung_Click;
        }

        private void TxtNumber_KeyPress(object? sender, KeyPressEventArgs e)
        {
           
            if (char.IsControl(e.KeyChar)) return;

        
            if (!char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void TxtNumber_TextChanged(object? sender, EventArgs e)
        {
            
            var digitsOnly = new string(txtNumber.Text.Where(char.IsDigit).ToArray());
            if (txtNumber.Text != digitsOnly)
            {
                int caret = txtNumber.SelectionStart;
                txtNumber.Text = digitsOnly;
                txtNumber.SelectionStart = Math.Min(caret, txtNumber.Text.Length);
            }
        }

        private void BtnHitung_Click(object? sender, EventArgs e)
        {
            var digits = txtNumber.Text;

            if (string.IsNullOrWhiteSpace(digits))
            {
                lblOutput.Text = "Silakan input bilangan bulat.";
                return;
            }

          
            if (!long.TryParse(digits, out long original))
            {
                lblOutput.Text = "Angka terlalu besar.";
                return;
            }

            var reversedStr = new string(digits.Reverse().ToArray());

            if (!long.TryParse(reversedStr, out long reversed))
            {
                lblOutput.Text = "Angka terlalu besar.";
                return;
            }

            long diff = Math.Abs(original - reversed);

            lblOutput.Text =
                $"Original: {original}\n" +
                $"Reverse : {reversed}\n" +
                $"Diff    : {diff}";
        }
    }
}
