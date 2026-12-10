namespace PISVezba.Forms
{
    partial class FrmRezervacije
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
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnPretrazi = new System.Windows.Forms.Button();
            this.btnPonisti = new System.Windows.Forms.Button();
            this.pnlUnos = new System.Windows.Forms.Panel();
            this.pnlLinija = new System.Windows.Forms.Panel();
            this.lblUnosNaslov = new System.Windows.Forms.Label();
            this.lblGost = new System.Windows.Forms.Label();
            this.cmbGost = new System.Windows.Forms.ComboBox();
            this.lblSoba = new System.Windows.Forms.Label();
            this.cmbSoba = new System.Windows.Forms.ComboBox();
            this.lblOd = new System.Windows.Forms.Label();
            this.dtpOd = new System.Windows.Forms.DateTimePicker();
            this.lblDo = new System.Windows.Forms.Label();
            this.dtpDo = new System.Windows.Forms.DateTimePicker();
            this.lblStatusUnos = new System.Windows.Forms.Label();
            this.cmbStatusUnos = new System.Windows.Forms.ComboBox();
            this.lblUkupno = new System.Windows.Forms.Label();
            this.btnDodaj = new System.Windows.Forms.Button();
            this.btnIzmeni = new System.Windows.Forms.Button();
            this.btnObrisi = new System.Windows.Forms.Button();
            this.btnOcisti = new System.Windows.Forms.Button();
            this.dgvRezervacije = new System.Windows.Forms.DataGridView();
            this.pnlFilter.SuspendLayout();
            this.pnlUnos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRezervacije)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Controls.Add(this.lblPretraga);
            this.pnlFilter.Controls.Add(this.txtPretraga);
            this.pnlFilter.Controls.Add(this.lblStatus);
            this.pnlFilter.Controls.Add(this.cmbStatus);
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
            this.lblPretraga.Size = new System.Drawing.Size(122, 19);
            this.lblPretraga.TabIndex = 0;
            this.lblPretraga.Text = "Gost ili broj sobe";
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
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(260, 10);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(48, 19);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Status";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Svi statusi",
            "Aktivna",
            "Plaćeno",
            "Završena",
            "Otkazana"});
            this.cmbStatus.Location = new System.Drawing.Point(260, 32);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(160, 28);
            this.cmbStatus.TabIndex = 3;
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
            this.pnlUnos.Controls.Add(this.lblGost);
            this.pnlUnos.Controls.Add(this.cmbGost);
            this.pnlUnos.Controls.Add(this.lblSoba);
            this.pnlUnos.Controls.Add(this.cmbSoba);
            this.pnlUnos.Controls.Add(this.lblOd);
            this.pnlUnos.Controls.Add(this.dtpOd);
            this.pnlUnos.Controls.Add(this.lblDo);
            this.pnlUnos.Controls.Add(this.dtpDo);
            this.pnlUnos.Controls.Add(this.lblStatusUnos);
            this.pnlUnos.Controls.Add(this.cmbStatusUnos);
            this.pnlUnos.Controls.Add(this.lblUkupno);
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
            this.lblUnosNaslov.Location = new System.Drawing.Point(20, 10);
            this.lblUnosNaslov.Name = "lblUnosNaslov";
            this.lblUnosNaslov.Size = new System.Drawing.Size(158, 21);
            this.lblUnosNaslov.TabIndex = 9;
            this.lblUnosNaslov.Text = "Podaci o rezervaciji";
            // 
            // lblGost
            // 
            this.lblGost.AutoSize = true;
            this.lblGost.Location = new System.Drawing.Point(20, 42);
            this.lblGost.Name = "lblGost";
            this.lblGost.Size = new System.Drawing.Size(37, 19);
            this.lblGost.TabIndex = 10;
            this.lblGost.Text = "Gost";
            // 
            // cmbGost
            // 
            this.cmbGost.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGost.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbGost.FormattingEnabled = true;
            this.cmbGost.Location = new System.Drawing.Point(20, 62);
            this.cmbGost.Name = "cmbGost";
            this.cmbGost.Size = new System.Drawing.Size(220, 28);
            this.cmbGost.TabIndex = 0;
            // 
            // lblSoba
            // 
            this.lblSoba.AutoSize = true;
            this.lblSoba.Location = new System.Drawing.Point(20, 98);
            this.lblSoba.Name = "lblSoba";
            this.lblSoba.Size = new System.Drawing.Size(40, 19);
            this.lblSoba.TabIndex = 11;
            this.lblSoba.Text = "Soba";
            // 
            // cmbSoba
            // 
            this.cmbSoba.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSoba.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbSoba.FormattingEnabled = true;
            this.cmbSoba.Location = new System.Drawing.Point(20, 118);
            this.cmbSoba.Name = "cmbSoba";
            this.cmbSoba.Size = new System.Drawing.Size(220, 28);
            this.cmbSoba.TabIndex = 1;
            // 
            // lblOd
            // 
            this.lblOd.AutoSize = true;
            this.lblOd.Location = new System.Drawing.Point(20, 154);
            this.lblOd.Name = "lblOd";
            this.lblOd.Size = new System.Drawing.Size(68, 19);
            this.lblOd.TabIndex = 12;
            this.lblOd.Text = "Datum od";
            // 
            // dtpOd
            // 
            this.dtpOd.CustomFormat = "dd.MM.yyyy";
            this.dtpOd.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpOd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpOd.Location = new System.Drawing.Point(20, 174);
            this.dtpOd.Name = "dtpOd";
            this.dtpOd.Size = new System.Drawing.Size(220, 27);
            this.dtpOd.TabIndex = 2;
            // 
            // lblDo
            // 
            this.lblDo.AutoSize = true;
            this.lblDo.Location = new System.Drawing.Point(20, 210);
            this.lblDo.Name = "lblDo";
            this.lblDo.Size = new System.Drawing.Size(68, 19);
            this.lblDo.TabIndex = 13;
            this.lblDo.Text = "Datum do";
            // 
            // dtpDo
            // 
            this.dtpDo.CustomFormat = "dd.MM.yyyy";
            this.dtpDo.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpDo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDo.Location = new System.Drawing.Point(20, 230);
            this.dtpDo.Name = "dtpDo";
            this.dtpDo.Size = new System.Drawing.Size(220, 27);
            this.dtpDo.TabIndex = 3;
            // 
            // lblStatusUnos
            // 
            this.lblStatusUnos.AutoSize = true;
            this.lblStatusUnos.Location = new System.Drawing.Point(20, 266);
            this.lblStatusUnos.Name = "lblStatusUnos";
            this.lblStatusUnos.Size = new System.Drawing.Size(48, 19);
            this.lblStatusUnos.TabIndex = 14;
            this.lblStatusUnos.Text = "Status";
            // 
            // cmbStatusUnos
            // 
            this.cmbStatusUnos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusUnos.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbStatusUnos.FormattingEnabled = true;
            this.cmbStatusUnos.Items.AddRange(new object[] {
            "Aktivna",
            "Plaćeno",
            "Završena",
            "Otkazana"});
            this.cmbStatusUnos.Location = new System.Drawing.Point(20, 286);
            this.cmbStatusUnos.Name = "cmbStatusUnos";
            this.cmbStatusUnos.Size = new System.Drawing.Size(220, 28);
            this.cmbStatusUnos.TabIndex = 4;
            // 
            // lblUkupno
            // 
            this.lblUkupno.AutoSize = true;
            this.lblUkupno.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblUkupno.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblUkupno.Location = new System.Drawing.Point(20, 326);
            this.lblUkupno.Name = "lblUkupno";
            this.lblUkupno.Size = new System.Drawing.Size(86, 19);
            this.lblUkupno.TabIndex = 15;
            this.lblUkupno.Text = "Ukupno: 0,00";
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
            this.btnDodaj.Location = new System.Drawing.Point(20, 358);
            this.btnDodaj.Name = "btnDodaj";
            this.btnDodaj.Size = new System.Drawing.Size(105, 36);
            this.btnDodaj.TabIndex = 5;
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
            this.btnIzmeni.Location = new System.Drawing.Point(135, 358);
            this.btnIzmeni.Name = "btnIzmeni";
            this.btnIzmeni.Size = new System.Drawing.Size(105, 36);
            this.btnIzmeni.TabIndex = 6;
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
            this.btnObrisi.Location = new System.Drawing.Point(20, 402);
            this.btnObrisi.Name = "btnObrisi";
            this.btnObrisi.Size = new System.Drawing.Size(105, 36);
            this.btnObrisi.TabIndex = 7;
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
            this.btnOcisti.Location = new System.Drawing.Point(135, 402);
            this.btnOcisti.Name = "btnOcisti";
            this.btnOcisti.Size = new System.Drawing.Size(105, 36);
            this.btnOcisti.TabIndex = 8;
            this.btnOcisti.Text = "Očisti";
            this.btnOcisti.UseVisualStyleBackColor = false;
            // 
            // dgvRezervacije
            // 
            this.dgvRezervacije.AllowUserToAddRows = false;
            this.dgvRezervacije.AllowUserToDeleteRows = false;
            this.dgvRezervacije.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.dgvRezervacije.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRezervacije.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRezervacije.BackgroundColor = System.Drawing.Color.White;
            this.dgvRezervacije.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRezervacije.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRezervacije.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRezervacije.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvRezervacije.ColumnHeadersHeight = 38;
            this.dgvRezervacije.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.LightSteelBlue;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRezervacije.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvRezervacije.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRezervacije.EnableHeadersVisualStyles = false;
            this.dgvRezervacije.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvRezervacije.Location = new System.Drawing.Point(0, 80);
            this.dgvRezervacije.MultiSelect = false;
            this.dgvRezervacije.Name = "dgvRezervacije";
            this.dgvRezervacije.ReadOnly = true;
            this.dgvRezervacije.RowHeadersVisible = false;
            this.dgvRezervacije.RowTemplate.Height = 32;
            this.dgvRezervacije.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRezervacije.Size = new System.Drawing.Size(520, 460);
            this.dgvRezervacije.TabIndex = 2;
            // 
            // FrmRezervacije
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(780, 540);
            this.Controls.Add(this.dgvRezervacije);
            this.Controls.Add(this.pnlUnos);
            this.Controls.Add(this.pnlFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmRezervacije";
            this.Text = "Rezervacije";
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlUnos.ResumeLayout(false);
            this.pnlUnos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRezervacije)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblPretraga;
        private System.Windows.Forms.TextBox txtPretraga;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnPretrazi;
        private System.Windows.Forms.Button btnPonisti;
        private System.Windows.Forms.Panel pnlUnos;
        private System.Windows.Forms.Panel pnlLinija;
        private System.Windows.Forms.Label lblUnosNaslov;
        private System.Windows.Forms.Label lblGost;
        private System.Windows.Forms.ComboBox cmbGost;
        private System.Windows.Forms.Label lblSoba;
        private System.Windows.Forms.ComboBox cmbSoba;
        private System.Windows.Forms.Label lblOd;
        private System.Windows.Forms.DateTimePicker dtpOd;
        private System.Windows.Forms.Label lblDo;
        private System.Windows.Forms.DateTimePicker dtpDo;
        private System.Windows.Forms.Label lblStatusUnos;
        private System.Windows.Forms.ComboBox cmbStatusUnos;
        private System.Windows.Forms.Label lblUkupno;
        private System.Windows.Forms.Button btnDodaj;
        private System.Windows.Forms.Button btnIzmeni;
        private System.Windows.Forms.Button btnObrisi;
        private System.Windows.Forms.Button btnOcisti;
        private System.Windows.Forms.DataGridView dgvRezervacije;
    }
}