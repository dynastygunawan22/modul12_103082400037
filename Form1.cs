using System;
using System.Windows.Forms;
using modul12Logic;

namespace modul12_103082400037
{
    public partial class Form1 : Form
    {
        private readonly PangkatCalculator _calculator = new PangkatCalculator();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtInputA.Text, out int a))
            {
                lblHasil.Text = "Input a tidak valid";
                return;
            }

            if (!int.TryParse(txtInputB.Text, out int b))
            {
                lblHasil.Text = "Input b tidak valid";
                return;
            }

            int hasil = _calculator.CariNilaiPangkat(a, b);

            lblHasil.Text = hasil switch
            {
                -1 => "Hasil: -1 (b negatif)",
                -2 => "Hasil: -2 (b > 10 atau a > 100)",
                -3 => "Hasil: -3 (overflow integer)",
                _ => $"Hasil: {hasil}"
            };
        }
    }
}
