namespace UI_Teretana
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnKorisnici_Click(object sender, EventArgs e)
        {
            Form2 novaForma = new Form2();
            novaForma.Show();
        }

        private void btnPosudba_Click(object sender, EventArgs e)
        {
            Form3 novaForma = new Form3();
            novaForma.Show();

        }

        private void btnIzlaz_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Jeste li sigurni da želite izaci",
        "Potvrda izlaska",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
