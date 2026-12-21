namespace PISVezba.Forms
{
    partial class FrmMain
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
            this.pnlMeni = new System.Windows.Forms.Panel();
            this.btnOdjava = new System.Windows.Forms.Button();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlGore = new System.Windows.Forms.Panel();
            this.lblKorisnik = new System.Windows.Forms.Label();
            this.lblNaslovStrane = new System.Windows.Forms.Label();
            this.pnlSadrzaj = new System.Windows.Forms.Panel();
            this.lblUputstvo = new System.Windows.Forms.Label();
            this.lblDobrodosli = new System.Windows.Forms.Label();
            this.pnlMeni.SuspendLayout();
            this.pnlGore.SuspendLayout();
            this.pnlSadrzaj.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMeni
            // 
            this.pnlMeni.BackColor = System.Drawing.Color.MidnightBlue;
            this.pnlMeni.Controls.Add(this.btnOdjava);
            this.pnlMeni.Controls.Add(this.lblLogo);
            this.pnlMeni.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMeni.Location = new System.Drawing.Point(0, 0);
            this.pnlMeni.Name = "pnlMeni";
            this.pnlMeni.Size = new System.Drawing.Size(220, 723);
            this.pnlMeni.TabIndex = 0;
            // 
            // btnOdjava
            // 
            this.btnOdjava.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnOdjava.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOdjava.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnOdjava.FlatAppearance.BorderSize = 0;
            this.btnOdjava.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btnOdjava.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdjava.ForeColor = System.Drawing.Color.Goldenrod;
            this.btnOdjava.Location = new System.Drawing.Point(0, 673);
            this.btnOdjava.Name = "btnOdjava";
            this.btnOdjava.Size = new System.Drawing.Size(220, 50);
            this.btnOdjava.TabIndex = 5;
            this.btnOdjava.Text = "Odjava";
            this.btnOdjava.UseVisualStyleBackColor = false;
            this.btnOdjava.Click += new System.EventHandler(this.btnOdjava_Click);
            // 
            // lblLogo
            // 
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(0, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(220, 80);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "Hotelski smeštaj";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlGore
            // 
            this.pnlGore.BackColor = System.Drawing.Color.White;
            this.pnlGore.Controls.Add(this.lblKorisnik);
            this.pnlGore.Controls.Add(this.lblNaslovStrane);
            this.pnlGore.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGore.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlGore.Location = new System.Drawing.Point(220, 0);
            this.pnlGore.Name = "pnlGore";
            this.pnlGore.Padding = new System.Windows.Forms.Padding(0, 0, 20, 0);
            this.pnlGore.Size = new System.Drawing.Size(772, 60);
            this.pnlGore.TabIndex = 1;
            // 
            // lblKorisnik
            // 
            this.lblKorisnik.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKorisnik.AutoSize = true;
            this.lblKorisnik.ForeColor = System.Drawing.Color.DimGray;
            this.lblKorisnik.Location = new System.Drawing.Point(450, 18);
            this.lblKorisnik.Name = "lblKorisnik";
            this.lblKorisnik.Size = new System.Drawing.Size(290, 23);
            this.lblKorisnik.TabIndex = 1;
            this.lblKorisnik.Text = "Prijavljeni korisnik: -";
            this.lblKorisnik.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblNaslovStrane
            // 
            this.lblNaslovStrane.AutoSize = true;
            this.lblNaslovStrane.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNaslovStrane.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblNaslovStrane.Location = new System.Drawing.Point(20, 14);
            this.lblNaslovStrane.Name = "lblNaslovStrane";
            this.lblNaslovStrane.Size = new System.Drawing.Size(115, 38);
            this.lblNaslovStrane.TabIndex = 0;
            this.lblNaslovStrane.Text = "Početna";
            this.lblNaslovStrane.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pnlSadrzaj
            // 
            this.pnlSadrzaj.Controls.Add(this.lblUputstvo);
            this.pnlSadrzaj.Controls.Add(this.lblDobrodosli);
            this.pnlSadrzaj.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSadrzaj.Location = new System.Drawing.Point(220, 60);
            this.pnlSadrzaj.Name = "pnlSadrzaj";
            this.pnlSadrzaj.Size = new System.Drawing.Size(772, 663);
            this.pnlSadrzaj.TabIndex = 2;
            // 
            // lblUputstvo
            // 
            this.lblUputstvo.AutoSize = true;
            this.lblUputstvo.ForeColor = System.Drawing.Color.DimGray;
            this.lblUputstvo.Location = new System.Drawing.Point(32, 80);
            this.lblUputstvo.Name = "lblUputstvo";
            this.lblUputstvo.Size = new System.Drawing.Size(308, 23);
            this.lblUputstvo.TabIndex = 1;
            this.lblUputstvo.Text = "Izaberite opciju iz menija sa leve strane";
            // 
            // lblDobrodosli
            // 
            this.lblDobrodosli.AutoSize = true;
            this.lblDobrodosli.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDobrodosli.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDobrodosli.Location = new System.Drawing.Point(30, 30);
            this.lblDobrodosli.Name = "lblDobrodosli";
            this.lblDobrodosli.Size = new System.Drawing.Size(166, 41);
            this.lblDobrodosli.TabIndex = 0;
            this.lblDobrodosli.Text = "Dobrodošli";
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(992, 723);
            this.Controls.Add(this.pnlSadrzaj);
            this.Controls.Add(this.pnlGore);
            this.Controls.Add(this.pnlMeni);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MinimumSize = new System.Drawing.Size(1010, 770);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hotelski smeštaj";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmMain_FormClosed);
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.pnlMeni.ResumeLayout(false);
            this.pnlGore.ResumeLayout(false);
            this.pnlGore.PerformLayout();
            this.pnlSadrzaj.ResumeLayout(false);
            this.pnlSadrzaj.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMeni;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Panel pnlGore;
        private System.Windows.Forms.Button btnOdjava;
        private System.Windows.Forms.Label lblKorisnik;
        private System.Windows.Forms.Label lblNaslovStrane;
        private System.Windows.Forms.Panel pnlSadrzaj;
        private System.Windows.Forms.Label lblUputstvo;
        private System.Windows.Forms.Label lblDobrodosli;
    }
}