using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace PISVezba.Forms
{
    // Podaci o jednoj sobi (red u kalendaru)
    public class StavkaSobe
    {
        public int Id;
        public string Broj;
        public string Tip;
    }

    // Podaci o jednoj rezervaciji (traka u kalendaru)
    public class StavkaRezervacije
    {
        public int Id;
        public int SobaId;
        public string Gost;
        public DateTime Od;
        public DateTime Do;
        public string Status;
        public decimal Ukupno;
    }

    // Kalendar zauzetosti: sobe su redovi, dani u mesecu su kolone,
    // a rezervacije su obojene trake prema statusu.
    public class KalendarSoba : Control
    {
        private static readonly string[] Meseci =
        {
            "Januar", "Februar", "Mart", "April", "Maj", "Jun",
            "Jul", "Avgust", "Septembar", "Oktobar", "Novembar", "Decembar"
        };

        private const int SirinaBroj = 60;
        private const int SirinaTip = 110;
        private const int VisinaMesec = 26;
        private const int VisinaDani = 26;
        private const int VisinaReda = 40;
        private const int VisinaLegende = 30;

        private List<StavkaSobe> _sobe = new List<StavkaSobe>();
        private List<StavkaRezervacije> _rez = new List<StavkaRezervacije>();
        private readonly Dictionary<int, int> _redSobe = new Dictionary<int, int>();
        private DateTime _pocetak;
        private int _dana;
        private int _izabranId = 0;
        private int _pomeraj = 0;            // vertikalno pomeranje (točkić miša)
        private readonly List<KeyValuePair<Rectangle, StavkaRezervacije>> _trake =
            new List<KeyValuePair<Rectangle, StavkaRezervacije>>();
        private readonly ToolTip _tip = new ToolTip();
        private StavkaRezervacije _poslednjaTraka = null;

        // Javlja formi koja je rezervacija kliknuta (null = klik na prazno mesto)
        public event EventHandler<StavkaRezervacije> RezervacijaIzabrana;

        public KalendarSoba()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);

            _pocetak = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            _dana = DateTime.DaysInMonth(_pocetak.Year, _pocetak.Month);
        }

        // Postavlja podatke i mesec koji se prikazuje
        public void Postavi(List<StavkaSobe> sobe, List<StavkaRezervacije> rezervacije, DateTime mesec)
        {
            _sobe = sobe ?? new List<StavkaSobe>();
            _rez = rezervacije ?? new List<StavkaRezervacije>();
            _pocetak = new DateTime(mesec.Year, mesec.Month, 1);
            _dana = DateTime.DaysInMonth(_pocetak.Year, _pocetak.Month);

            _redSobe.Clear();
            for (int i = 0; i < _sobe.Count; i++)
                _redSobe[_sobe[i].Id] = i;

            _pomeraj = 0;
            if (!_rez.Any(r => r.Id == _izabranId))
                _izabranId = 0;

            Invalidate();
        }

        // ---------- Boje po statusu ----------

        private static string Normalizuj(string status)
        {
            return (status ?? "").Trim().ToLowerInvariant()
                .Replace("č", "c").Replace("ć", "c").Replace("š", "s")
                .Replace("ž", "z").Replace("đ", "dj");
        }

        public static Color BojaStatusa(string status)
        {
            switch (Normalizuj(status))
            {
                case "aktivna":
                case "potvrdjena":
                    return Color.YellowGreen;
                case "prijavljen":
                case "u toku":
                    return Color.DodgerBlue;
                case "placeno":
                    return Color.MediumSeaGreen;
                case "zavrsena":
                    return Color.DarkGray;
                case "otkazana":
                    return Color.MistyRose;
                default:
                    return Color.Goldenrod;
            }
        }

        private static Color BojaTeksta(string status)
        {
            switch (Normalizuj(status))
            {
                case "prijavljen":
                case "u toku":
                case "placeno":
                case "zavrsena":
                    return Color.White;
                case "otkazana":
                    return Color.Firebrick;
                default:
                    return Color.Black;
            }
        }

        private static bool JeOtkazana(string status)
        {
            return Normalizuj(status) == "otkazana";
        }

        // ---------- Crtanje ----------

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.White);
            _trake.Clear();

            int levo = SirinaBroj + SirinaTip;
            int zaglavlje = VisinaMesec + VisinaDani;
            int telo = Math.Max(0, Height - zaglavlje - VisinaLegende);
            float dw = (Width - levo) / (float)_dana;
            if (dw < 1f) return;

            DateTime danas = DateTime.Today;

            using (StringFormat uLevo = new StringFormat())
            using (StringFormat centar = new StringFormat())
            {
                uLevo.LineAlignment = StringAlignment.Center;
                uLevo.Trimming = StringTrimming.EllipsisCharacter;
                uLevo.FormatFlags = StringFormatFlags.NoWrap;
                centar.Alignment = StringAlignment.Center;
                centar.LineAlignment = StringAlignment.Center;

                // ----- Telo kalendara (sa isecanjem da ne pređe preko zaglavlja i legende) -----
                g.SetClip(new Rectangle(0, zaglavlje, Width, telo));

                // Pozadina kolona: vikend i današnji dan
                for (int d = 0; d < _dana; d++)
                {
                    DateTime datum = _pocetak.AddDays(d);
                    bool vikend = datum.DayOfWeek == DayOfWeek.Saturday || datum.DayOfWeek == DayOfWeek.Sunday;
                    bool jeDanas = datum.Date == danas;
                    if (!vikend && !jeDanas) continue;

                    int x = levo + (int)Math.Round(d * dw);
                    int w = (int)Math.Round((d + 1) * dw) - (int)Math.Round(d * dw);
                    Color boja = jeDanas ? Color.FromArgb(220, 240, 255) : Color.FromArgb(255, 250, 225);
                    using (SolidBrush cetka = new SolidBrush(boja))
                        g.FillRectangle(cetka, x, zaglavlje, w, telo);
                }

                // Linije mreže
                using (Pen linija = new Pen(Color.Gainsboro))
                {
                    for (int i = 0; i <= _sobe.Count; i++)
                    {
                        int y = zaglavlje + i * VisinaReda - _pomeraj;
                        g.DrawLine(linija, 0, y, Width, y);
                    }
                    for (int d = 0; d <= _dana; d++)
                    {
                        int x = levo + (int)Math.Round(d * dw);
                        g.DrawLine(linija, x, zaglavlje, x, zaglavlje + telo);
                    }
                }

                // Leve kolone: broj i tip sobe
                using (Font podebljan = new Font(Font, FontStyle.Bold))
                using (SolidBrush siva = new SolidBrush(Color.DimGray))
                using (SolidBrush alternativa = new SolidBrush(Color.WhiteSmoke))
                using (Pen razdvajanje = new Pen(Color.Silver))
                {
                    for (int i = 0; i < _sobe.Count; i++)
                    {
                        int y = zaglavlje + i * VisinaReda - _pomeraj;
                        if (y + VisinaReda < zaglavlje || y > zaglavlje + telo) continue;

                        if (i % 2 == 0)
                            g.FillRectangle(Brushes.White, 0, y + 1, levo, VisinaReda - 1);
                        else
                            g.FillRectangle(alternativa, 0, y + 1, levo, VisinaReda - 1);

                        g.DrawString(_sobe[i].Broj, podebljan, Brushes.Black,
                            new RectangleF(12, y, SirinaBroj - 12, VisinaReda), uLevo);
                        g.DrawString(_sobe[i].Tip, Font, siva,
                            new RectangleF(SirinaBroj + 4, y, SirinaTip - 6, VisinaReda), uLevo);
                    }
                    g.DrawLine(razdvajanje, SirinaBroj, zaglavlje, SirinaBroj, zaglavlje + telo);
                    g.DrawLine(razdvajanje, levo, zaglavlje, levo, zaglavlje + telo);
                }

                // Trake rezervacija: prvo otkazane, pa ostale preko njih
                for (int prolaz = 0; prolaz < 2; prolaz++)
                {
                    foreach (StavkaRezervacije r in _rez)
                    {
                        bool otkazana = JeOtkazana(r.Status);
                        if ((prolaz == 0) != otkazana) continue;

                        int red;
                        if (!_redSobe.TryGetValue(r.SobaId, out red)) continue;

                        int pocetakDan = Math.Max(0, (r.Od.Date - _pocetak).Days);
                        int krajDan = Math.Min(_dana, (r.Do.Date - _pocetak).Days);
                        if (krajDan <= pocetakDan) continue;

                        int y = zaglavlje + red * VisinaReda - _pomeraj;
                        if (y + VisinaReda < zaglavlje || y > zaglavlje + telo) continue;

                        int x1 = levo + (int)Math.Round(pocetakDan * dw);
                        int x2 = levo + (int)Math.Round(krajDan * dw);
                        Rectangle rc = new Rectangle(x1 + 1, y + 5, Math.Max(4, x2 - x1 - 2), VisinaReda - 10);

                        NacrtajTraku(g, rc, r, r.Id == _izabranId);
                        _trake.Add(new KeyValuePair<Rectangle, StavkaRezervacije>(rc, r));
                    }
                }

                g.ResetClip();

                // ----- Zaglavlje -----
                using (SolidBrush plava = new SolidBrush(Color.MidnightBlue))
                    g.FillRectangle(plava, 0, 0, Width, zaglavlje);

                using (Font naslovFont = new Font("Segoe UI Semibold", 10F))
                using (Font danFont = new Font("Segoe UI", 8F))
                using (Font kolonaFont = new Font("Segoe UI Semibold", 9F))
                using (SolidBrush vikendPozadina = new SolidBrush(Color.SteelBlue))
                using (SolidBrush danasPozadina = new SolidBrush(Color.Goldenrod))
                using (Pen belaLinija = new Pen(Color.FromArgb(70, 255, 255, 255)))
                {
                    string naslov = Meseci[_pocetak.Month - 1] + " " + _pocetak.Year;
                    g.DrawString(naslov, naslovFont, Brushes.White,
                        new RectangleF(levo, 0, Width - levo, VisinaMesec), centar);
                    g.DrawString("Soba", kolonaFont, Brushes.White,
                        new RectangleF(0, 0, SirinaBroj, zaglavlje), centar);
                    g.DrawString("Tip sobe", kolonaFont, Brushes.White,
                        new RectangleF(SirinaBroj, 0, SirinaTip, zaglavlje), centar);

                    for (int d = 0; d < _dana; d++)
                    {
                        DateTime datum = _pocetak.AddDays(d);
                        int x = levo + (int)Math.Round(d * dw);
                        int w = (int)Math.Round((d + 1) * dw) - (int)Math.Round(d * dw);
                        Rectangle celija = new Rectangle(x, VisinaMesec, w, VisinaDani);

                        bool jeDanas = datum.Date == danas;
                        bool vikend = datum.DayOfWeek == DayOfWeek.Saturday || datum.DayOfWeek == DayOfWeek.Sunday;

                        if (jeDanas)
                            g.FillRectangle(danasPozadina, celija);
                        else if (vikend)
                            g.FillRectangle(vikendPozadina, celija);

                        g.DrawString(datum.Day.ToString("00"), danFont,
                            jeDanas ? Brushes.Black : Brushes.White, celija, centar);
                        g.DrawLine(belaLinija, x, VisinaMesec, x, zaglavlje);
                    }
                    g.DrawLine(belaLinija, levo, VisinaMesec, Width, VisinaMesec);
                }

                // ----- Legenda -----
                int ly = Height - VisinaLegende;
                using (SolidBrush pozadinaLegende = new SolidBrush(Color.WhiteSmoke))
                    g.FillRectangle(pozadinaLegende, 0, ly, Width, VisinaLegende);
                g.DrawLine(Pens.Gainsboro, 0, ly, Width, ly);

                string[] nazivi = { "Aktivna", "Prijavljen", "Plaćeno", "Završena", "Otkazana" };
                int lx = 12;
                foreach (string naziv in nazivi)
                {
                    using (SolidBrush kvadrat = new SolidBrush(BojaStatusa(naziv)))
                        g.FillRectangle(kvadrat, lx, ly + 9, 12, 12);
                    g.DrawRectangle(Pens.Gray, lx, ly + 9, 12, 12);

                    SizeF velicina = g.MeasureString(naziv, Font);
                    g.DrawString(naziv, Font, Brushes.Black, lx + 18, ly + 7);
                    lx += 18 + (int)velicina.Width + 16;
                }
            }
        }

        private void NacrtajTraku(Graphics g, Rectangle rc, StavkaRezervacije r, bool izabrana)
        {
            Color boja = BojaStatusa(r.Status);
            Color tekst = BojaTeksta(r.Status);

            using (GraphicsPath putanja = Zaobljen(rc, 4))
            using (SolidBrush ispuna = new SolidBrush(boja))
            using (Pen ivica = new Pen(izabrana ? Color.MidnightBlue : ControlPaint.Dark(boja, 0.1f),
                                       izabrana ? 2.5f : 1f))
            {
                if (JeOtkazana(r.Status) && !izabrana)
                {
                    ivica.Color = Color.Firebrick;
                    ivica.DashStyle = DashStyle.Dash;
                }
                g.FillPath(ispuna, putanja);
                g.DrawPath(ivica, putanja);
            }

            Rectangle t = new Rectangle(rc.X + 4, rc.Y + 1, rc.Width - 8, rc.Height - 2);
            if (t.Width < 10) return;

            using (Font mali = new Font("Segoe UI", 8F))
            using (SolidBrush cetka = new SolidBrush(tekst))
            using (StringFormat sf = new StringFormat())
            {
                sf.Trimming = StringTrimming.EllipsisCharacter;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(r.Gost, mali, cetka, new RectangleF(t.X, t.Y, t.Width, 14), sf);
                g.DrawString(r.Status, mali, cetka, new RectangleF(t.X, t.Y + 13, t.Width, 14), sf);
            }
        }

        private static GraphicsPath Zaobljen(Rectangle r, int radijus)
        {
            GraphicsPath p = new GraphicsPath();
            int d = radijus * 2;
            if (r.Width <= d + 2 || r.Height <= d + 2)
            {
                p.AddRectangle(r);
                return p;
            }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        // ---------- Miš ----------

        private StavkaRezervacije TrakaNaTacki(Point tacka)
        {
            for (int i = _trake.Count - 1; i >= 0; i--)
            {
                if (_trake[i].Key.Contains(tacka))
                    return _trake[i].Value;
            }
            return null;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            Focus();   // da točkić miša radi bez prethodnog klika
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            StavkaRezervacije r = TrakaNaTacki(e.Location);
            Cursor = r != null ? Cursors.Hand : Cursors.Default;

            if (r != _poslednjaTraka)
            {
                _poslednjaTraka = r;
                _tip.SetToolTip(this, r == null ? "" : Opis(r));
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            StavkaRezervacije r = TrakaNaTacki(e.Location);
            _izabranId = r != null ? r.Id : 0;
            Invalidate();

            EventHandler<StavkaRezervacije> obavestenje = RezervacijaIzabrana;
            if (obavestenje != null)
                obavestenje(this, r);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);

            int telo = Height - (VisinaMesec + VisinaDani) - VisinaLegende;
            int maksimum = Math.Max(0, _sobe.Count * VisinaReda - telo);
            _pomeraj = Math.Max(0, Math.Min(maksimum, _pomeraj - e.Delta / 3));
            Invalidate();
        }

        private static string Opis(StavkaRezervacije r)
        {
            return r.Gost + "\n" +
                   r.Od.ToString("dd.MM.yyyy") + " - " + r.Do.ToString("dd.MM.yyyy") + "\n" +
                   r.Status + "\n" +
                   "Ukupno: " + r.Ukupno.ToString("N2");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _tip.Dispose();
            base.Dispose(disposing);
        }
    }
}