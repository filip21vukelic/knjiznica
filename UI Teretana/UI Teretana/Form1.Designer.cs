namespace UI_Teretana
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnKnjige = new Button();
            btnPosudba = new Button();
            btnIzlaz = new Button();
            btnKorisnici = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(320, 45);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 0;
            label1.Text = "Sustav biblioteka";
            label1.Click += label1_Click;
            // 
            // btnKnjige
            // 
            btnKnjige.Location = new Point(176, 215);
            btnKnjige.Name = "btnKnjige";
            btnKnjige.Size = new Size(127, 23);
            btnKnjige.TabIndex = 2;
            btnKnjige.Text = "Knjige";
            btnKnjige.UseVisualStyleBackColor = true;
            // 
            // btnPosudba
            // 
            btnPosudba.Location = new Point(410, 164);
            btnPosudba.Name = "btnPosudba";
            btnPosudba.Size = new Size(127, 23);
            btnPosudba.TabIndex = 3;
            btnPosudba.Text = "Posudba";
            btnPosudba.UseVisualStyleBackColor = true;
            btnPosudba.Click += btnPosudba_Click;
            // 
            // btnIzlaz
            // 
            btnIzlaz.Location = new Point(410, 215);
            btnIzlaz.Name = "btnIzlaz";
            btnIzlaz.Size = new Size(127, 23);
            btnIzlaz.TabIndex = 5;
            btnIzlaz.Text = "Izlaz";
            btnIzlaz.UseVisualStyleBackColor = true;
            btnIzlaz.Click += btnIzlaz_Click;
            // 
            // btnKorisnici
            // 
            btnKorisnici.Location = new Point(176, 164);
            btnKorisnici.Name = "btnKorisnici";
            btnKorisnici.Size = new Size(127, 23);
            btnKorisnici.TabIndex = 6;
            btnKorisnici.Text = "Korisnici";
            btnKorisnici.UseVisualStyleBackColor = true;
            btnKorisnici.Click += btnKorisnici_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnKorisnici);
            Controls.Add(btnIzlaz);
            Controls.Add(btnPosudba);
            Controls.Add(btnKnjige);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Sustav biblioteka";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnKnjige;
        private Button btnPosudba;
        private Button btnIzlaz;
        private Button btnKorisnici;
    }
}
