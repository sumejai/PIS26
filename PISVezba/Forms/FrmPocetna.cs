using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using PISVezba.Data;

namespace PISVezba.Forms
{
    public partial class FrmPocetna : Form
    {
        private readonly Action _otvoriKalendar;
        private Image _heroSlika;
        private Image _donjaSlika;

        private Panel _pnlGlavni;
        private Panel _pnlHero;
        private Panel _pnlLevo;
        private Panel _pnlDesno;
        private FlowLayoutPanel _flpPogodnosti;

        private int _ukupnoSoba;
        private int _aktivneRezervacije;
        private int _dolasciDanas;
        private decimal _prosecnaCena;

        public FrmPocetna(Action otvoriKalendar = null)
        {
            _otvoriKalendar = otvoriKalendar;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(244, 246, 250);

            UcitajSlike();
            IzgradiLayout();
            Load += FrmPocetna_Load;
            FormClosed += FrmPocetna_FormClosed;
        }

        private void FrmPocetna_FormClosed(object sender, FormClosedEventArgs e)
        {
            _heroSlika?.Dispose();
            _donjaSlika?.Dispose();
        }

        private void UcitajSlike()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _heroSlika = BezbednoUcitajSliku(Path.Combine(baseDir, "Assets", "hotel-hero.jpg"));
            _donjaSlika = BezbednoUcitajSliku(Path.Combine(baseDir, "Assets", "hotel-side.jpg"));
        }

        private static Image BezbednoUcitajSliku(string putanja)
        {
            try
            {
                if (!File.Exists(putanja))
                    return null;

                // Kopiramo u MemoryStream da ne zaključavamo fajl na disku
                byte[] bajtovi = File.ReadAllBytes(putanja);
                using (var ms = new MemoryStream(bajtovi))
                using (var temp = Image.FromStream(ms))
                {
                    return new Bitmap(temp);
                }
            }
            catch
            {
                return null;
            }
        }

        private void FrmPocetna_Load(object sender, EventArgs e)
        {
            UcitajStatistiku();
            OsveziDesniPanel();
            PrilagodiPogodnosti();
        }

        private void IzgradiLayout()
        {
            _pnlGlavni = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(24),
                BackColor = Color.FromArgb(244, 246, 250)
            };
            Controls.Add(_pnlGlavni);

            // 1. Hero kartica
            _pnlHero = new Panel
            {
                Height = 225,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(20, 34, 68)
            };
            _pnlHero.Paint += PnlHero_Paint;

