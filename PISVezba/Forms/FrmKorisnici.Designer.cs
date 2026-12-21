namespace PISVezba.Forms
{
    partial class FrmKorisnici
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblPretraga = new System.Windows.Forms.Label();
            this.txtPretraga = new System.Windows.Forms.TextBox();
            this.lblRolaFilter = new System.Windows.Forms.Label();
            this.cmbRolaFilter = new System.Windows.Forms.ComboBox();
            this.btnPretrazi = new System.Windows.Forms.Button();
            this.btnPonisti = new System.Windows.Forms.Button();
            this.pnlUnos = new System.Windows.Forms.Panel();
            this.pnlLinija = new System.Windows.Forms.Panel();
            this.lblUnosNaslov = new System.Windows.Forms.Label();
            this.lblKorisnik = new System.Windows.Forms.Label();
            this.txtKorisnik = new System.Windows.Forms.TextBox();
            this.lblLozinka = new System.Windows.Forms.Label();
            this.txtLozinka = new System.Windows.Forms.TextBox();
            this.lblLozinka2 = new System.Windows.Forms.Label();
            this.txtLozinka2 = new System.Windows.Forms.TextBox();
            this.lblRola = new System.Windows.Forms.Label();
            this.cmbRola = new System.Windows.Forms.ComboBox();
            this.lblNapomena = new System.Windows.Forms.Label();
            this.btnDodaj = new System.Windows.Forms.Button();
            this.btnIzmeni = new System.Windows.Forms.Button();
            this.btnObrisi = new System.Windows.Forms.Button();
            this.btnOcisti = new System.Windows.Forms.Button();
            this.dgvKorisnici = new System.Windows.Forms.DataGridView();
            this.pnlFilter.SuspendLayout();
            this.pnlUnos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKorisnici)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Controls.Add(this.lblPretraga);
            this.pnlFilter.Controls.Add(this.txtPretraga);
            this.pnlFilter.Controls.Add(this.lblRolaFilter);
            this.pnlFilter.Controls.Add(this.cmbRolaFilter);
            this.pnlFilter.Controls.Add(this.btnPretrazi);
            this.pnlFilter.Controls.Add(this.btnPonisti);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(780, 80);
            this.pnlFilter.TabIndex = 0;
            // 
            // lblPretraga
            // 
            this.lblPretraga.AutoSize = true;
            this.lblPretraga.Location = new System.Drawing.Point(20, 10);
            this.lblPretraga.Name = "lblPretraga";
            this.lblPretraga.Size = new System.Drawing.Size(105, 19);
            this.lblPretraga.TabIndex = 0;
            this.lblPretraga.Text = "Korisničko ime";
            // 
            // txtPretraga
            // 
            this.txtPretraga.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPretraga.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPretraga.Location = new System.Drawing.Point(20, 32);
            this.txtPretraga.Name = "txtPretraga";
            this.txtPretraga.Size = new System.Drawing.Size(220, 27);
            this.txtPretraga.TabIndex = 1;
            // 
            // lblRolaFilter
            // 
            this.lblRolaFilter.AutoSize = true;
            this.lblRolaFilter.Location = new System.Drawing.Point(260, 10);
            this.lblRolaFilter.Name = "lblRolaFilter";
            this.lblRolaFilter.Size = new System.Drawing.Size(44, 19);
            this.lblRolaFilter.TabIndex = 2;
            this.lblRolaFilter.Text = "Uloga";
            // 
            // cmbRolaFilter
            // 
            this.cmbRolaFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRolaFilter.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbRolaFilter.FormattingEnabled = true;
            this.cmbRolaFilter.Items.AddRange(new object[] {
            "Sve uloge",
            "admin",
            "osoblje"});
            this.cmbRolaFilter.Location = new System.Drawing.Point(260, 32);
            this.cmbRolaFilter.Name = "cmbRolaFilter";
            this.cmbRolaFilter.Size = new System.Drawing.Size(160, 28);
            this.cmbRolaFilter.TabIndex = 3;
            // 
            // btnPretrazi
            // 
            this.btnPretrazi.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnPretrazi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPretrazi.FlatAppearance.BorderSize = 0;
            this.btnPretrazi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btnPretrazi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPretrazi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnPretrazi.ForeColor = System.Drawing.Color.White;
            this.btnPretrazi.Location = new System.Drawing.Point(440, 28);
            this.btnPretrazi.Name = "btnPretrazi";
            this.btnPretrazi.Size = new System.Drawing.Size(100, 34);
            this.btnPretrazi.TabIndex = 4;
            this.btnPretrazi.Text = "Pretraži";
            this.btnPretrazi.UseVisualStyleBackColor = false;
            // 
            // btnPonisti
            // 
            this.btnPonisti.BackColor = System.Drawing.Color.White;
            this.btnPonisti.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPonisti.FlatAppearance.BorderColor = System.Drawing.Color.MidnightBlue;
            this.btnPonisti.FlatAppearance.BorderSize = 1;
            this.btnPonisti.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gainsboro;
            this.btnPonisti.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPonisti.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnPonisti.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnPonisti.Location = new System.Drawing.Point(550, 28);
            this.btnPonisti.Name = "btnPonisti";
            this.btnPonisti.Size = new System.Drawing.Size(90, 34);
            this.btnPonisti.TabIndex = 5;
            this.btnPonisti.Text = "Poništi";
            this.btnPonisti.UseVisualStyleBackColor = false;
            // 
            // pnlUnos
            // 
            this.pnlUnos.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlUnos.Controls.Add(this.pnlLinija);
            this.pnlUnos.Controls.Add(this.lblUnosNaslov);
            this.pnlUnos.Controls.Add(this.lblKorisnik);
            this.pnlUnos.Controls.Add(this.txtKorisnik);
            this.pnlUnos.Controls.Add(this.lblLozinka);
            this.pnlUnos.Controls.Add(this.txtLozinka);
            this.pnlUnos.Controls.Add(this.lblLozinka2);
            this.pnlUnos.Controls.Add(this.txtLozinka2);
            this.pnlUnos.Controls.Add(this.lblRola);
            this.pnlUnos.Controls.Add(this.cmbRola);
            this.pnlUnos.Controls.Add(this.lblNapomena);
            this.pnlUnos.Controls.Add(this.btnDodaj);
            this.pnlUnos.Controls.Add(this.btnIzmeni);
            this.pnlUnos.Controls.Add(this.btnObrisi);
            this.pnlUnos.Controls.Add(this.btnOcisti);
            this.pnlUnos.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlUnos.Location = new System.Drawing.Point(520, 80);
            this.pnlUnos.Name = "pnlUnos";
            this.pnlUnos.Size = new System.Drawing.Size(260, 460);
            this.pnlUnos.TabIndex = 1;
            // 
            // pnlLinija
            // 
            this.pnlLinija.BackColor = System.Drawing.Color.Gainsboro;
            this.pnlLinija.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLinija.Location = new System.Drawing.Point(0, 0);
            this.pnlLinija.Name = "pnlLinija";
            this.pnlLinija.Size = new System.Drawing.Size(1, 460);
            this.pnlLinija.TabIndex = 20;
            // 
            // lblUnosNaslov
            // 
            this.lblUnosNaslov.AutoSize = true;
            this.lblUnosNaslov.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblUnosNaslov.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblUnosNaslov.Location = new System.Drawing.Point(20, 12);
            this.lblUnosNaslov.Name = "lblUnosNaslov";
            this.lblUnosNaslov.Size = new System.Drawing.Size(125, 21);
            this.lblUnosNaslov.TabIndex = 8;
            this.lblUnosNaslov.Text = "Podaci o nalogu";
            // 
            // lblKorisnik
            // 
            this.lblKorisnik.AutoSize = true;
            this.lblKorisnik.Location = new System.Drawing.Point(20, 48);
            this.lblKorisnik.Name = "lblKorisnik";
            this.lblKorisnik.Size = new System.Drawing.Size(105, 19);
            this.lblKorisnik.TabIndex = 9;
            this.lblKorisnik.Text = "Korisničko ime";
            // 
            // txtKorisnik
            // 
            this.txtKorisnik.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKorisnik.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtKorisnik.Location = new System.Drawing.Point(20, 68);
            this.txtKorisnik.MaxLength = 50;
            this.txtKorisnik.Name = "txtKorisnik";
            this.txtKorisnik.Size = new System.Drawing.Size(220, 27);
            this.txtKorisnik.TabIndex = 0;
            // 
            // lblLozinka
            // 
            this.lblLozinka.AutoSize = true;
            this.lblLozinka.Location = new System.Drawing.Point(20, 108);
            this.lblLozinka.Name = "lblLozinka";
            this.lblLozinka.Size = new System.Drawing.Size(57, 19);
            this.lblLozinka.TabIndex = 10;
            this.lblLozinka.Text = "Lozinka";
            // 
            // txtLozinka
            // 
            this.txtLozinka.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLozinka.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtLozinka.Location = new System.Drawing.Point(20, 128);
            this.txtLozinka.Name = "txtLozinka";
            this.txtLozinka.Size = new System.Drawing.Size(220, 27);
            this.txtLozinka.TabIndex = 1;
            this.txtLozinka.UseSystemPasswordChar = true;
            // 
            // lblLozinka2
            // 
            this.lblLozinka2.AutoSize = true;
            this.lblLozinka2.Location = new System.Drawing.Point(20, 168);
            this.lblLozinka2.Name = "lblLozinka2";
            this.lblLozinka2.Size = new System.Drawing.Size(116, 19);
            this.lblLozinka2.TabIndex = 11;
            this.lblLozinka2.Text = "Ponovite lozinku";
            // 
            // txtLozinka2
            // 
            this.txtLozinka2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLozinka2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtLozinka2.Location = new System.Drawing.Point(20, 188);
            this.txtLozinka2.Name = "txtLozinka2";
            this.txtLozinka2.Size = new System.Drawing.Size(220, 27);
            this.txtLozinka2.TabIndex = 2;
            this.txtLozinka2.UseSystemPasswordChar = true;
            // 
            // lblRola
            // 
            this.lblRola.AutoSize = true;
            this.lblRola.Location = new System.Drawing.Point(20, 228);
            this.lblRola.Name = "lblRola";
            this.lblRola.Size = new System.Drawing.Size(44, 19);
            this.lblRola.TabIndex = 12;
            this.lblRola.Text = "Uloga";
            // 
            // cmbRola
            // 
            this.cmbRola.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRola.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbRola.FormattingEnabled = true;
            this.cmbRola.Items.AddRange(new object[] {
            "osoblje",
            "admin"});
            this.cmbRola.Location = new System.Drawing.Point(20, 248);
            this.cmbRola.Name = "cmbRola";
            this.cmbRola.Size = new System.Drawing.Size(220, 28);
            this.cmbRola.TabIndex = 3;
            // 
            // lblNapomena
            // 
            this.lblNapomena.ForeColor = System.Drawing.Color.DimGray;
            this.lblNapomena.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNapomena.Location = new System.Drawing.Point(20, 284);
            this.lblNapomena.Name = "lblNapomena";
            this.lblNapomena.Size = new System.Drawing.Size(220, 34);
            this.lblNapomena.TabIndex = 13;
            this.lblNapomena.Text = "Pri izmeni ostavite lozinku praznu ako se ne menja.";
            // 
            // btnDodaj
            // 
            this.btnDodaj.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnDodaj.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDodaj.FlatAppearance.BorderSize = 0;
            this.btnDodaj.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btnDodaj.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDodaj.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnDodaj.ForeColor = System.Drawing.Color.White;
            this.btnDodaj.Location = new System.Drawing.Point(20, 334);
            this.btnDodaj.Name = "btnDodaj";
            this.btnDodaj.Size = new System.Drawing.Size(105, 36);
            this.btnDodaj.TabIndex = 4;
            this.btnDodaj.Text = "Dodaj";
            this.btnDodaj.UseVisualStyleBackColor = false;
            // 
            // btnIzmeni
            // 
            this.btnIzmeni.BackColor = System.Drawing.Color.White;
            this.btnIzmeni.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIzmeni.FlatAppearance.BorderColor = System.Drawing.Color.MidnightBlue;
            this.btnIzmeni.FlatAppearance.BorderSize = 1;
            this.btnIzmeni.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gainsboro;
            this.btnIzmeni.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIzmeni.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnIzmeni.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnIzmeni.Location = new System.Drawing.Point(135, 334);
            this.btnIzmeni.Name = "btnIzmeni";
            this.btnIzmeni.Size = new System.Drawing.Size(105, 36);
            this.btnIzmeni.TabIndex = 5;
            this.btnIzmeni.Text = "Izmeni";
            this.btnIzmeni.UseVisualStyleBackColor = false;
            // 
            // btnObrisi
            // 
            this.btnObrisi.BackColor = System.Drawing.Color.Firebrick;
            this.btnObrisi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnObrisi.FlatAppearance.BorderSize = 0;
            this.btnObrisi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.IndianRed;
            this.btnObrisi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnObrisi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnObrisi.ForeColor = System.Drawing.Color.White;
            this.btnObrisi.Location = new System.Drawing.Point(20, 378);
            this.btnObrisi.Name = "btnObrisi";
            this.btnObrisi.Size = new System.Drawing.Size(105, 36);
            this.btnObrisi.TabIndex = 6;
            this.btnObrisi.Text = "Obriši";
            this.btnObrisi.UseVisualStyleBackColor = false;
            // 
            // btnOcisti
            // 
            this.btnOcisti.BackColor = System.Drawing.Color.White;
            this.btnOcisti.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOcisti.FlatAppearance.BorderColor = System.Drawing.Color.MidnightBlue;
            this.btnOcisti.FlatAppearance.BorderSize = 1;
            this.btnOcisti.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gainsboro;
            this.btnOcisti.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOcisti.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnOcisti.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnOcisti.Location = new System.Drawing.Point(135, 378);
            this.btnOcisti.Name = "btnOcisti";
            this.btnOcisti.Size = new System.Drawing.Size(105, 36);
            this.btnOcisti.TabIndex = 7;
            this.btnOcisti.Text = "Očisti";
            this.btnOcisti.UseVisualStyleBackColor = false;
            // 
            // dgvKorisnici
            // 
            this.dgvKorisnici.AllowUserToAddRows = false;
            this.dgvKorisnici.AllowUserToDeleteRows = false;
            this.dgvKorisnici.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.dgvKorisnici.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvKorisnici.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKorisnici.BackgroundColor = System.Drawing.Color.White;
            this.dgvKorisnici.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvKorisnici.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvKorisnici.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvKorisnici.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvKorisnici.ColumnHeadersHeight = 38;
            this.dgvKorisnici.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvKorisnici.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvKorisnici.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKorisnici.EnableHeadersVisualStyles = false;
            this.dgvKorisnici.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvKorisnici.Location = new System.Drawing.Point(0, 80);
            this.dgvKorisnici.MultiSelect = false;
            this.dgvKorisnici.Name = "dgvKorisnici";
            this.dgvKorisnici.ReadOnly = true;
            this.dgvKorisnici.RowHeadersVisible = false;
            this.dgvKorisnici.RowTemplate.Height = 32;
            this.dgvKorisnici.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKorisnici.Size = new System.Drawing.Size(520, 460);
            this.dgvKorisnici.TabIndex = 2;
            // 
            // FrmKorisnici
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(780, 540);
            this.Controls.Add(this.dgvKorisnici);
            this.Controls.Add(this.pnlUnos);
            this.Controls.Add(this.pnlFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmKorisnici";
            this.Text = "Nalozi zaposlenih";
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlUnos.ResumeLayout(false);
            this.pnlUnos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKorisnici)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblPretraga;
        private System.Windows.Forms.TextBox txtPretraga;
        private System.Windows.Forms.Label lblRolaFilter;
        private System.Windows.Forms.ComboBox cmbRolaFilter;
        private System.Windows.Forms.Button btnPretrazi;
        private System.Windows.Forms.Button btnPonisti;
        private System.Windows.Forms.Panel pnlUnos;
        private System.Windows.Forms.Panel pnlLinija;
        private System.Windows.Forms.Label lblUnosNaslov;
        private System.Windows.Forms.Label lblKorisnik;
        private System.Windows.Forms.TextBox txtKorisnik;
        private System.Windows.Forms.Label lblLozinka;
        private System.Windows.Forms.TextBox txtLozinka;
        private System.Windows.Forms.Label lblLozinka2;
        private System.Windows.Forms.TextBox txtLozinka2;
        private System.Windows.Forms.Label lblRola;
        private System.Windows.Forms.ComboBox cmbRola;
        private System.Windows.Forms.Label lblNapomena;
        private System.Windows.Forms.Button btnDodaj;
        private System.Windows.Forms.Button btnIzmeni;
        private System.Windows.Forms.Button btnObrisi;
        private System.Windows.Forms.Button btnOcisti;
        private System.Windows.Forms.DataGridView dgvKorisnici;
    }
}