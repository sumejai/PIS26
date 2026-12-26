using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using PISVezba.Data;

namespace PISVezba.Forms
{
    public partial class FrmKalendar : Form
    {
        private static readonly string[] Meseci =
        {
            "Januar", "Februar", "Mart", "April", "Maj", "Jun",
            "Jul", "Avgust", "Septembar", "Oktobar", "Novembar", "Decembar"
        };

        private DateTime _mesec = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        private int _dodatniDani = 0;

        public FrmKalendar()
        {
            InitializeComponent();

            kalendarSoba.PrikaziDetaljeRezervacija = true;
            kalendarSoba.RezervacijaIzabrana += KalendarSoba_RezervacijaIzabrana;
            kalendarSoba.TerminIzabran += KalendarSoba_TerminIzabran;
        }

        private void FrmKalendar_Load(object sender, EventArgs e)
        {
            lblInfo.Text = Sesija.JeAdmin
                ? "Prevucite prazne dane za zakazivanje ili kliknite rezervaciju za izmenu/brisanje."
                : "Prevucite prazne dane za zakazivanje ili kliknite rezervaciju za izmenu (brisanje ima samo admin).";

            UcitajPodatke();
        }

        private void btnMesecNazad_Click(object sender, EventArgs e)
        {
            _mesec = _mesec.AddMonths(-1);
            _dodatniDani = 0;
            UcitajPodatke();
        }

        private void btnMesecNapred_Click(object sender, EventArgs e)
        {
            _mesec = _mesec.AddMonths(1);
            _dodatniDani = 0;
            UcitajPodatke();
        }

        private void btnPrethodni_Click(object sender, EventArgs e)
        {
            _dodatniDani = Math.Max(0, _dodatniDani - 10);
            UcitajPodatke();
        }

        private void btnSledeci_Click(object sender, EventArgs e)
        {
            _dodatniDani = Math.Min(20, _dodatniDani + 10);
            UcitajPodatke();
        }

        private void btnDanas_Click(object sender, EventArgs e)
        {
            _mesec = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            _dodatniDani = 0;
            UcitajPodatke();
        }

