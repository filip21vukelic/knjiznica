using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI_Teretana
{
    public partial class Form2 : Form
    {

        private BindingList<Korisnik> users = new BindingList<Korisnik>();
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = users;
        }
       

        private void btnDodajKorisnika_Click(object sender, EventArgs e)
        {
            Korisnik newUser = new Korisnik(
                txtIme.Text,
                txtPrezime.Text,
                txtBrojIskaznice.Text
             );

            users.Add(newUser);

            MessageBox.Show(
                "Novi korisnik je uspješno dodan.",
                "Informacija",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information


                );
            txtIme.Clear();
            txtPrezime.Clear();
            txtBrojIskaznice.Clear();


        }
    }
}
