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
            this.btnSledeci = new System.Windows.Forms.Button();
            this.lblMesec = new System.Windows.Forms.Label();
            this.btnPrethodni = new System.Windows.Forms.Button();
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
            this.pnlGornji.Controls.Add(this.btnSledeci);
            this.pnlGornji.Controls.Add(this.lblMesec);
            this.pnlGornji.Controls.Add(this.btnPrethodni);
            this.pnlGornji.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGornji.Location = new System.Drawing.Point(0, 0);
            this.pnlGornji.Name = "pnlGornji";
            this.pnlGornji.Size = new System.Drawing.Size(1024, 52);
            this.pnlGornji.TabIndex = 0;
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.ForeColor = System.Drawing.Color.DimGray;
            this.lblInfo.Location = new System.Drawing.Point(440, 17);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(270, 19);
            this.lblInfo.TabIndex = 5;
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
            this.btnOsvezi.TabIndex = 4;
            this.btnOsvezi.Text = "Osveži";
            this.btnOsvezi.UseVisualStyleBackColor = false;
            this.btnOsvezi.Click += new System.EventHandler(this.btnOsvezi_Click);
            // 
            // btnDanas
            // 
            this.btnDanas.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btnDanas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDanas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDanas.Location = new System.Drawing.Point(346, 10);
            this.btnDanas.Name = "btnDanas";
            this.btnDanas.Size = new System.Drawing.Size(78, 32);
            this.btnDanas.TabIndex = 3;
            this.btnDanas.Text = "Danas";
            this.btnDanas.Click += new System.EventHandler(this.btnDanas_Click);
            // 
            // btnSledeci
            // 
            this.btnSledeci.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSledeci.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSledeci.FlatAppearance.BorderSize = 0;
            this.btnSledeci.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSledeci.ForeColor = System.Drawing.Color.White;
            this.btnSledeci.Location = new System.Drawing.Point(296, 10);
            this.btnSledeci.Name = "btnSledeci";
            this.btnSledeci.Size = new System.Drawing.Size(42, 32);
            this.btnSledeci.TabIndex = 2;
            this.btnSledeci.Text = ">";
            this.btnSledeci.UseVisualStyleBackColor = false;
            this.btnSledeci.Click += new System.EventHandler(this.btnSledeci_Click);
            // 
            // lblMesec
            // 
            this.lblMesec.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblMesec.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblMesec.Location = new System.Drawing.Point(64, 10);
            this.lblMesec.Name = "lblMesec";
            this.lblMesec.Size = new System.Drawing.Size(226, 32);
            this.lblMesec.TabIndex = 1;
            this.lblMesec.Text = "Decembar 2026";
            this.lblMesec.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPrethodni
            // 
            this.btnPrethodni.BackColor = System.Drawing.Color.SteelBlue;
            this.btnPrethodni.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrethodni.FlatAppearance.BorderSize = 0;
            this.btnPrethodni.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrethodni.ForeColor = System.Drawing.Color.White;
            this.btnPrethodni.Location = new System.Drawing.Point(16, 10);
            this.btnPrethodni.Name = "btnPrethodni";
            this.btnPrethodni.Size = new System.Drawing.Size(42, 32);
            this.btnPrethodni.TabIndex = 0;
            this.btnPrethodni.Text = "<";
            this.btnPrethodni.UseVisualStyleBackColor = false;
            this.btnPrethodni.Click += new System.EventHandler(this.btnPrethodni_Click);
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
        private System.Windows.Forms.Button btnSledeci;
        private System.Windows.Forms.Label lblMesec;
        private System.Windows.Forms.Button btnPrethodni;
        private System.Windows.Forms.Label lblInfo;
        private KalendarSoba kalendarSoba;
    }
}