            // 2. Kontejner ispod hero-a
            var pnlSadrzaj = new Panel
            {
                Dock = DockStyle.Top,
                Height = 470,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 18, 0, 0)
            };

            _pnlDesno = new Panel
            {
                Dock = DockStyle.Right,
                Width = 340,
                BackColor = Color.White,
                Padding = new Padding(20)
            };
            _pnlDesno.Paint += KarticaOkvir_Paint;

            var razmak = new Panel
            {
                Dock = DockStyle.Right,
                Width = 18,
                BackColor = Color.Transparent
            };

            _pnlLevo = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(24)
            };
            _pnlLevo.Paint += KarticaOkvir_Paint;

            pnlSadrzaj.Controls.Add(_pnlLevo);
            pnlSadrzaj.Controls.Add(razmak);
            pnlSadrzaj.Controls.Add(_pnlDesno);

            // Redosled dodavanja zbog DockStyle.Top
            _pnlGlavni.Controls.Add(pnlSadrzaj);
            _pnlGlavni.Controls.Add(_pnlHero);

            PopuniLeviPanel();
        }

        private void PnlHero_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = _pnlHero.ClientRectangle;

            if (_heroSlika != null)
            {
                CrtajSlikuCover(g, _heroSlika, rect);
                using (var overlay = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(210, 14, 24, 52),
                    Color.FromArgb(85, 14, 24, 52),
                    LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(overlay, rect);
                }
            }
            else
            {
                using (var grad = new LinearGradientBrush(
                    rect,
                    Color.MidnightBlue,
                    Color.FromArgb(44, 82, 130),
                    LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(grad, rect);
                }
            }

            using (var fNaslov = new Font("Segoe UI", 24F, FontStyle.Bold))
            using (var fPod = new Font("Segoe UI", 10.5F))
            using (var fMeta = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            {
                g.DrawString("Hotelski smeštaj", fNaslov, Brushes.White, 28, 72);
                g.DrawString("Novi Pazar  •  Recepcija i pregled raspoloživosti", fPod, Brushes.Gainsboro, 30, 120);
                g.DrawString($"Uloga: {(Sesija.JeAdmin ? "Administrator" : "Osoblje")}", fMeta, Brushes.Gold, 30, 156);
            }
        }

        private static void CrtajSlikuCover(Graphics g, Image img, Rectangle rect)
        {
            if (img == null || rect.Width <= 0 || rect.Height <= 0) return;

            float scale = Math.Max((float)rect.Width / img.Width, (float)rect.Height / img.Height);
            int w = (int)Math.Ceiling(img.Width * scale);
            int h = (int)Math.Ceiling(img.Height * scale);
            int x = rect.X + (rect.Width - w) / 2;
            int y = rect.Y + (rect.Height - h) / 2;

            g.DrawImage(img, new Rectangle(x, y, w, h));
        }

        private void KarticaOkvir_Paint(object sender, PaintEventArgs e)
        {
            Panel p = (Panel)sender;
            using (var pen = new Pen(Color.FromArgb(224, 229, 238), 1))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            }
        }

        private void PopuniLeviPanel()
        {
            var lblPregled = new Label
            {
                Text = "Pregled objekta",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.MidnightBlue,
                Dock = DockStyle.Top,
                Height = 36
            };

            var lblOpis = new Label
            {
                Text = "Savremeni hotelski sistem za praćenje soba, gostiju i zauzetosti. " +
                       "Sva zakazivanja i promene termina obavljaju se direktno kroz interaktivni kalendar, " +
                       "dok je uvid u osetljive detalje rezervacija prilagođen korisničkoj ulozi.",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(71, 85, 105),
                Dock = DockStyle.Top,
                Height = 104
            };

            var lblPogodnosti = new Label
            {
                Text = "Šta objekat nudi",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.MidnightBlue,
                Dock = DockStyle.Top,
                Height = 38,
                Padding = new Padding(0, 8, 0, 0)
            };

            _flpPogodnosti = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = true,
                AutoScroll = true,
                Padding = new Padding(0, 6, 0, 0)
            };
            _flpPogodnosti.Resize += (s, e) => PrilagodiPogodnosti();

            string[] pogodnosti =
            {
                "Besplatan Wi-Fi",
                "Recepcija 24/7",
                "Parking za goste",
                "Klimatizovane sobe",
                "Smart TV",
                "Doručak na upit"
            };

            foreach (string item in pogodnosti)
            {
                var chip = new Label
                {
                    Text = "✓  " + item,
                    AutoSize = false,
                    Size = new Size(220, 44),
                    Margin = new Padding(0, 0, 12, 12),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(12, 0, 12, 0),
                    BackColor = Color.FromArgb(248, 250, 252),
                    ForeColor = Color.FromArgb(30, 41, 59),
                    Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
                };
                chip.Paint += (s, e) =>
                {
                    Label l = (Label)s;
                    using (var pen = new Pen(Color.FromArgb(203, 213, 225)))
                        e.Graphics.DrawRectangle(pen, 0, 0, l.Width - 1, l.Height - 1);
                };
                _flpPogodnosti.Controls.Add(chip);
            }

            _pnlLevo.Controls.Add(_flpPogodnosti);
            _pnlLevo.Controls.Add(lblPogodnosti);
            _pnlLevo.Controls.Add(lblOpis);
            _pnlLevo.Controls.Add(lblPregled);
        }

        private void PrilagodiPogodnosti()
        {
            if (_flpPogodnosti == null) return;

            int dostupnaSirina = _flpPogodnosti.ClientSize.Width;
            int kolone = dostupnaSirina >= 430 ? 2 : 1;
            int razmak = kolone == 2 ? 12 : 0;
            int sirinaChip = Math.Max(180, (dostupnaSirina - razmak) / kolone);

            foreach (Control c in _flpPogodnosti.Controls)
            {
                c.Width = sirinaChip;
            }
        }

        private void OsveziDesniPanel()
        {
            _pnlDesno.Controls.Clear();

            var lblCena = new Label
            {
                Text = _prosecnaCena > 0 ? $"{_prosecnaCena:N0} / noć" : "Pregled dana",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.MidnightBlue,
                Dock = DockStyle.Top,
                Height = 36
            };

            var lblMeta = new Label
            {
                Text = $"Sobe: {_ukupnoSoba}   •   Aktivne: {_aktivneRezervacije}   •   Dolasci danas: {_dolasciDanas}",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.DimGray,
                Dock = DockStyle.Top,
                Height = 38
            };

            var btnKalendar = new Button
            {
                Text = "Otvori kalendar",
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = Color.MidnightBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnKalendar.FlatAppearance.BorderSize = 0;
            btnKalendar.Click += (s, e) => _otvoriKalendar?.Invoke();

            var lblNapomena = new Label
            {
                Text = "Zakazivanje i upravljanje terminima su dostupni u kalendaru.",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.SlateGray,
                Dock = DockStyle.Top,
                Height = 52,
                Padding = new Padding(0, 8, 0, 0)
            };

            var pnlSlika = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(241, 245, 249),
                Margin = new Padding(0, 8, 0, 0)
            };
            pnlSlika.Paint += (s, e) =>
            {
                Panel p = (Panel)s;
                if (_donjaSlika != null)
                {
                    CrtajSlikuCover(e.Graphics, _donjaSlika, p.ClientRectangle);
                }
                else
                {
                    using (var pen = new Pen(Color.FromArgb(203, 213, 225)))
                        e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);

                    string info = $"Datum: {DateTime.Today:dd.MM.yyyy}\nKorisnik: {Sesija.KorisnickoIme}";
                    using (var f = new Font("Segoe UI", 9.5F))
                    using (var br = new SolidBrush(Color.FromArgb(71, 85, 105)))
                    {
                        e.Graphics.DrawString(info, f, br, new RectangleF(14, 14, p.Width - 28, p.Height - 28));
                    }
                }
            };

            _pnlDesno.Controls.Add(pnlSlika);
            _pnlDesno.Controls.Add(lblNapomena);
            _pnlDesno.Controls.Add(btnKalendar);
            _pnlDesno.Controls.Add(lblMeta);
            _pnlDesno.Controls.Add(lblCena);
        }

        private void UcitajStatistiku()
        {
            try
            {
                using (var conn = Konekcija.GetConnection())
                {
                    conn.Open();

                    using (var cmd = new MySqlCommand("SELECT COUNT(*), COALESCE(AVG(cena_po_noci), 0) FROM soba", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            _ukupnoSoba = Convert.ToInt32(r[0]);
                            _prosecnaCena = Convert.ToDecimal(r[1]);
                        }
                    }

                    using (var cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM rezervacija WHERE LOWER(status_rezervacije) <> 'otkazana' AND datum_do >= CURDATE()", conn))
                    {
                        _aktivneRezervacije = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    using (var cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM rezervacija WHERE LOWER(status_rezervacije) <> 'otkazana' AND DATE(datum_od) = CURDATE()", conn))
                    {
                        _dolasciDanas = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch
            {
                // Ako baza nije dostupna, forma i dalje radi
            }
        }
    }
}