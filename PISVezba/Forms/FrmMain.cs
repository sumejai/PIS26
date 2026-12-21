using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PISVezba.Forms
{
    public partial class FrmMain : Form
    {
        private bool _odjava = false;
        private List<Control> _pocetneKontrole;

        private class StavkaMenija
        {
            public string Naziv;
            public bool SamoAdmin;
            public Action Otvori;
        }

        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            _pocetneKontrole = pnlSadrzaj.Controls.Cast<Control>().ToList();

            string rolaPrikaz = string.IsNullOrWhiteSpace(Sesija.Rola) ? "nepoznato" : Sesija.Rola;
            lblKorisnik.Text = "Prijavljeni korisnik: " + Sesija.KorisnickoIme + " (" + rolaPrikaz + ")";
            lblDobrodosli.Text = "Dobrodošli, " + Sesija.KorisnickoIme;

            IzgradiMeni();
        }

        private void IzgradiMeni()
        {
            List<Control> staraDugmad = pnlMeni.Controls
                .Cast<Control>()
                .Where(c => c is Button b && b != btnOdjava && b.Name.StartsWith("btnMeni"))
                .ToList();

            foreach (Control c in staraDugmad)
            {
                pnlMeni.Controls.Remove(c);
                c.Dispose();
            }

            List<StavkaMenija> stavke = new List<StavkaMenija>
            {
                new StavkaMenija { Naziv = "Početna",           Otvori = PrikaziPocetnu },
                new StavkaMenija { Naziv = "Rezervacije",       Otvori = () => OtvoriFormu(new FrmRezervacije()) },
                new StavkaMenija { Naziv = "Kalendar",          Otvori = () => OtvoriFormu(new FrmKalendar()) },
                new StavkaMenija { Naziv = "Gosti",             Otvori = () => OtvoriFormu(new FrmGosti()) },
                new StavkaMenija { Naziv = "Sobe i cene",       SamoAdmin = true, Otvori = () => OtvoriFormu(new FrmSobe()) },
                new StavkaMenija { Naziv = "Nalozi zaposlenih", SamoAdmin = true, Otvori = () => OtvoriFormu(new FrmKorisnici()) },
            };

            int top = 90;
            Button prvo = null;

            foreach (StavkaMenija s in stavke)
            {
                if (s.SamoAdmin && !Sesija.JeAdmin)
                    continue;

                StavkaMenija stavka = s;

                Button b = new Button();
                b.Name = "btnMeni" + stavka.Naziv.Replace(" ", "");
                b.Text = stavka.Naziv;
                b.Size = new Size(220, 44);
                b.Location = new Point(0, top);
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = Color.SteelBlue;
                b.BackColor = Color.MidnightBlue;
                b.ForeColor = Color.White;
                b.Font = new Font("Segoe UI", 10.5F);
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(20, 0, 0, 0);
                b.Cursor = Cursors.Hand;
                b.UseVisualStyleBackColor = false;

                b.Click += (snd, arg) =>
                {
                    Aktiviraj(b, stavka.Naziv);
                    stavka.Otvori();
                };

                pnlMeni.Controls.Add(b);
                top += 44;

                if (prvo == null)
                    prvo = b;
            }

            if (prvo != null)
            {
                Aktiviraj(prvo, prvo.Text);
                PrikaziPocetnu();
            }
        }

        private void Aktiviraj(Button aktivno, string naslov)
        {
            foreach (Control c in pnlMeni.Controls)
            {
                if (c is Button b && b != btnOdjava)
                    b.BackColor = Color.MidnightBlue;
            }

            if (aktivno != null)
                aktivno.BackColor = Color.SteelBlue;

            lblNaslovStrane.Text = naslov;
        }

        private void OtvoriFormu(Form forma)
        {
            OcistiSadrzaj();
            forma.TopLevel = false;
            forma.FormBorderStyle = FormBorderStyle.None;
            forma.Dock = DockStyle.Fill;
            pnlSadrzaj.Controls.Add(forma);
            forma.Show();
        }

        private void OcistiSadrzaj()
        {
            foreach (Form f in pnlSadrzaj.Controls.OfType<Form>().ToList())
            {
                pnlSadrzaj.Controls.Remove(f);
                f.Dispose();
            }
            pnlSadrzaj.Controls.Clear();
        }

        private void PrikaziPocetnu()
        {
            OcistiSadrzaj();

            if (_pocetneKontrole != null)
            {
                foreach (Control c in _pocetneKontrole)
                {
                    if (!pnlSadrzaj.Controls.Contains(c))
                        pnlSadrzaj.Controls.Add(c);
                }
            }
        }

        private void btnOdjava_Click(object sender, EventArgs e)
        {
            _odjava = true;
            Sesija.KorisnikId = 0;
            Sesija.KorisnickoIme = null;
            Sesija.Rola = null;

            Form login = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f is FrmLogin);
            if (login == null)
                login = new FrmLogin();

            login.Show();
            this.Close();
        }

        private void FrmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!_odjava)
                Application.Exit();
        }
    }
}