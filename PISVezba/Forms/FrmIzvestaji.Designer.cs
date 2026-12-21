namespace PISVezba.Forms
{
    partial class FrmIzvestaji
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlFilteri = new System.Windows.Forms.Panel();
            this.btnIzveziCsv = new System.Windows.Forms.Button();
            this.btnStampaj = new System.Windows.Forms.Button();
            this.btnPrikazi = new System.Windows.Forms.Button();
            this.dtpDo = new System.Windows.Forms.DateTimePicker();
            this.lblDo = new System.Windows.Forms.Label();
            this.dtpOd = new System.Windows.Forms.DateTimePicker();
            this.lblOd = new System.Windows.Forms.Label();
            this.cmbTipIzvestaja = new System.Windows.Forms.ComboBox();
            this.lblIzvestaj = new System.Windows.Forms.Label();
            this.dgvIzvestaj = new System.Windows.Forms.DataGridView();
            this.pnlZbir = new System.Windows.Forms.Panel();
            this.lblZbir = new System.Windows.Forms.Label();
            this.pnlFilteri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIzvestaj)).BeginInit();
            this.pnlZbir.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlFilteri
            // 
            this.pnlFilteri.BackColor = System.Drawing.Color.White;
            this.pnlFilteri.Controls.Add(this.btnIzveziCsv);
            this.pnlFilteri.Controls.Add(this.btnStampaj);
            this.pnlFilteri.Controls.Add(this.btnPrikazi);
            this.pnlFilteri.Controls.Add(this.dtpDo);
            this.pnlFilteri.Controls.Add(this.lblDo);
            this.pnlFilteri.Controls.Add(this.dtpOd);
            this.pnlFilteri.Controls.Add(this.lblOd);
            this.pnlFilteri.Controls.Add(this.cmbTipIzvestaja);
            this.pnlFilteri.Controls.Add(this.lblIzvestaj);
            this.pnlFilteri.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilteri.Location = new System.Drawing.Point(0, 0);
            this.pnlFilteri.Name = "pnlFilteri";
            this.pnlFilteri.Size = new System.Drawing.Size(1024, 66);
            this.pnlFilteri.TabIndex = 0;
            // 
            // btnIzveziCsv
            // 
            this.btnIzveziCsv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIzveziCsv.BackColor = System.Drawing.Color.SeaGreen;
            this.btnIzveziCsv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIzveziCsv.FlatAppearance.BorderSize = 0;
            this.btnIzveziCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIzveziCsv.ForeColor = System.Drawing.Color.White;
            this.btnIzveziCsv.Location = new System.Drawing.Point(892, 16);
            this.btnIzveziCsv.Name = "btnIzveziCsv";
            this.btnIzveziCsv.Size = new System.Drawing.Size(116, 34);
            this.btnIzveziCsv.TabIndex = 8;
            this.btnIzveziCsv.Text = "Izvezi u CSV";
            this.btnIzveziCsv.UseVisualStyleBackColor = false;
            this.btnIzveziCsv.Click += new System.EventHandler(this.btnIzveziCsv_Click);
            // 
            // btnStampaj
            // 
            this.btnStampaj.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStampaj.BackColor = System.Drawing.Color.SteelBlue;
            this.btnStampaj.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStampaj.FlatAppearance.BorderSize = 0;
            this.btnStampaj.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStampaj.ForeColor = System.Drawing.Color.White;
            this.btnStampaj.Location = new System.Drawing.Point(784, 16);
            this.btnStampaj.Name = "btnStampaj";
            this.btnStampaj.Size = new System.Drawing.Size(100, 34);
            this.btnStampaj.TabIndex = 7;
            this.btnStampaj.Text = "Štampaj";
            this.btnStampaj.UseVisualStyleBackColor = false;
            this.btnStampaj.Click += new System.EventHandler(this.btnStampaj_Click);
            // 
            // btnPrikazi
            // 
            this.btnPrikazi.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnPrikazi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrikazi.FlatAppearance.BorderSize = 0;
            this.btnPrikazi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrikazi.ForeColor = System.Drawing.Color.White;
            this.btnPrikazi.Location = new System.Drawing.Point(674, 16);
            this.btnPrikazi.Name = "btnPrikazi";
            this.btnPrikazi.Size = new System.Drawing.Size(100, 34);
            this.btnPrikazi.TabIndex = 6;
            this.btnPrikazi.Text = "Prikaži";
            this.btnPrikazi.UseVisualStyleBackColor = false;
            this.btnPrikazi.Click += new System.EventHandler(this.btnPrikazi_Click);
            // 
            // dtpDo
            // 
            this.dtpDo.CustomFormat = "dd.MM.yyyy";
            this.dtpDo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDo.Location = new System.Drawing.Point(538, 20);
            this.dtpDo.Name = "dtpDo";
            this.dtpDo.Size = new System.Drawing.Size(118, 27);
            this.dtpDo.TabIndex = 5;
            // 
            // lblDo
            // 
            this.lblDo.AutoSize = true;
            this.lblDo.Location = new System.Drawing.Point(502, 24);
            this.lblDo.Name = "lblDo";
            this.lblDo.Size = new System.Drawing.Size(30, 19);
            this.lblDo.TabIndex = 4;
            this.lblDo.Text = "Do:";
            // 
            // dtpOd
            // 
            this.dtpOd.CustomFormat = "dd.MM.yyyy";
            this.dtpOd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpOd.Location = new System.Drawing.Point(374, 20);
            this.dtpOd.Name = "dtpOd";
            this.dtpOd.Size = new System.Drawing.Size(118, 27);
            this.dtpOd.TabIndex = 3;
            // 
            // lblOd
            // 
            this.lblOd.AutoSize = true;
            this.lblOd.Location = new System.Drawing.Point(338, 24);
            this.lblOd.Name = "lblOd";
            this.lblOd.Size = new System.Drawing.Size(30, 19);
            this.lblOd.TabIndex = 2;
            this.lblOd.Text = "Od:";
            // 
            // cmbTipIzvestaja
            // 
            this.cmbTipIzvestaja.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipIzvestaja.FormattingEnabled = true;
            this.cmbTipIzvestaja.Items.AddRange(new object[] {
                "Pregled rezervacija za period",
                "Prihod i noćenja po sobama",
                "Zauzetost soba (%)",
                "Najčešći gosti"
            });
            this.cmbTipIzvestaja.Location = new System.Drawing.Point(86, 20);
            this.cmbTipIzvestaja.Name = "cmbTipIzvestaja";
            this.cmbTipIzvestaja.Size = new System.Drawing.Size(238, 27);
            this.cmbTipIzvestaja.TabIndex = 1;
            this.cmbTipIzvestaja.SelectedIndexChanged += new System.EventHandler(this.cmbTipIzvestaja_SelectedIndexChanged);
            // 
            // lblIzvestaj
            // 
            this.lblIzvestaj.AutoSize = true;
            this.lblIzvestaj.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblIzvestaj.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblIzvestaj.Location = new System.Drawing.Point(16, 24);
            this.lblIzvestaj.Name = "lblIzvestaj";
            this.lblIzvestaj.Size = new System.Drawing.Size(64, 19);
            this.lblIzvestaj.TabIndex = 0;
            this.lblIzvestaj.Text = "Izveštaj:";
            // 
            // dgvIzvestaj
            // 
            this.dgvIzvestaj.AllowUserToAddRows = false;
            this.dgvIzvestaj.AllowUserToDeleteRows = false;
            this.dgvIzvestaj.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIzvestaj.BackgroundColor = System.Drawing.Color.White;
            this.dgvIzvestaj.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvIzvestaj.ColumnHeadersHeight = 36;
            this.dgvIzvestaj.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvIzvestaj.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvIzvestaj.Location = new System.Drawing.Point(0, 66);
            this.dgvIzvestaj.Name = "dgvIzvestaj";
            this.dgvIzvestaj.ReadOnly = true;
            this.dgvIzvestaj.RowHeadersVisible = false;
            this.dgvIzvestaj.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIzvestaj.Size = new System.Drawing.Size(1024, 550);
            this.dgvIzvestaj.TabIndex = 1;
            // 
            // pnlZbir
            // 
            this.pnlZbir.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlZbir.Controls.Add(this.lblZbir);
            this.pnlZbir.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlZbir.Location = new System.Drawing.Point(0, 616);
            this.pnlZbir.Name = "pnlZbir";
            this.pnlZbir.Size = new System.Drawing.Size(1024, 44);
            this.pnlZbir.TabIndex = 2;
            // 
            // lblZbir
            // 
            this.lblZbir.AutoSize = true;
            this.lblZbir.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblZbir.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblZbir.Location = new System.Drawing.Point(16, 12);
            this.lblZbir.Name = "lblZbir";
            this.lblZbir.Size = new System.Drawing.Size(260, 21);
            this.lblZbir.TabIndex = 0;
            this.lblZbir.Text = "Ukupno redova: 0";
            // 
            // FrmIzvestaji
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1024, 660);
            this.Controls.Add(this.dgvIzvestaj);
            this.Controls.Add(this.pnlZbir);
            this.Controls.Add(this.pnlFilteri);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FrmIzvestaji";
            this.Text = "Izveštaji";
            this.Load += new System.EventHandler(this.FrmIzvestaji_Load);
            this.pnlFilteri.ResumeLayout(false);
            this.pnlFilteri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIzvestaj)).EndInit();
            this.pnlZbir.ResumeLayout(false);
            this.pnlZbir.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlFilteri;
        private System.Windows.Forms.Label lblIzvestaj;
        private System.Windows.Forms.ComboBox cmbTipIzvestaja;
        private System.Windows.Forms.Label lblOd;
        private System.Windows.Forms.DateTimePicker dtpOd;
        private System.Windows.Forms.Label lblDo;
        private System.Windows.Forms.DateTimePicker dtpDo;
        private System.Windows.Forms.Button btnPrikazi;
        private System.Windows.Forms.Button btnStampaj;
        private System.Windows.Forms.Button btnIzveziCsv;
        private System.Windows.Forms.DataGridView dgvIzvestaj;
        private System.Windows.Forms.Panel pnlZbir;
        private System.Windows.Forms.Label lblZbir;
    }
}