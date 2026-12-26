namespace PISVezba.Forms
{
    partial class FrmKalendar
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlGornji = new System.Windows.Forms.Panel();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnOsvezi = new System.Windows.Forms.Button();
            this.btnDanas = new System.Windows.Forms.Button();
            this.btnMesecNapred = new System.Windows.Forms.Button();
            this.btnSledeci = new System.Windows.Forms.Button();
            this.lblMesec = new System.Windows.Forms.Label();
            this.btnPrethodni = new System.Windows.Forms.Button();
            this.btnMesecNazad = new System.Windows.Forms.Button();
            this.kalendarSoba = new PISVezba.Forms.KalendarSoba();
            this.pnlGornji.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlGornji
            // 
            this.pnlGornji.BackColor = System.Drawing.Color.White;
            this.pnlGornji.Controls.Add(this.lblInfo);
            this.pnlGornji.Controls.Add(this.btnOsvezi);
            this.pnlGornji.Controls.Add(this.btnDanas);
            this.pnlGornji.Controls.Add(this.btnMesecNapred);
            this.pnlGornji.Controls.Add(this.btnSledeci);
            this.pnlGornji.Controls.Add(this.lblMesec);
            this.pnlGornji.Controls.Add(this.btnPrethodni);
            this.pnlGornji.Controls.Add(this.btnMesecNazad);
            this.pnlGornji.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGornji.Location = new System.Drawing.Point(0, 0);
            this.pnlGornji.Name = "pnlGornji";
            this.pnlGornji.Size = new System.Drawing.Size(1024, 52);
            this.pnlGornji.TabIndex = 0;
            // 
            // btnMesecNazad
            // 
            this.btnMesecNazad.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnMesecNazad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMesecNazad.FlatAppearance.BorderSize = 0;
            this.btnMesecNazad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMesecNazad.ForeColor = System.Drawing.Color.White;
            this.btnMesecNazad.Location = new System.Drawing.Point(12, 10);
            this.btnMesecNazad.Name = "btnMesecNazad";
            this.btnMesecNazad.Size = new System.Drawing.Size(36, 32);
            this.btnMesecNazad.TabIndex = 0;
            this.btnMesecNazad.Text = "«";
            this.btnMesecNazad.UseVisualStyleBackColor = false;
            this.btnMesecNazad.Click += new System.EventHandler(this.btnMesecNazad_Click);
            // 
            // btnPrethodni
            // 
            this.btnPrethodni.BackColor = System.Drawing.Color.SteelBlue;
            this.btnPrethodni.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrethodni.FlatAppearance.BorderSize = 0;
            this.btnPrethodni.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrethodni.ForeColor = System.Drawing.Color.White;
            this.btnPrethodni.Location = new System.Drawing.Point(52, 10);
            this.btnPrethodni.Name = "btnPrethodni";
            this.btnPrethodni.Size = new System.Drawing.Size(36, 32);
            this.btnPrethodni.TabIndex = 1;
            this.btnPrethodni.Text = "<";
            this.btnPrethodni.UseVisualStyleBackColor = false;
            this.btnPrethodni.Click += new System.EventHandler(this.btnPrethodni_Click);
            // 
            // lblMesec
            // 
            this.lblMesec.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblMesec.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblMesec.Location = new System.Drawing.Point(94, 10);
            this.lblMesec.Name = "lblMesec";
            this.lblMesec.Size = new System.Drawing.Size(270, 32);
            this.lblMesec.TabIndex = 2;
            this.lblMesec.Text = "Decembar 2026";
            this.lblMesec.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSledeci
            // 
            this.btnSledeci.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSledeci.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSledeci.FlatAppearance.BorderSize = 0;
            this.btnSledeci.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSledeci.ForeColor = System.Drawing.Color.White;
            this.btnSledeci.Location = new System.Drawing.Point(370, 10);
            this.btnSledeci.Name = "btnSledeci";
            this.btnSledeci.Size = new System.Drawing.Size(36, 32);
            this.btnSledeci.TabIndex = 3;
            this.btnSledeci.Text = ">";
            this.btnSledeci.UseVisualStyleBackColor = false;
            this.btnSledeci.Click += new System.EventHandler(this.btnSledeci_Click);
            // 
            // btnMesecNapred
            // 
            this.btnMesecNapred.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnMesecNapred.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMesecNapred.FlatAppearance.BorderSize = 0;
            this.btnMesecNapred.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMesecNapred.ForeColor = System.Drawing.Color.White;
            this.btnMesecNapred.Location = new System.Drawing.Point(410, 10);
            this.btnMesecNapred.Name = "btnMesecNapred";
            this.btnMesecNapred.Size = new System.Drawing.Size(36, 32);
            this.btnMesecNapred.TabIndex = 4;
            this.btnMesecNapred.Text = "»";
            this.btnMesecNapred.UseVisualStyleBackColor = false;
            this.btnMesecNapred.Click += new System.EventHandler(this.btnMesecNapred_Click);
            // 
            // btnDanas
            // 
            this.btnDanas.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnDanas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDanas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDanas.Location = new System.Drawing.Point(456, 10);
            this.btnDanas.Name = "btnDanas";
            this.btnDanas.Size = new System.Drawing.Size(74, 32);
            this.btnDanas.TabIndex = 5;
            this.btnDanas.Text = "Danas";
            this.btnDanas.Click += new System.EventHandler(this.btnDanas_Click);
            // 
            // lblInfo
            // 
            this.lblInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.lblInfo.AutoSize = true;
            this.lblInfo.ForeColor = System.Drawing.Color.DimGray;
            this.lblInfo.Location = new System.Drawing.Point(540, 17);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(270, 19);
            this.lblInfo.TabIndex = 6;
            this.lblInfo.Text = "Prevucite prazne dane za novu rezervaciju";
            // 
            // btnOsvezi
            // 
            this.btnOsvezi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOsvezi.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnOsvezi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOsvezi.FlatAppearance.BorderSize = 0;
            this.btnOsvezi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOsvezi.ForeColor = System.Drawing.Color.White;
            this.btnOsvezi.Location = new System.Drawing.Point(916, 10);
            this.btnOsvezi.Name = "btnOsvezi";
            this.btnOsvezi.Size = new System.Drawing.Size(94, 32);
            this.btnOsvezi.TabIndex = 7;
            this.btnOsvezi.Text = "Osveži";
            this.btnOsvezi.UseVisualStyleBackColor = false;
            this.btnOsvezi.Click += new System.EventHandler(this.btnOsvezi_Click);
            // 
            // kalendarSoba
            // 
            this.kalendarSoba.BackColor = System.Drawing.Color.White;
            this.kalendarSoba.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kalendarSoba.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.kalendarSoba.Location = new System.Drawing.Point(0, 52);
            this.kalendarSoba.Name = "kalendarSoba";
            this.kalendarSoba.Size = new System.Drawing.Size(1024, 608);
            this.kalendarSoba.TabIndex = 1;
            // 
            // FrmKalendar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1024, 660);
            this.Controls.Add(this.kalendarSoba);
            this.Controls.Add(this.pnlGornji);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FrmKalendar";
            this.Text = "Kalendar rezervacija";
            this.Load += new System.EventHandler(this.FrmKalendar_Load);
            this.pnlGornji.ResumeLayout(false);
            this.pnlGornji.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlGornji;
        private System.Windows.Forms.Button btnOsvezi;
        private System.Windows.Forms.Button btnDanas;
        private System.Windows.Forms.Button btnMesecNapred;
        private System.Windows.Forms.Button btnSledeci;
        private System.Windows.Forms.Label lblMesec;
        private System.Windows.Forms.Button btnPrethodni;
        private System.Windows.Forms.Button btnMesecNazad;
        private System.Windows.Forms.Label lblInfo;
        private KalendarSoba kalendarSoba;
    }
}