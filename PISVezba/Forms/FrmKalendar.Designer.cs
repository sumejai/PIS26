namespace PISVezba.Forms
{
    partial class FrmKalendar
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
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblTip = new System.Windows.Forms.Label();
            this.cmbTip = new System.Windows.Forms.ComboBox();
            this.btnPrethodni = new System.Windows.Forms.Button();
            this.lblMesec = new System.Windows.Forms.Label();
            this.btnSledeci = new System.Windows.Forms.Button();
            this.btnDanas = new System.Windows.Forms.Button();
            this.chkOtkazane = new System.Windows.Forms.CheckBox();
            this.pnlDetalji = new System.Windows.Forms.Panel();
            this.lblDetalji = new System.Windows.Forms.Label();
            this.kalendar = new PISVezba.Forms.KalendarSoba();
            this.pnlFilter.SuspendLayout();
            this.pnlDetalji.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Controls.Add(this.lblTip);
            this.pnlFilter.Controls.Add(this.cmbTip);
            this.pnlFilter.Controls.Add(this.btnPrethodni);
            this.pnlFilter.Controls.Add(this.lblMesec);
            this.pnlFilter.Controls.Add(this.btnSledeci);
            this.pnlFilter.Controls.Add(this.btnDanas);
            this.pnlFilter.Controls.Add(this.chkOtkazane);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(780, 70);
            this.pnlFilter.TabIndex = 0;
            // 
            // lblTip
            // 
            this.lblTip.AutoSize = true;
            this.lblTip.Location = new System.Drawing.Point(20, 8);
            this.lblTip.Name = "lblTip";
            this.lblTip.Size = new System.Drawing.Size(61, 19);
            this.lblTip.TabIndex = 0;
            this.lblTip.Text = "Tip sobe";
            // 
            // cmbTip
            // 
            this.cmbTip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTip.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbTip.FormattingEnabled = true;
            this.cmbTip.Items.AddRange(new object[] {
            "Svi tipovi",
            "Jednokrevetna",
            "Dvokrevetna",
            "Trokrevetna",
            "Apartman",
            "Lux apartman"});
            this.cmbTip.Location = new System.Drawing.Point(20, 30);
            this.cmbTip.Name = "cmbTip";
            this.cmbTip.Size = new System.Drawing.Size(150, 28);
            this.cmbTip.TabIndex = 1;
            // 
            // btnPrethodni
            // 
            this.btnPrethodni.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnPrethodni.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrethodni.FlatAppearance.BorderSize = 0;
            this.btnPrethodni.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btnPrethodni.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrethodni.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnPrethodni.ForeColor = System.Drawing.Color.White;
            this.btnPrethodni.Location = new System.Drawing.Point(200, 26);
            this.btnPrethodni.Name = "btnPrethodni";
            this.btnPrethodni.Size = new System.Drawing.Size(40, 34);
            this.btnPrethodni.TabIndex = 2;
            this.btnPrethodni.Text = "‹";
            this.btnPrethodni.UseVisualStyleBackColor = false;
            // 
            // lblMesec
            // 
            this.lblMesec.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblMesec.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblMesec.Location = new System.Drawing.Point(244, 26);
            this.lblMesec.Name = "lblMesec";
            this.lblMesec.Size = new System.Drawing.Size(180, 34);
            this.lblMesec.TabIndex = 3;
            this.lblMesec.Text = "Mesec";
            this.lblMesec.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSledeci
            // 
            this.btnSledeci.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnSledeci.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSledeci.FlatAppearance.BorderSize = 0;
            this.btnSledeci.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SteelBlue;
            this.btnSledeci.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSledeci.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnSledeci.ForeColor = System.Drawing.Color.White;
            this.btnSledeci.Location = new System.Drawing.Point(428, 26);
            this.btnSledeci.Name = "btnSledeci";
            this.btnSledeci.Size = new System.Drawing.Size(40, 34);
            this.btnSledeci.TabIndex = 4;
            this.btnSledeci.Text = "›";
            this.btnSledeci.UseVisualStyleBackColor = false;
            // 
            // btnDanas
            // 
            this.btnDanas.BackColor = System.Drawing.Color.White;
            this.btnDanas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDanas.FlatAppearance.BorderColor = System.Drawing.Color.MidnightBlue;
            this.btnDanas.FlatAppearance.BorderSize = 1;
            this.btnDanas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gainsboro;
            this.btnDanas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDanas.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnDanas.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnDanas.Location = new System.Drawing.Point(484, 26);
            this.btnDanas.Name = "btnDanas";
            this.btnDanas.Size = new System.Drawing.Size(84, 34);
            this.btnDanas.TabIndex = 5;
            this.btnDanas.Text = "Danas";
            this.btnDanas.UseVisualStyleBackColor = false;
            // 
            // chkOtkazane
            // 
            this.chkOtkazane.AutoSize = true;
            this.chkOtkazane.Location = new System.Drawing.Point(590, 32);
            this.chkOtkazane.Name = "chkOtkazane";
            this.chkOtkazane.Size = new System.Drawing.Size(147, 23);
            this.chkOtkazane.TabIndex = 6;
            this.chkOtkazane.Text = "Prikaži otkazane";
            this.chkOtkazane.UseVisualStyleBackColor = true;
            // 
            // pnlDetalji
            // 
            this.pnlDetalji.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlDetalji.Controls.Add(this.lblDetalji);
            this.pnlDetalji.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDetalji.Location = new System.Drawing.Point(0, 490);
            this.pnlDetalji.Name = "pnlDetalji";
            this.pnlDetalji.Size = new System.Drawing.Size(780, 50);
            this.pnlDetalji.TabIndex = 1;
            // 
            // lblDetalji
            // 
            this.lblDetalji.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDetalji.Location = new System.Drawing.Point(0, 0);
            this.lblDetalji.Name = "lblDetalji";
            this.lblDetalji.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.lblDetalji.Size = new System.Drawing.Size(780, 50);
            this.lblDetalji.TabIndex = 0;
            this.lblDetalji.Text = "Kliknite na rezervaciju za detalje.";
            this.lblDetalji.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // kalendar
            // 
            this.kalendar.BackColor = System.Drawing.Color.White;
            this.kalendar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kalendar.Location = new System.Drawing.Point(0, 70);
            this.kalendar.Name = "kalendar";
            this.kalendar.Size = new System.Drawing.Size(780, 420);
            this.kalendar.TabIndex = 2;
            // 
            // FrmKalendar
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(780, 540);
            this.Controls.Add(this.kalendar);
            this.Controls.Add(this.pnlDetalji);
            this.Controls.Add(this.pnlFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmKalendar";
            this.Text = "Kalendar";
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlDetalji.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblTip;
        private System.Windows.Forms.ComboBox cmbTip;
        private System.Windows.Forms.Button btnPrethodni;
        private System.Windows.Forms.Label lblMesec;
        private System.Windows.Forms.Button btnSledeci;
        private System.Windows.Forms.Button btnDanas;
        private System.Windows.Forms.CheckBox chkOtkazane;
        private System.Windows.Forms.Panel pnlDetalji;
        private System.Windows.Forms.Label lblDetalji;
        private KalendarSoba kalendar;
    }
}