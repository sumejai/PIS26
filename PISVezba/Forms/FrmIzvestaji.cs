using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using PISVezba.Data;

namespace PISVezba.Forms
{
    public partial class FrmIzvestaji : Form
    {
        private bool _spremno = false;
        private PrintDocument _printDoc;
        private int _stampaniRed = 0;
        private float[] _sirineKolona;

        private ComboBox _cmbSoba;
        private DataGridView _dgvDetaljiSobe;
        private Panel _pnlDonjaTabela;

        public FrmIzvestaji()
        {
            InitializeComponent();
            DodajSobaFilterIDruguTabelu();
            StilizujTabele();

            _printDoc = new PrintDocument();
            _printDoc.DefaultPageSettings.Landscape = true;
            _printDoc.PrintPage += PrintDoc_PrintPage;
        }

        private void DodajSobaFilterIDruguTabelu()
        {
            Control roditeljFiltera = cmbTipIzvestaja?.Parent;
            if (roditeljFiltera != null)
            {
                // Povećaj visinu panela sa filterima da "Soba:" ne ulazi u tabelu
                int dodatnaVisina = 36;
                roditeljFiltera.Height += dodatnaVisina;

                // Pronađi labelu "Izveštaj:" da poravnamo "Soba:" tačno ispod nje
                int levoLabela = 12;
                foreach (Control c in roditeljFiltera.Controls)
                {
                    if (c is Label l && l.Text.Contains("Izveštaj"))
                    {
                        levoLabela = l.Left;
                        break;
                    }
                }

                int noviRedY = cmbTipIzvestaja.Bottom + 10;

                var lblSoba = new Label
                {
                    Text = "Soba:",
                    AutoSize = true,
                    Location = new Point(levoLabela, noviRedY + 4),
                    ForeColor = Color.MidnightBlue,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
                };

                _cmbSoba = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 9.5F),
                    Size = new Size(cmbTipIzvestaja.Width, cmbTipIzvestaja.Height),
                    Location = new Point(cmbTipIzvestaja.Left, noviRedY)
                };
                _cmbSoba.SelectedIndexChanged += (s, e) =>
                {
                    if (_spremno)
                        UcitajDetaljeIzabraneSobe();
                };

                roditeljFiltera.Controls.Add(lblSoba);
                roditeljFiltera.Controls.Add(_cmbSoba);
            }

            Control kontejnerTabele = dgvIzvestaj?.Parent ?? (Control)this;

