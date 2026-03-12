using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace UI_Teretana
{
    public partial class Form3 : Form
    {
        private BindingList<Knjige> users = new BindingList<Knjige>();
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = users;
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            Knjige newUser = new Knjige(
                txtAutor.Text,
                txtNazivKnjige.Text,
                txtKoličina.Text
             );
            users.Add(newUser);

            MessageBox.Show(
                "Knjiga je uspješno dodana.",
                "Informacija",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information


                );
            txtAutor.Clear();
            txtNazivKnjige.Clear();
            txtKoličina.Clear();

        }

        private void btnIzbrisi_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DialogResult rezultat = MessageBox.Show(
                    "Jeste li sigurni da želite obrisati odabrani red?",
                    "Potvrda brisanja",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (rezultat == DialogResult.Yes)
                {
                    dataGridView1.Rows.Remove(dataGridView1.SelectedRows[0]);
                }
            }
            else
            {
                MessageBox.Show("Molimo odaberite red koji želite obrisati.");
            }
        }

        private void cmbKorisnik_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbKorisnik.Items.Add("Ivan");
            cmbKorisnik.Items.Add("Marko");
            cmbKorisnik.Items.Add("Ana");
        }
    }
}