        private void btnOsvezi_Click(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void UcitajPodatke()
        {
            DateTime odDatum = _mesec;
            int brojDana = DateTime.DaysInMonth(_mesec.Year, _mesec.Month) + _dodatniDani;
            DateTime doDatum = odDatum.AddDays(brojDana);

            if (_dodatniDani > 0)
            {
                DateTime kraj = doDatum.AddDays(-1);
                lblMesec.Text = $"{Meseci[_mesec.Month - 1]} {_mesec.Year} → {Meseci[kraj.Month - 1]} (+{_dodatniDani}d)";
            }
            else
            {
                lblMesec.Text = $"{Meseci[_mesec.Month - 1]} {_mesec.Year}";
            }

            List<StavkaSobe> sobe = new List<StavkaSobe>();
            List<StavkaRezervacije> rezervacije = new List<StavkaRezervacije>();

            try
            {
                using (MySqlConnection conn = Konekcija.GetConnection())
                {
                    conn.Open();

                    const string sqlSobe =
                        "SELECT soba_id, broj_sobe, tip_sobe FROM soba ORDER BY broj_sobe";
                    using (var cmd = new MySqlCommand(sqlSobe, conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            sobe.Add(new StavkaSobe
                            {
                                Id = Convert.ToInt32(r["soba_id"]),
                                Broj = r["broj_sobe"]?.ToString() ?? "",
                                Tip = r["tip_sobe"]?.ToString() ?? ""
                            });
                        }
                    }

                    const string sqlRez =
                        "SELECT r.rezervacija_id, r.soba_id, r.datum_od, r.datum_do, r.status_rezervacije, " +
                        "DATEDIFF(r.datum_do, r.datum_od) * s.cena_po_noci AS ukupno, " +
                        "CONCAT(g.ime, ' ', g.prezime) AS gost " +
                        "FROM rezervacija r " +
                        "JOIN gost g ON g.gost_id = r.gost_id " +
                        "JOIN soba s ON s.soba_id = r.soba_id " +
                        "WHERE r.datum_od < @doDatum AND r.datum_do > @odDatum";

                    using (var cmd = new MySqlCommand(sqlRez, conn))
                    {
                        cmd.Parameters.AddWithValue("@odDatum", odDatum);
                        cmd.Parameters.AddWithValue("@doDatum", doDatum);

                        using (var r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                rezervacije.Add(new StavkaRezervacije
                                {
                                    Id = Convert.ToInt32(r["rezervacija_id"]),
                                    SobaId = Convert.ToInt32(r["soba_id"]),
                                    Gost = r["gost"]?.ToString() ?? "",
                                    Od = Convert.ToDateTime(r["datum_od"]).Date,
                                    Do = Convert.ToDateTime(r["datum_do"]).Date,
                                    Status = r["status_rezervacije"]?.ToString() ?? "Aktivna",
                                    Ukupno = r["ukupno"] != DBNull.Value
                                        ? Convert.ToDecimal(r["ukupno"])
                                        : 0m
                                });
                            }
                        }
                    }
                }

                kalendarSoba.Postavi(sobe, rezervacije, odDatum, brojDana);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju kalendara:\n" + ex.Message,
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KalendarSoba_RezervacijaIzabrana(object sender, StavkaRezervacije r)
        {
            if (r == null) return;

            lblInfo.Text = $"Rezervacija #{r.Id} — {r.Gost} ({r.Od:dd.MM.yyyy} - {r.Do:dd.MM.yyyy}, {r.Status}, {r.Ukupno:N2})";

            using (var dlg = new DijalogIzmenaRezervacije(r, Sesija.JeAdmin))
            {
                DialogResult res = dlg.ShowDialog(this);

                if (res == DialogResult.OK)
                {
                    IzmeniRezervaciju(r.Id, r.SobaId, dlg.NoviDatumOd, dlg.NoviDatumDo, dlg.NoviStatus);
                }
                else if (res == DialogResult.Abort)
                {
                    if (!Sesija.JeAdmin)
                    {
                        MessageBox.Show("Samo administrator može trajno da obriše rezervaciju.",
                            "Ograničenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    ObrisiRezervaciju(r.Id);
                }
            }
        }

        private void KalendarSoba_TerminIzabran(object sender, TerminZaRezervacijuEventArgs e)
        {
            using (var dlg = new DijalogNovaRezervacija(e.SobaId, e.BrojSobe, e.Od, e.Do))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    using (MySqlConnection conn = Konekcija.GetConnection())
                    {
                        conn.Open();

                        if (!string.Equals(dlg.StatusRezervacije, "Otkazana", StringComparison.OrdinalIgnoreCase))
                        {
                            const string sqlProvera =
                                "SELECT COUNT(1) FROM rezervacija " +
                                "WHERE soba_id = @soba AND LOWER(status_rezervacije) <> 'otkazana' " +
                                "AND @od < datum_do AND @do > datum_od";

                            using (var cmdCheck = new MySqlCommand(sqlProvera, conn))
                            {
                                cmdCheck.Parameters.AddWithValue("@soba", e.SobaId);
                                cmdCheck.Parameters.AddWithValue("@od", e.Od);
                                cmdCheck.Parameters.AddWithValue("@do", e.Do);

                                if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                                {
                                    MessageBox.Show("Soba je već zauzeta u izabranom periodu.", "Zauzeto",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    UcitajPodatke();
                                    return;
                                }
                            }
                        }

                        const string sqlInsert =
                            "INSERT INTO rezervacija (gost_id, soba_id, datum_od, datum_do, status_rezervacije) " +
                            "VALUES (@gost, @soba, @od, @do, @status)";

                        using (var cmdIns = new MySqlCommand(sqlInsert, conn))
                        {
                            cmdIns.Parameters.AddWithValue("@gost", dlg.GostId);
                            cmdIns.Parameters.AddWithValue("@soba", e.SobaId);
                            cmdIns.Parameters.AddWithValue("@od", e.Od);
                            cmdIns.Parameters.AddWithValue("@do", e.Do);
                            cmdIns.Parameters.AddWithValue("@status", dlg.StatusRezervacije);
                            cmdIns.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Rezervacija je uspešno zakazana.", "Uspešno",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UcitajPodatke();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Greška pri čuvanju rezervacije:\n" + ex.Message,
                        "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void IzmeniRezervaciju(int id, int sobaId, DateTime od, DateTime doDatuma, string status)
        {
            try
            {
                using (MySqlConnection conn = Konekcija.GetConnection())
                {
                    conn.Open();

                    if (!string.Equals(status, "Otkazana", StringComparison.OrdinalIgnoreCase))
                    {
                        const string sqlProvera =
                            "SELECT COUNT(1) FROM rezervacija " +
                            "WHERE soba_id = @soba AND rezervacija_id <> @id " +
                            "AND LOWER(status_rezervacije) <> 'otkazana' " +
                            "AND @od < datum_do AND @do > datum_od";

                        using (var cmdCheck = new MySqlCommand(sqlProvera, conn))
                        {
                            cmdCheck.Parameters.AddWithValue("@soba", sobaId);
                            cmdCheck.Parameters.AddWithValue("@id", id);
                            cmdCheck.Parameters.AddWithValue("@od", od);
                            cmdCheck.Parameters.AddWithValue("@do", doDatuma);

                            if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                            {
                                MessageBox.Show("Soba je već zauzeta u izabranom periodu.", "Zauzeto",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                    }

                    const string sqlUpdate =
                        "UPDATE rezervacija " +
                        "SET datum_od = @od, datum_do = @do, status_rezervacije = @status " +
                        "WHERE rezervacija_id = @id";

                    using (var cmd = new MySqlCommand(sqlUpdate, conn))
                    {
                        cmd.Parameters.AddWithValue("@od", od);
                        cmd.Parameters.AddWithValue("@do", doDatuma);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                UcitajPodatke();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri izmeni rezervacije:\n" + ex.Message,
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ObrisiRezervaciju(int id)
        {
            if (!Sesija.JeAdmin)
            {
                MessageBox.Show("Samo administrator može trajno da obriše rezervaciju.",
                    "Ograničenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult potvrda = MessageBox.Show(
                "Da li sigurno želite da obrišete izabranu rezervaciju?",
                "Potvrda brisanja", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (potvrda != DialogResult.Yes) return;

            try
            {
                using (MySqlConnection conn = Konekcija.GetConnection())
                using (var cmd = new MySqlCommand("DELETE FROM rezervacija WHERE rezervacija_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                UcitajPodatke();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri brisanju rezervacije:\n" + ex.Message,
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class DijalogNovaRezervacija : Form
        {
            private readonly ComboBox _cmbGost = new ComboBox();
            private readonly ComboBox _cmbStatus = new ComboBox();

            public int GostId => Convert.ToInt32(_cmbGost.SelectedValue);
            public string StatusRezervacije => _cmbStatus.Text;

            public DijalogNovaRezervacija(int sobaId, string brojSobe, DateTime odDatum, DateTime doDatum)
            {
                Text = "Novo zakazivanje";
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                ClientSize = new Size(370, 210);
                MaximizeBox = false;
                MinimizeBox = false;

                int noci = Math.Max(0, (doDatum.Date - odDatum.Date).Days);
                decimal cenaPoNoci = DohvatiCenuSobe(sobaId);
                decimal ukupno = cenaPoNoci * noci;

                var lblOpis = new Label
                {
                    Text = $"Soba {brojSobe} | {odDatum:dd.MM.yyyy} - {doDatum:dd.MM.yyyy} ({noci} noći)",
                    Location = new Point(16, 14),
                    Size = new Size(338, 22),
                    Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
                };

                var lblCena = new Label
                {
                    Text = $"Okvirni iznos: {ukupno:N2}",
                    Location = new Point(16, 36),
                    Size = new Size(338, 20),
                    ForeColor = Color.DimGray
                };

                var lblGost = new Label { Text = "Gost:", Location = new Point(16, 68), Size = new Size(80, 22) };
                _cmbGost.Location = new Point(104, 65);
                _cmbGost.Size = new Size(214, 26);
                _cmbGost.DropDownStyle = ComboBoxStyle.DropDown;

                var btnNoviGost = new Button
                {
                    Text = "+",
                    Location = new Point(324, 64),
                    Size = new Size(30, 27),
                    BackColor = Color.SeaGreen,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnNoviGost.FlatAppearance.BorderSize = 0;

                var tip = new ToolTip();
                tip.SetToolTip(btnNoviGost, "Dodaj novog gosta");

                btnNoviGost.Click += (s, e) =>
                {
                    using (var dlgGost = new DijalogBrziNoviGost())
                    {
                        if (dlgGost.ShowDialog(this) == DialogResult.OK)
                        {
                            UcitajGoste(dlgGost.NoviGostId);
                        }
                    }
                };

                var lblStatus = new Label { Text = "Status:", Location = new Point(16, 108), Size = new Size(80, 22) };
                _cmbStatus.Location = new Point(104, 105);
                _cmbStatus.Size = new Size(250, 26);
                _cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
                _cmbStatus.Items.AddRange(new object[] { "Aktivna", "Potvrđena", "Prijavljen", "Plaćeno", "Završena", "Otkazana" });
                _cmbStatus.SelectedIndex = 0;

                var btnSacuvaj = new Button
                {
                    Text = "Zakaži",
                    DialogResult = DialogResult.OK,
                    Location = new Point(172, 156),
                    Size = new Size(88, 34),
                    BackColor = Color.MidnightBlue,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                var btnOtkazi = new Button
                {
                    Text = "Otkaži",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(266, 156),
                    Size = new Size(88, 34)
                };

                btnSacuvaj.Click += (s, e) =>
                {
                    if (_cmbGost.SelectedValue == null || Convert.ToInt32(_cmbGost.SelectedValue) <= 0)
                    {
                        MessageBox.Show("Izaberite gosta pre zakazivanja.", "Upozorenje",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        DialogResult = DialogResult.None;
                        return;
                    }

                    if (_cmbGost.SelectedItem is DataRowView drv &&
                        !string.Equals(_cmbGost.Text.Trim(), drv["naziv"]?.ToString()?.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        int idx = _cmbGost.FindStringExact(_cmbGost.Text.Trim());
                        if (idx > 0)
                            _cmbGost.SelectedIndex = idx;
                        else
                        {
                            MessageBox.Show("Izaberite postojećeg gosta sa liste ili ga dodajte na dugme +.", "Upozorenje",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            DialogResult = DialogResult.None;
                        }
                    }
                };

                Controls.AddRange(new Control[]
                {
                    lblOpis, lblCena, lblGost, _cmbGost, btnNoviGost,
                    lblStatus, _cmbStatus, btnSacuvaj, btnOtkazi
                });
                AcceptButton = btnSacuvaj;
                CancelButton = btnOtkazi;

                UcitajGoste();
            }

            private decimal DohvatiCenuSobe(int sobaId)
            {
                try
                {
                    using (MySqlConnection conn = Konekcija.GetConnection())
                    using (var cmd = new MySqlCommand("SELECT cena_po_noci FROM soba WHERE soba_id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", sobaId);
                        conn.Open();
                        object val = cmd.ExecuteScalar();
                        return val == null || val == DBNull.Value ? 0m : Convert.ToDecimal(val);
                    }
                }
                catch
                {
                    return 0m;
                }
            }

            private void UcitajGoste(int selektujGostId = -1)
            {
                using (MySqlConnection conn = Konekcija.GetConnection())
                using (var da = new MySqlDataAdapter(
                    "SELECT CAST(gost_id AS SIGNED) AS gost_id, CONCAT(ime, ' ', prezime) AS naziv " +
                    "FROM gost ORDER BY prezime, ime", conn))
                {
                    var dt = new DataTable();
                    da.Fill(dt);

                    DataRow prazno = dt.NewRow();
                    prazno["gost_id"] = -1;
                    prazno["naziv"] = "— Izaberite gosta —";
                    dt.Rows.InsertAt(prazno, 0);

                    _cmbGost.DisplayMember = "naziv";
                    _cmbGost.ValueMember = "gost_id";
                    _cmbGost.DataSource = dt;

                    if (selektujGostId > 0)
                        _cmbGost.SelectedValue = selektujGostId;
                    else
                        _cmbGost.SelectedIndex = 0;

                    _cmbGost.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    _cmbGost.AutoCompleteSource = AutoCompleteSource.ListItems;
                }
            }
        }

        private sealed class DijalogBrziNoviGost : Form
        {
            private readonly TextBox _txtIme = new TextBox();
            private readonly TextBox _txtPrezime = new TextBox();
            private readonly TextBox _txtBrLk = new TextBox();

            public int NoviGostId { get; private set; } = -1;

            public DijalogBrziNoviGost()
            {
                Text = "Novi gost";
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                ClientSize = new Size(340, 195);
                MaximizeBox = false;
                MinimizeBox = false;

                var lblIme = new Label { Text = "Ime:", Location = new Point(16, 22), Size = new Size(105, 22) };
                _txtIme.Location = new Point(126, 19);
                _txtIme.Size = new Size(196, 26);

                var lblPrezime = new Label { Text = "Prezime:", Location = new Point(16, 58), Size = new Size(105, 22) };
                _txtPrezime.Location = new Point(126, 55);
                _txtPrezime.Size = new Size(196, 26);

                var lblBrLk = new Label { Text = "Br. lične karte:", Location = new Point(16, 94), Size = new Size(105, 22) };
                _txtBrLk.Location = new Point(126, 91);
                _txtBrLk.Size = new Size(196, 26);

                var btnSacuvaj = new Button
                {
                    Text = "Sačuvaj",
                    Location = new Point(140, 142),
                    Size = new Size(88, 34),
                    BackColor = Color.SeaGreen,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                var btnOtkazi = new Button
                {
                    Text = "Otkaži",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(234, 142),
                    Size = new Size(88, 34)
                };

                btnSacuvaj.Click += (s, e) =>
                {
                    string ime = _txtIme.Text.Trim();
                    string prezime = _txtPrezime.Text.Trim();
                    string brLk = _txtBrLk.Text.Trim();

                    if (string.IsNullOrEmpty(ime) || string.IsNullOrEmpty(prezime) || string.IsNullOrEmpty(brLk))
                    {
                        MessageBox.Show("Sva polja (ime, prezime i broj lične karte) su obavezna.",
                            "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    try
                    {
                        using (MySqlConnection conn = Konekcija.GetConnection())
                        using (var cmd = new MySqlCommand(
                            "INSERT INTO gost (ime, prezime, broj_licne_karte) " +
                            "VALUES (@ime, @prezime, @lk); SELECT LAST_INSERT_ID();", conn))
                        {
                            cmd.Parameters.AddWithValue("@ime", ime);
                            cmd.Parameters.AddWithValue("@prezime", prezime);
                            cmd.Parameters.AddWithValue("@lk", brLk);
                            conn.Open();
                            NoviGostId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        DialogResult = DialogResult.OK;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Greška pri dodavanju gosta:\n" + ex.Message,
                            "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                Controls.AddRange(new Control[]
                {
                    lblIme, _txtIme, lblPrezime, _txtPrezime, lblBrLk, _txtBrLk,
                    btnSacuvaj, btnOtkazi
                });
                AcceptButton = btnSacuvaj;
                CancelButton = btnOtkazi;
            }
        }

        private sealed class DijalogIzmenaRezervacije : Form
        {
            private readonly DateTimePicker _dtpOd = new DateTimePicker();
            private readonly DateTimePicker _dtpDo = new DateTimePicker();
            private readonly ComboBox _cmbStatus = new ComboBox();

            public DateTime NoviDatumOd => _dtpOd.Value.Date;
            public DateTime NoviDatumDo => _dtpDo.Value.Date;
            public string NoviStatus => _cmbStatus.Text;

            public DijalogIzmenaRezervacije(StavkaRezervacije r, bool mozeObrisati)
            {
                Text = $"Rezervacija #{r.Id}";
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                ClientSize = new Size(370, 235);
                MaximizeBox = false;
                MinimizeBox = false;

                var lblGost = new Label
                {
                    Text = $"Gost: {r.Gost}   |   Iznos: {r.Ukupno:N2}",
                    Location = new Point(16, 14),
                    Size = new Size(338, 22),
                    Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold),
                    ForeColor = Color.MidnightBlue
                };

                var lblOd = new Label { Text = "Datum od:", Location = new Point(16, 52), Size = new Size(85, 22) };
                _dtpOd.Format = DateTimePickerFormat.Custom;
                _dtpOd.CustomFormat = "dd.MM.yyyy";
                _dtpOd.Location = new Point(106, 49);
                _dtpOd.Size = new Size(248, 26);
                _dtpOd.Value = r.Od;

                var lblDo = new Label { Text = "Datum do:", Location = new Point(16, 90), Size = new Size(85, 22) };
                _dtpDo.Format = DateTimePickerFormat.Custom;
                _dtpDo.CustomFormat = "dd.MM.yyyy";
                _dtpDo.Location = new Point(106, 87);
                _dtpDo.Size = new Size(248, 26);
                _dtpDo.Value = r.Do;

                var lblStatus = new Label { Text = "Status:", Location = new Point(16, 128), Size = new Size(85, 22) };
                _cmbStatus.Location = new Point(106, 125);
                _cmbStatus.Size = new Size(248, 26);
                _cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
                _cmbStatus.Items.AddRange(new object[] { "Aktivna", "Potvrđena", "Prijavljen", "Plaćeno", "Završena", "Otkazana" });

                int idx = _cmbStatus.Items.IndexOf(r.Status);
                if (idx < 0)
                {
                    _cmbStatus.Items.Add(r.Status);
                    idx = _cmbStatus.Items.Count - 1;
                }
                _cmbStatus.SelectedIndex = idx;

                var btnObrisi = new Button
                {
                    Text = "Obriši",
                    DialogResult = DialogResult.Abort,
                    Location = new Point(16, 180),
                    Size = new Size(84, 34),
                    BackColor = Color.IndianRed,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Visible = mozeObrisati,
                    Enabled = mozeObrisati
                };
                var btnSacuvaj = new Button
                {
                    Text = "Sačuvaj",
                    DialogResult = DialogResult.OK,
                    Location = new Point(176, 180),
                    Size = new Size(86, 34),
                    BackColor = Color.MidnightBlue,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                var btnOtkazi = new Button
                {
                    Text = "Otkaži",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(268, 180),
                    Size = new Size(86, 34)
                };

                btnSacuvaj.Click += (s, e) =>
                {
                    if (_dtpDo.Value.Date <= _dtpOd.Value.Date)
                    {
                        MessageBox.Show("Datum odlaska mora biti posle datuma dolaska.",
                            "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        DialogResult = DialogResult.None;
                    }
                };

                Controls.AddRange(new Control[]
                {
                    lblGost, lblOd, _dtpOd, lblDo, _dtpDo, lblStatus, _cmbStatus,
                    btnObrisi, btnSacuvaj, btnOtkazi
                });
                AcceptButton = btnSacuvaj;
                CancelButton = btnOtkazi;
            }
        }
    }
}