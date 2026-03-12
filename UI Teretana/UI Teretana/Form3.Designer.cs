namespace UI_Teretana
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblAutor = new Label();
            lblNaziv = new Label();
            label3 = new Label();
            label4 = new Label();
            txtAutor = new TextBox();
            label5 = new Label();
            btnIzbrisi = new Button();
            cmbKorisnik = new ComboBox();
            cmbKnjiga = new ComboBox();
            dataGridView1 = new DataGridView();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            btnDodaj = new Button();
            txtNazivKnjige = new TextBox();
            txtKoličina = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblAutor
            // 
            lblAutor.AutoSize = true;
            lblAutor.Location = new Point(26, 80);
            lblAutor.Name = "lblAutor";
            lblAutor.Size = new Size(40, 15);
            lblAutor.TabIndex = 0;
            lblAutor.Text = "Autor:";
            // 
            // lblNaziv
            // 
            lblNaziv.AutoSize = true;
            lblNaziv.Location = new Point(26, 123);
            lblNaziv.Name = "lblNaziv";
            lblNaziv.Size = new Size(74, 15);
            lblNaziv.TabIndex = 1;
            lblNaziv.Text = "Naziv knjige:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 171);
            label3.Name = "label3";
            label3.Size = new Size(95, 15);
            label3.TabIndex = 2;
            label3.Text = "Ukupna količina:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(348, 80);
            label4.Name = "label4";
            label4.Size = new Size(52, 15);
            label4.TabIndex = 3;
            label4.Text = "Korisnik:";
            // 
            // txtAutor
            // 
            txtAutor.Location = new Point(161, 77);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(100, 23);
            txtAutor.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(348, 128);
            label5.Name = "label5";
            label5.Size = new Size(43, 15);
            label5.TabIndex = 8;
            label5.Text = "Knjiga:";
            // 
            // btnIzbrisi
            // 
            btnIzbrisi.Location = new Point(482, 214);
            btnIzbrisi.Name = "btnIzbrisi";
            btnIzbrisi.Size = new Size(86, 23);
            btnIzbrisi.TabIndex = 10;
            btnIzbrisi.Text = "Izbrisi";
            btnIzbrisi.UseVisualStyleBackColor = true;
            btnIzbrisi.Click += btnIzbrisi_Click;
            // 
            // cmbKorisnik
            // 
            cmbKorisnik.FormattingEnabled = true;
            cmbKorisnik.Location = new Point(470, 77);
            cmbKorisnik.Name = "cmbKorisnik";
            cmbKorisnik.Size = new Size(121, 23);
            cmbKorisnik.TabIndex = 11;
            cmbKorisnik.SelectedIndexChanged += cmbKorisnik_SelectedIndexChanged;
            // 
            // cmbKnjiga
            // 
            cmbKnjiga.FormattingEnabled = true;
            cmbKnjiga.Location = new Point(470, 120);
            cmbKnjiga.Name = "cmbKnjiga";
            cmbKnjiga.Size = new Size(121, 23);
            cmbKnjiga.TabIndex = 12;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(203, 274);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(335, 150);
            dataGridView1.TabIndex = 13;
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(186, 214);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(75, 23);
            btnDodaj.TabIndex = 14;
            btnDodaj.Text = "Dodaj knjigu";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;
            // 
            // txtNazivKnjige
            // 
            txtNazivKnjige.Location = new Point(161, 120);
            txtNazivKnjige.Name = "txtNazivKnjige";
            txtNazivKnjige.Size = new Size(100, 23);
            txtNazivKnjige.TabIndex = 15;
            // 
            // txtKoličina
            // 
            txtKoličina.Location = new Point(161, 168);
            txtKoličina.Name = "txtKoličina";
            txtKoličina.Size = new Size(100, 23);
            txtKoličina.TabIndex = 16;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtKoličina);
            Controls.Add(txtNazivKnjige);
            Controls.Add(btnDodaj);
            Controls.Add(dataGridView1);
            Controls.Add(cmbKnjiga);
            Controls.Add(cmbKorisnik);
            Controls.Add(btnIzbrisi);
            Controls.Add(label5);
            Controls.Add(txtAutor);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(lblNaziv);
            Controls.Add(lblAutor);
            Name = "Form3";
            Text = "Knjige";
            Load += Form3_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAutor;
        private Label lblNaziv;
        private Label label3;
        private Label label4;
        private TextBox txtAutor;
        private Button button1;
        private Label label5;
        private Button button2;
        private Button btnIzbrisi;
        private ComboBox cmbKorisnik;
        private ComboBox cmbKnjiga;
        private DataGridView dataGridView1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button btnDodaj;
        private TextBox txtNazivKnjige;
        private TextBox txtKoličina;
    }
}