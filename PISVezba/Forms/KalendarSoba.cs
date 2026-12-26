using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace PISVezba.Forms
{
    public class StavkaSobe
    {
        public int Id;
        public string Broj;
        public string Tip;
    }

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

    public class TerminZaRezervacijuEventArgs : EventArgs
    {
        public int SobaId { get; }
        public string BrojSobe { get; }
        public DateTime Od { get; }
        public DateTime Do { get; }

        public TerminZaRezervacijuEventArgs(int sobaId, string brojSobe, DateTime od, DateTime @do)
        {
            SobaId = sobaId;
            BrojSobe = brojSobe;
            Od = od;
            Do = @do;
        }
    }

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
        private int _pomeraj = 0;

        private readonly List<KeyValuePair<Rectangle, StavkaRezervacije>> _trake =
            new List<KeyValuePair<Rectangle, StavkaRezervacije>>();
        private readonly ToolTip _tip = new ToolTip();
        private StavkaRezervacije _poslednjaTraka = null;

        private bool _prevlacenje = false;
        private int _dragRed = -1;
        private int _dragDanOd = -1;
        private int _dragDanDo = -1;

        public event EventHandler<StavkaRezervacije> RezervacijaIzabrana;
        public event EventHandler<TerminZaRezervacijuEventArgs> TerminIzabran;
        public bool PrikaziDetaljeRezervacija { get; set; } = true;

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

        public void Postavi(List<StavkaSobe> sobe, List<StavkaRezervacije> rezervacije, DateTime mesec)
        {
            DateTime start = new DateTime(mesec.Year, mesec.Month, 1);
            int brojDana = DateTime.DaysInMonth(start.Year, start.Month);
            Postavi(sobe, rezervacije, start, brojDana);
        }

        public void Postavi(List<StavkaSobe> sobe, List<StavkaRezervacije> rezervacije, DateTime pocetak, int brojDana)
        {
            _sobe = sobe ?? new List<StavkaSobe>();
            _rez = rezervacije ?? new List<StavkaRezervacije>();
            _pocetak = pocetak.Date;
            _dana = Math.Max(1, brojDana);

            _redSobe.Clear();
            for (int i = 0; i < _sobe.Count; i++)
                _redSobe[_sobe[i].Id] = i;

            _pomeraj = 0;
            PonistiPrevlacenje();

            if (!_rez.Any(r => r.Id == _izabranId))
                _izabranId = 0;

            Invalidate();
        }

        private void PonistiPrevlacenje()
        {
            _prevlacenje = false;
            _dragRed = -1;
            _dragDanOd = -1;
            _dragDanDo = -1;
        }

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

        private bool PokusajNadjiCeliju(Point tacka, out int redIndex, out int danIndex)
        {
            redIndex = -1;
            danIndex = -1;

            int levo = SirinaBroj + SirinaTip;
            int zaglavlje = VisinaMesec + VisinaDani;
            int telo = Math.Max(0, Height - zaglavlje - VisinaLegende);
            if (_dana <= 0 || Width <= levo) return false;

            if (tacka.X < levo || tacka.X >= Width) return false;
            if (tacka.Y < zaglavlje || tacka.Y >= zaglavlje + telo) return false;

            redIndex = (tacka.Y - zaglavlje + _pomeraj) / VisinaReda;
            if (redIndex < 0 || redIndex >= _sobe.Count) return false;

            float dw = (Width - levo) / (float)_dana;
            danIndex = (int)((tacka.X - levo) / dw);
            if (danIndex < 0 || danIndex >= _dana) return false;

            return true;
        }

        private bool JeDanZauzet(int sobaId, int danIndex)
        {
            DateTime danOd = _pocetak.AddDays(danIndex);
            DateTime danDo = danOd.AddDays(1);

            return _rez.Any(r =>
                !JeOtkazana(r.Status) &&
                r.SobaId == sobaId &&
                r.Od.Date < danDo &&
                r.Do.Date > danOd);
        }

        private string NaslovOpsega()
        {
            DateTime kraj = _pocetak.AddDays(_dana - 1);
            if (_pocetak.Year == kraj.Year && _pocetak.Month == kraj.Month)
                return $"{Meseci[_pocetak.Month - 1]} {_pocetak.Year}";

            if (_pocetak.Year == kraj.Year)
                return $"{Meseci[_pocetak.Month - 1]} / {Meseci[kraj.Month - 1]} {_pocetak.Year}";

            return $"{Meseci[_pocetak.Month - 1]} {_pocetak.Year} / {Meseci[kraj.Month - 1]} {kraj.Year}";
        }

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
            if (_dana <= 0) return;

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

                g.SetClip(new Rectangle(0, zaglavlje, Width, telo));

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

                using (Pen linija = new Pen(Color.Gainsboro))
                using (Pen granicaMeseca = new Pen(Color.SteelBlue, 1.5f))
                {
                    for (int i = 0; i <= _sobe.Count; i++)
                    {
                        int y = zaglavlje + i * VisinaReda - _pomeraj;
                        g.DrawLine(linija, 0, y, Width, y);
                    }
                    for (int d = 0; d <= _dana; d++)
                    {
                        int x = levo + (int)Math.Round(d * dw);
                        bool noviMesec = d > 0 && _pocetak.AddDays(d).Day == 1;
                        g.DrawLine(noviMesec ? granicaMeseca : linija, x, zaglavlje, x, zaglavlje + telo);
                    }
                }

                if (_prevlacenje && _dragRed >= 0 && _dragRed < _sobe.Count)
                {
                    int minD = Math.Max(0, Math.Min(_dragDanOd, _dragDanDo));
                    int maxD = Math.Min(_dana - 1, Math.Max(_dragDanOd, _dragDanDo));
                    int y = zaglavlje + _dragRed * VisinaReda - _pomeraj;
                    int x1 = levo + (int)Math.Round(minD * dw);
                    int x2 = levo + (int)Math.Round((maxD + 1) * dw);

                    Rectangle sel = new Rectangle(x1, y, Math.Max(4, x2 - x1), VisinaReda);
                    using (SolidBrush ispuna = new SolidBrush(Color.FromArgb(90, 30, 144, 255)))
                        g.FillRectangle(ispuna, sel);
                    using (Pen ivica = new Pen(Color.RoyalBlue, 2f))
                        g.DrawRectangle(ivica, sel);
                }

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

                using (SolidBrush plava = new SolidBrush(Color.MidnightBlue))
                    g.FillRectangle(plava, 0, 0, Width, zaglavlje);

                using (Font naslovFont = new Font("Segoe UI Semibold", 10F))
                using (Font danFont = new Font("Segoe UI", 8F))
                using (Font kolonaFont = new Font("Segoe UI Semibold", 9F))
                using (SolidBrush vikendPozadina = new SolidBrush(Color.SteelBlue))
                using (SolidBrush danasPozadina = new SolidBrush(Color.Goldenrod))
                using (Pen belaLinija = new Pen(Color.FromArgb(70, 255, 255, 255)))
                {
                    g.DrawString(NaslovOpsega(), naslovFont, Brushes.White,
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
            Focus();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;

            StavkaRezervacije r = TrakaNaTacki(e.Location);
            if (r != null)
            {
                PonistiPrevlacenje();
                _izabranId = r.Id;
                Invalidate();
                RezervacijaIzabrana?.Invoke(this, r);
                return;
            }

            if (PokusajNadjiCeliju(e.Location, out int red, out int dan))
            {
                int sobaId = _sobe[red].Id;
                if (JeDanZauzet(sobaId, dan)) return;

                _prevlacenje = true;
                _dragRed = red;
                _dragDanOd = dan;
                _dragDanDo = dan;
                Capture = true;
                Invalidate();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (_prevlacenje)
            {
                Cursor = Cursors.Cross;
                if (PokusajNadjiCeliju(e.Location, out int red, out int dan) && red == _dragRed)
                {
                    int sobaId = _sobe[_dragRed].Id;
                    int smer = dan >= _dragDanOd ? 1 : -1;
                    int kraj = _dragDanOd;

                    for (int d = _dragDanOd; d != dan + smer; d += smer)
                    {
                        if (JeDanZauzet(sobaId, d)) break;
                        kraj = d;
                    }

                    if (kraj != _dragDanDo)
                    {
                        _dragDanDo = kraj;
                        Invalidate();
                    }
                }
                return;
            }

            StavkaRezervacije r = TrakaNaTacki(e.Location);
            Cursor = r != null ? Cursors.Hand : Cursors.Default;

            if (r != _poslednjaTraka)
            {
                _poslednjaTraka = r;
                _tip.SetToolTip(this, r == null ? "" : Opis(r));
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (!_prevlacenje || e.Button != MouseButtons.Left) return;

            int red = _dragRed;
            int minD = Math.Min(_dragDanOd, _dragDanDo);
            int maxD = Math.Max(_dragDanOd, _dragDanDo);

            PonistiPrevlacenje();
            Capture = false;
            Invalidate();

            if (red >= 0 && red < _sobe.Count && minD >= 0 && maxD < _dana)
            {
                StavkaSobe soba = _sobe[red];
                DateTime odDatum = _pocetak.AddDays(minD);
                DateTime doDatum = _pocetak.AddDays(maxD + 1);
                TerminIzabran?.Invoke(this, new TerminZaRezervacijuEventArgs(soba.Id, soba.Broj, odDatum, doDatum));
            }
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