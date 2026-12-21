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
        private DateTime _mesec = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        public FrmKalendar()
        {
            InitializeComponent();

            kalendarSoba.RezervacijaIzabrana += KalendarSoba_RezervacijaIzabrana;
            kalendarSoba.TerminIzabran += KalendarSoba_TerminIzabran;
        }

        private void FrmKalendar_Load(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void btnPrethodni_Click(object sender, EventArgs e)
        {
            _mesec = _mesec.AddMonths(-1);
            UcitajPodatke();
        }

        private void btnSledeci_Click(object sender, EventArgs e)
        {
            _mesec = _mesec.AddMonths(1);
            UcitajPodatke();
        }

        private void btnDanas_Click(object sender, EventArgs e)
        {
            _mesec = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            UcitajPodatke();
        }

        private void btnOsvezi_Click(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void UcitajPodatke()
        {
            lblMesec.Text = _mesec.ToString("MMMM yyyy");

            DateTime odDatum = _mesec;
            DateTime doDatum = _mesec.AddMonths(1);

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
                                    Ukupno = r["ukupno"] == DBNull.Value ? 0m : Convert.ToDecimal(r["ukupno"])
                                });
                            }
                        }
                    }
                }

                kalendarSoba.Postavi(sobe, rezervacije, _mesec);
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
                                "WHERE soba_id = @soba AND status_rezervacije <> 'Otkazana' " +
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

                    UcitajPodatke();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Greška pri čuvanju rezervacije:\n" + ex.Message,
                        "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Mali modalni dijalog za izbor gosta i statusa pri prevlačenju u kalendaru
        private sealed class DijalogNovaRezervacija : Form
        {
            private readonly ComboBox _cmbGost = new ComboBox();
            private readonly ComboBox _cmbStatus = new ComboBox();

            public int GostId => Convert.ToInt32(_cmbGost.SelectedValue);
            public string StatusRezervacije => _cmbStatus.Text;

            public DijalogNovaRezervacija(int sobaId, string brojSobe, DateTime odDatum, DateTime doDatum)
            {
                Text = "Nova rezervacija";
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterParent;
                ClientSize = new Size(360, 200);
                MaximizeBox = false;
                MinimizeBox = false;

                int noci = Math.Max(0, (doDatum.Date - odDatum.Date).Days);

                var lblOpis = new Label
                {
                    Text = $"Soba: {brojSobe}  |  {odDatum:dd.MM.yyyy} - {doDatum:dd.MM.yyyy} ({noci} noći)",
                    Location = new Point(16, 14),
                    Size = new Size(328, 22),
                    Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold)
                };

                var lblGost = new Label { Text = "Gost:", Location = new Point(16, 50), Size = new Size(80, 22) };
                _cmbGost.Location = new Point(104, 47);
                _cmbGost.Size = new Size(240, 26);
                _cmbGost.DropDownStyle = ComboBoxStyle.DropDownList;

                var lblStatus = new Label { Text = "Status:", Location = new Point(16, 90), Size = new Size(80, 22) };
                _cmbStatus.Location = new Point(104, 87);
                _cmbStatus.Size = new Size(240, 26);
                _cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
                _cmbStatus.Items.AddRange(new object[] { "Aktivna", "Potvrđena", "Prijavljen", "Plaćeno", "Završena", "Otkazana" });
                _cmbStatus.SelectedIndex = 0;

                var btnSacuvaj = new Button
                {
                    Text = "Sačuvaj",
                    DialogResult = DialogResult.OK,
                    Location = new Point(162, 142),
                    Size = new Size(88, 34),
                    BackColor = Color.MidnightBlue,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                var btnOtkazi = new Button
                {
                    Text = "Otkaži",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(256, 142),
                    Size = new Size(88, 34)
                };

                btnSacuvaj.Click += (s, e) =>
                {
                    if (_cmbGost.SelectedValue == null)
                    {
                        MessageBox.Show("Izaberite gosta.", "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        DialogResult = DialogResult.None;
                    }
                };

                Controls.AddRange(new Control[] { lblOpis, lblGost, _cmbGost, lblStatus, _cmbStatus, btnSacuvaj, btnOtkazi });
                AcceptButton = btnSacuvaj;
                CancelButton = btnOtkazi;

                UcitajGoste();
            }

            private void UcitajGoste()
            {
                using (MySqlConnection conn = Konekcija.GetConnection())
                using (var da = new MySqlDataAdapter(
                    "SELECT gost_id, CONCAT(ime, ' ', prezime) AS naziv FROM gost ORDER BY prezime, ime", conn))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    _cmbGost.DisplayMember = "naziv";
                    _cmbGost.ValueMember = "gost_id";
                    _cmbGost.DataSource = dt;
                }
            }
        }
    }
}