            _pnlDonjaTabela = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 140,
                Padding = new Padding(0, 8, 0, 0),
                BackColor = Color.White,
                Visible = false
            };

            var lblNaslov = new Label
            {
                Text = "  Podaci i posećenost izabrane sobe",
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                ForeColor = Color.MidnightBlue,
                BackColor = Color.FromArgb(238, 244, 252)
            };

            _dgvDetaljiSobe = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            _pnlDonjaTabela.Controls.Add(_dgvDetaljiSobe);
            _pnlDonjaTabela.Controls.Add(lblNaslov);

            kontejnerTabele.Controls.Add(_pnlDonjaTabela);
            _pnlDonjaTabela.SendToBack();
            if (dgvIzvestaj != null)
                dgvIzvestaj.BringToFront();
        }

        private void StilizujTabele()
        {
            if (dgvIzvestaj != null)
                StilizujJednuTabelu(dgvIzvestaj);

            if (_dgvDetaljiSobe != null)
                StilizujJednuTabelu(_dgvDetaljiSobe);
        }

        private void StilizujJednuTabelu(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.GridColor = Color.FromArgb(226, 232, 240);
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;

            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 36;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.MidnightBlue;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.MidnightBlue;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            dgv.RowTemplate.Height = 32;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.MidnightBlue;
            dgv.DefaultCellStyle.Padding = new Padding(8, 2, 8, 2);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 253);
        }

        private void FrmIzvestaji_Load(object sender, EventArgs e)
        {
            DateTime prviDanMeseca = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpOd.Value = prviDanMeseca;
            dtpDo.Value = prviDanMeseca.AddMonths(1).AddDays(-1);
            cmbTipIzvestaja.SelectedIndex = 0;

            UcitajSobeFilter();

            _spremno = true;
            UcitajIzvestaj();
            UcitajDetaljeIzabraneSobe();
        }

        private void UcitajSobeFilter()
        {
            if (_cmbSoba == null) return;

            try
            {
                using (MySqlConnection conn = Konekcija.GetConnection())
                using (var da = new MySqlDataAdapter(
                    "SELECT CAST(soba_id AS SIGNED) AS soba_id, " +
                    "CONCAT(broj_sobe, ' - ', tip_sobe) AS naziv " +
                    "FROM soba ORDER BY broj_sobe", conn))
                {
                    var dt = new DataTable();
                    da.Fill(dt);

                    DataRow sve = dt.NewRow();
                    sve["soba_id"] = -1;
                    sve["naziv"] = "Sve sobe";
                    dt.Rows.InsertAt(sve, 0);

                    _cmbSoba.DisplayMember = "naziv";
                    _cmbSoba.ValueMember = "soba_id";
                    _cmbSoba.DataSource = dt;
                    _cmbSoba.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju lista soba:\n" + ex.Message,
                    "Greška baze", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? DohvatiIzabranuSobuId()
        {
            if (_cmbSoba == null || _cmbSoba.SelectedValue == null)
                return null;

            int id = Convert.ToInt32(_cmbSoba.SelectedValue);
            return id > 0 ? (int?)id : null;
        }

        private void cmbTipIzvestaja_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_spremno)
                UcitajIzvestaj();
        }

        private void btnPrikazi_Click(object sender, EventArgs e)
        {
            UcitajIzvestaj();
            UcitajDetaljeIzabraneSobe();
        }

        private void UcitajIzvestaj()
        {
            DateTime odDatum = dtpOd.Value.Date;
            DateTime doDatum = dtpDo.Value.Date;

            if (doDatum < odDatum)
            {
                MessageBox.Show("Datum 'Do' ne može biti pre datuma 'Od'.", "Upozorenje",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sql;
            int tip = cmbTipIzvestaja.SelectedIndex;
            int ukupnoDanaPerioda = Math.Max(1, (doDatum - odDatum).Days + 1);

            switch (tip)
            {
                case 0: // Pregled rezervacija za period (bez ID-ja)
                    sql = @"
                        SELECT CONCAT(g.ime, ' ', g.prezime) AS 'Gost',
                               s.broj_sobe AS 'Soba',
                               s.tip_sobe AS 'Tip sobe',
                               r.datum_od AS 'Datum od',
                               r.datum_do AS 'Datum do',
                               DATEDIFF(r.datum_do, r.datum_od) AS 'Noći',
                               DATEDIFF(r.datum_do, r.datum_od) * s.cena_po_noci AS 'Ukupno',
                               r.status_rezervacije AS 'Status'
                        FROM rezervacija r
                        JOIN gost g ON g.gost_id = r.gost_id
                        JOIN soba s ON s.soba_id = r.soba_id
                        WHERE r.datum_od <= @doDatum AND r.datum_do >= @odDatum
                        ORDER BY r.datum_od DESC, r.rezervacija_id DESC";
                    break;

                case 1: // Prihod i noćenja po sobama
                    sql = @"
                        SELECT s.broj_sobe AS 'Soba',
                               s.tip_sobe AS 'Tip sobe',
                               COUNT(r.rezervacija_id) AS 'Broj rezervacija',
                               COALESCE(SUM(DATEDIFF(r.datum_do, r.datum_od)), 0) AS 'Ukupno noćenja',
                               COALESCE(SUM(DATEDIFF(r.datum_do, r.datum_od) * s.cena_po_noci), 0) AS 'Prihod'
                        FROM soba s
                        LEFT JOIN rezervacija r
                          ON r.soba_id = s.soba_id
                         AND LOWER(r.status_rezervacije) <> 'otkazana'
                         AND r.datum_od <= @doDatum
                         AND r.datum_do >= @odDatum
                        GROUP BY s.soba_id, s.broj_sobe, s.tip_sobe
                        ORDER BY Prihod DESC, s.broj_sobe ASC";
                    break;

                case 2: // Zauzetost soba (%)
                    sql = @"
                        SELECT s.broj_sobe AS 'Soba',
                               s.tip_sobe AS 'Tip sobe',
                               COALESCE(SUM(
                                   GREATEST(0, DATEDIFF(LEAST(r.datum_do, @doPlus1), GREATEST(r.datum_od, @odDatum)))
                               ), 0) AS 'Zauzeto dana',
                               @ukupnoDana AS 'Dana u periodu',
                               ROUND(
                                   COALESCE(SUM(
                                       GREATEST(0, DATEDIFF(LEAST(r.datum_do, @doPlus1), GREATEST(r.datum_od, @odDatum)))
                                   ), 0) * 100.0 / @ukupnoDana, 1
                               ) AS 'Zauzetost (%)'
                        FROM soba s
                        LEFT JOIN rezervacija r
                          ON r.soba_id = s.soba_id
                         AND LOWER(r.status_rezervacije) <> 'otkazana'
                         AND r.datum_od < @doPlus1
                         AND r.datum_do > @odDatum
                        GROUP BY s.soba_id, s.broj_sobe, s.tip_sobe
                        ORDER BY 5 DESC, s.broj_sobe ASC";
                    break;

                default: // Najčešći gosti
                    sql = @"
                        SELECT CONCAT(g.ime, ' ', g.prezime) AS 'Gost',
                               COUNT(r.rezervacija_id) AS 'Broj rezervacija',
                               COALESCE(SUM(DATEDIFF(r.datum_do, r.datum_od)), 0) AS 'Ukupno noćenja',
                               COALESCE(SUM(DATEDIFF(r.datum_do, r.datum_od) * s.cena_po_noci), 0) AS 'Ukupno potrošeno'
                        FROM gost g
                        JOIN rezervacija r ON r.gost_id = g.gost_id
                        JOIN soba s ON s.soba_id = r.soba_id
                        WHERE LOWER(r.status_rezervacije) <> 'otkazana'
                          AND r.datum_od <= @doDatum
                          AND r.datum_do >= @odDatum
                        GROUP BY g.gost_id, g.ime, g.prezime
                        ORDER BY 4 DESC, 2 DESC";
                    break;
            }

            try
            {
                DataTable dt = new DataTable();
                using (MySqlConnection conn = Konekcija.GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@odDatum", odDatum);
                    cmd.Parameters.AddWithValue("@doDatum", doDatum);
                    cmd.Parameters.AddWithValue("@doPlus1", doDatum.AddDays(1));
                    cmd.Parameters.AddWithValue("@ukupnoDana", ukupnoDanaPerioda);

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }

                dgvIzvestaj.DataSource = dt;
                FormatirajKoloneIZbir(dt, tip);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju izveštaja:\n" + ex.Message,
                    "Greška baze", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UcitajDetaljeIzabraneSobe()
        {
            int? sobaId = DohvatiIzabranuSobuId();
            if (!sobaId.HasValue)
            {
                if (_pnlDonjaTabela != null)
                    _pnlDonjaTabela.Visible = false;
                if (_dgvDetaljiSobe != null)
                    _dgvDetaljiSobe.DataSource = null;
                return;
            }

            DateTime odDatum = dtpOd.Value.Date;
            DateTime doDatum = dtpDo.Value.Date;

            const string sql = @"
                SELECT s.broj_sobe AS 'Soba',
                       s.tip_sobe AS 'Tip sobe',
                       s.cena_po_noci AS 'Cena po noći',
                       COUNT(r.rezervacija_id) AS 'Broj poseta',
                       COALESCE(SUM(DATEDIFF(r.datum_do, r.datum_od)), 0) AS 'Ukupno noćenja',
                       COALESCE(SUM(DATEDIFF(r.datum_do, r.datum_od) * s.cena_po_noci), 0) AS 'Prihod',
                       MAX(r.datum_do) AS 'Poslednji odlazak'
                FROM soba s
                LEFT JOIN rezervacija r
                  ON r.soba_id = s.soba_id
                 AND LOWER(r.status_rezervacije) <> 'otkazana'
                 AND r.datum_od <= @doDatum
                 AND r.datum_do >= @odDatum
                WHERE s.soba_id = @sobaId
                GROUP BY s.soba_id, s.broj_sobe, s.tip_sobe, s.cena_po_noci";

            try
            {
                DataTable dt = new DataTable();
                using (MySqlConnection conn = Konekcija.GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sobaId", sobaId.Value);
                    cmd.Parameters.AddWithValue("@odDatum", odDatum);
                    cmd.Parameters.AddWithValue("@doDatum", doDatum);

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        da.Fill(dt);
                }

                _dgvDetaljiSobe.DataSource = dt;
                if (_dgvDetaljiSobe.Columns.Contains("Cena po noći"))
                    _dgvDetaljiSobe.Columns["Cena po noći"].DefaultCellStyle.Format = "N2";
                if (_dgvDetaljiSobe.Columns.Contains("Prihod"))
                    _dgvDetaljiSobe.Columns["Prihod"].DefaultCellStyle.Format = "N2";
                if (_dgvDetaljiSobe.Columns.Contains("Poslednji odlazak"))
                    _dgvDetaljiSobe.Columns["Poslednji odlazak"].DefaultCellStyle.Format = "dd.MM.yyyy";

                _pnlDonjaTabela.Visible = true;
                _pnlDonjaTabela.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju podataka sobe:\n" + ex.Message,
                    "Greška baze", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatirajKoloneIZbir(DataTable dt, int tip)
        {
            if (dgvIzvestaj.Columns.Contains("Datum od"))
                dgvIzvestaj.Columns["Datum od"].DefaultCellStyle.Format = "dd.MM.yyyy";
            if (dgvIzvestaj.Columns.Contains("Datum do"))
                dgvIzvestaj.Columns["Datum do"].DefaultCellStyle.Format = "dd.MM.yyyy";
            if (dgvIzvestaj.Columns.Contains("Ukupno"))
                dgvIzvestaj.Columns["Ukupno"].DefaultCellStyle.Format = "N2";
            if (dgvIzvestaj.Columns.Contains("Prihod"))
                dgvIzvestaj.Columns["Prihod"].DefaultCellStyle.Format = "N2";
            if (dgvIzvestaj.Columns.Contains("Ukupno potrošeno"))
                dgvIzvestaj.Columns["Ukupno potrošeno"].DefaultCellStyle.Format = "N2";
            if (dgvIzvestaj.Columns.Contains("Zauzetost (%)"))
                dgvIzvestaj.Columns["Zauzetost (%)"].DefaultCellStyle.Format = "0.0'%'";

            decimal zbir = 0m;
            if (tip == 0 && dt.Columns.Contains("Ukupno"))
            {
                foreach (DataRow row in dt.Rows)
                    if (row["Ukupno"] != DBNull.Value) zbir += Convert.ToDecimal(row["Ukupno"]);
                lblZbir.Text = $"Ukupno rezervacija: {dt.Rows.Count}   |   Ukupan iznos: {zbir:N2}";
            }
            else if (tip == 1 && dt.Columns.Contains("Prihod"))
            {
                foreach (DataRow row in dt.Rows)
                    if (row["Prihod"] != DBNull.Value) zbir += Convert.ToDecimal(row["Prihod"]);
                lblZbir.Text = $"Ukupno soba: {dt.Rows.Count}   |   Ukupan prihod: {zbir:N2}";
            }
            else if (tip == 2 && dt.Columns.Contains("Zauzetost (%)"))
            {
                decimal sumaProcenata = 0m;
                foreach (DataRow row in dt.Rows)
                    if (row["Zauzetost (%)"] != DBNull.Value) sumaProcenata += Convert.ToDecimal(row["Zauzetost (%)"]);
                decimal prosek = dt.Rows.Count > 0 ? sumaProcenata / dt.Rows.Count : 0m;
                lblZbir.Text = $"Ukupno soba: {dt.Rows.Count}   |   Prosečna zauzetost: {prosek:0.0}%";
            }
            else if (tip == 3 && dt.Columns.Contains("Ukupno potrošeno"))
            {
                foreach (DataRow row in dt.Rows)
                    if (row["Ukupno potrošeno"] != DBNull.Value) zbir += Convert.ToDecimal(row["Ukupno potrošeno"]);
                lblZbir.Text = $"Ukupno gostiju: {dt.Rows.Count}   |   Ukupna potrošnja: {zbir:N2}";
            }
            else
            {
                lblZbir.Text = $"Ukupno redova: {dt.Rows.Count}";
            }
        }

        private void btnStampaj_Click(object sender, EventArgs e)
        {
            if (dgvIzvestaj.Rows.Count == 0)
            {
                MessageBox.Show("Nema podataka za štampu.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _stampaniRed = 0;
            _sirineKolona = null;

            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = _printDoc;
                preview.Width = 1000;
                preview.Height = 700;
                preview.ShowDialog(this);
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle bounds = e.MarginBounds;

            using (Font fontNaslov = new Font("Segoe UI", 14F, FontStyle.Bold))
            using (Font fontPodnaslov = new Font("Segoe UI", 9.5F))
            using (Font fontZaglavlje = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (Font fontCelija = new Font("Segoe UI", 8.5F))
            using (Pen ivica = new Pen(Color.Silver))
            using (Brush zaglavljePozadina = new SolidBrush(Color.MidnightBlue))
            using (StringFormat sfLevo = new StringFormat
            {
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            })
            {
                float y = bounds.Top;

                string naslov = cmbTipIzvestaja.Text;
                string podnaslov = $"Hotelski smeštaj | Period: {dtpOd.Value:dd.MM.yyyy} - {dtpDo.Value:dd.MM.yyyy} | Štampano: {DateTime.Now:dd.MM.yyyy HH:mm}";

                g.DrawString(naslov, fontNaslov, Brushes.MidnightBlue, bounds.Left, y);
                y += 28;
                g.DrawString(podnaslov, fontPodnaslov, Brushes.DimGray, bounds.Left, y);
                y += 26;

                List<DataGridViewColumn> kolone = new List<DataGridViewColumn>();
                foreach (DataGridViewColumn col in dgvIzvestaj.Columns)
                    if (col.Visible) kolone.Add(col);

                if (kolone.Count == 0)
                {
                    e.HasMorePages = false;
                    return;
                }

                if (_sirineKolona == null)
                {
                    _sirineKolona = new float[kolone.Count];
                    float ukupnaTezina = 0f;
                    foreach (DataGridViewColumn c in kolone)
                        ukupnaTezina += Math.Max(1f, c.FillWeight);
                    for (int i = 0; i < kolone.Count; i++)
                        _sirineKolona[i] = (Math.Max(1f, kolone[i].FillWeight) / ukupnaTezina) * bounds.Width;
                }

                float visinaReda = 26f;
                float x = bounds.Left;
                for (int i = 0; i < kolone.Count; i++)
                {
                    RectangleF rect = new RectangleF(x, y, _sirineKolona[i], visinaReda);
                    g.FillRectangle(zaglavljePozadina, rect);
                    g.DrawRectangle(ivica, rect.X, rect.Y, rect.Width, rect.Height);
                    g.DrawString(kolone[i].HeaderText, fontZaglavlje, Brushes.White,
                        RectangleF.Inflate(rect, -4, -2), sfLevo);
                    x += _sirineKolona[i];
                }
                y += visinaReda;

                while (_stampaniRed < dgvIzvestaj.Rows.Count)
                {
                    if (y + visinaReda > bounds.Bottom - 36)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    DataGridViewRow row = dgvIzvestaj.Rows[_stampaniRed];
                    x = bounds.Left;

                    if (_stampaniRed % 2 == 1)
                        g.FillRectangle(Brushes.WhiteSmoke, bounds.Left, y, bounds.Width, visinaReda);

                    for (int i = 0; i < kolone.Count; i++)
                    {
                        RectangleF rect = new RectangleF(x, y, _sirineKolona[i], visinaReda);
                        object val = row.Cells[kolone[i].Index].Value;
                        string tekst = val is DateTime dt
                            ? dt.ToString("dd.MM.yyyy")
                            : (val is IFormattable fmt && !string.IsNullOrEmpty(kolone[i].DefaultCellStyle.Format)
                                ? fmt.ToString(kolone[i].DefaultCellStyle.Format, null)
                                : (val?.ToString() ?? ""));

                        g.DrawRectangle(ivica, rect.X, rect.Y, rect.Width, rect.Height);
                        g.DrawString(tekst, fontCelija, Brushes.Black,
                            RectangleF.Inflate(rect, -4, -2), sfLevo);
                        x += _sirineKolona[i];
                    }

                    y += visinaReda;
                    _stampaniRed++;
                }

                y += 10;
                g.DrawString(lblZbir.Text, fontZaglavlje, Brushes.MidnightBlue, bounds.Left, y);

                _stampaniRed = 0;
                e.HasMorePages = false;
            }
        }

        private void btnIzveziCsv_Click(object sender, EventArgs e)
        {
            if (dgvIzvestaj.Rows.Count == 0)
            {
                MessageBox.Show("Nema podataka za izvoz.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV fajl (*.csv)|*.csv";
                sfd.FileName = $"Izvestaj_{DateTime.Now:yyyyMMdd_HHmm}.csv";

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    StringBuilder sb = new StringBuilder();

                    for (int i = 0; i < dgvIzvestaj.Columns.Count; i++)
                    {
                        if (i > 0) sb.Append(";");
                        sb.Append(CsvEscapuj(dgvIzvestaj.Columns[i].HeaderText));
                    }
                    sb.AppendLine();

                    foreach (DataGridViewRow row in dgvIzvestaj.Rows)
                    {
                        for (int i = 0; i < dgvIzvestaj.Columns.Count; i++)
                        {
                            if (i > 0) sb.Append(";");
                            object val = row.Cells[i].Value;
                            string tekst = val is DateTime dt ? dt.ToString("dd.MM.yyyy") : (val?.ToString() ?? "");
                            sb.Append(CsvEscapuj(tekst));
                        }
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));

                    MessageBox.Show("Izveštaj je uspešno sačuvan u CSV fajl.", "Uspešno",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Greška pri izvozu:\n" + ex.Message,
                        "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string CsvEscapuj(string s)
        {
            if (s.Contains(";") || s.Contains("\"") || s.Contains("\n"))
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }
    }
}