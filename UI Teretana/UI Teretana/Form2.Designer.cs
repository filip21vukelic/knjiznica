namespace UI_Teretana
{
    partial class Form2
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
            lblIme = new Label();
            lblPrezime = new Label();
            lblBrojIskaznice = new Label();
            label4 = new Label();
            txtIme = new TextBox();
            txtPrezime = new TextBox();
            txtBrojIskaznice = new TextBox();
            btnDodajKorisnika = new Button();
            dataGridView1 = new DataGridView();
            label5 = new Label();
            label6 = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblIme
            // 
            lblIme.AutoSize = true;
            lblIme.Location = new Point(45, 100);
            lblIme.Name = "lblIme";
            lblIme.Size = new Size(30, 15);
            lblIme.TabIndex = 0;
            lblIme.Text = "Ime:";
            // 
            // lblPrezime
            // 
            lblPrezime.AutoSize = true;
            lblPrezime.Location = new Point(45, 146);
            lblPrezime.Name = "lblPrezime";
            lblPrezime.Size = new Size(52, 15);
            lblPrezime.TabIndex = 1;
            lblPrezime.Text = "Prezime:";
            // 
            // lblBrojIskaznice
            // 
            lblBrojIskaznice.AutoSize = true;
            lblBrojIskaznice.Location = new Point(45, 188);
            lblBrojIskaznice.Name = "lblBrojIskaznice";
            lblBrojIskaznice.Size = new Size(81, 15);
            lblBrojIskaznice.TabIndex = 2;
            lblBrojIskaznice.Text = "Broj iskaznice:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(190, 229);
            label4.Name = "label4";
            label4.Size = new Size(0, 15);
            label4.TabIndex = 3;
            // 
            // txtIme
            // 
            txtIme.Location = new Point(159, 97);
            txtIme.Name = "txtIme";
            txtIme.Size = new Size(100, 23);
            txtIme.TabIndex = 4;
            // 
            // txtPrezime
            // 
            txtPrezime.Location = new Point(159, 143);
            txtPrezime.Name = "txtPrezime";
            txtPrezime.Size = new Size(100, 23);
            txtPrezime.TabIndex = 5;
            // 
            // txtBrojIskaznice
            // 
            txtBrojIskaznice.Location = new Point(159, 185);
            txtBrojIskaznice.Name = "txtBrojIskaznice";
            txtBrojIskaznice.Size = new Size(100, 23);
            txtBrojIskaznice.TabIndex = 6;
            // 
            // btnDodajKorisnika
            // 
            btnDodajKorisnika.Location = new Point(101, 295);
            btnDodajKorisnika.Name = "btnDodajKorisnika";
            btnDodajKorisnika.Size = new Size(114, 23);
            btnDodajKorisnika.TabIndex = 7;
            btnDodajKorisnika.Text = "Dodaj korisnika";
            btnDodajKorisnika.UseVisualStyleBackColor = true;
            btnDodajKorisnika.Click += btnDodajKorisnika_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(448, 100);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(260, 176);
            dataGridView1.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(325, 100);
            label5.Name = "label5";
            label5.Size = new Size(100, 15);
            label5.TabIndex = 9;
            label5.Text = "Pregled korisnika:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(294, 32);
            label6.Name = "label6";
            label6.Size = new Size(84, 15);
            label6.TabIndex = 10;
            label6.Text = "Unos korisnika";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(dataGridView1);
            Controls.Add(btnDodajKorisnika);
            Controls.Add(txtBrojIskaznice);
            Controls.Add(txtPrezime);
            Controls.Add(txtIme);
            Controls.Add(label4);
            Controls.Add(lblBrojIskaznice);
            Controls.Add(lblPrezime);
            Controls.Add(lblIme);
            Name = "Form2";
            Text = "UnosKorisnika";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIme;
        private Label lblPrezime;
        private Label lblBrojIskaznice;
        private Label label4;
        private TextBox txtIme;
        private TextBox txtPrezime;
        private TextBox txtBrojIskaznice;
        private Button btnDodajKorisnika;
        private DataGridView dataGridView1;
        private Label label5;
        private Label label6;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}