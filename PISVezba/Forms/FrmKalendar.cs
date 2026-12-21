using MySql.Data.MySqlClient;
using PISVezba.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace PISVezba.Forms
{
    // Kalendar zauzetosti soba po mesecima
    public partial class FrmKalendar : Form
    {
        private static readonly string[] Meseci =
        {
            "Januar", "Februar", "Mart", "April", "Maj", "Jun",
            "Jul", "Avgust", "Septembar", "Oktobar", "Novembar", "Decembar"
        };

        private DateTime _mesec = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        private List<StavkaSobe> _sobe = new List<StavkaSobe>();
        private bool _spremno = false;

        public FrmKalendar()
        {
            InitializeComponent();

            // Događaji su povezani ovde, pa ih ne povezuješ u dizajneru
            this.Load += FrmKalendar_Load;
            btnPrethodni.Click += btnPrethodni_Click;
            btnSledeci.Click += btnSledeci_Click;
            btnDanas.Click += btnDanas_Click;
            cmbTip.SelectedIndexChanged += Filter_Promenjen;
            chkOtkazane.CheckedChanged += Filter_Promenjen;
            kalendar.RezervacijaIzabrana += Kalendar_RezervacijaIzabrana;
        }

        private void FrmKalendar_Load(object sender, EventArgs e)
        {
            cmbTip.SelectedIndex = 0;
            Ucitaj();
            _spremno = true;
        }

        private void Filter_Promenjen(object sender, EventArgs e)
        {
            if (_spremno)
                Ucitaj();
        }

        private void btnPrethodni_Click(object sender, EventArgs e)
        {
            _mesec = _mesec.AddMonths(-1);
            Ucitaj();
        }

        private void btnSledeci_Click(object sender, EventArgs e)
        {
            _mesec = _mesec.AddMonths(1);
            Ucitaj();
        }

        private void btnDanas_Click(object sender, EventArgs e)
        {
            _mesec = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            Ucitaj();
        }

        // Učitava sobe i rezervacije koje zadiru u izabrani mesec
        private void Ucitaj()
        {
            DateTime pocetak = _mesec;
            DateTime kraj = _mesec.AddMonths(1);
            lblMesec.Text = Meseci[_mesec.Month - 1] + " " + _mesec.Year;

            bool poTipu = cmbTip.SelectedIndex > 0;

            string upitSobe = "SELECT soba_id, broj_sobe, tip_sobe FROM soba";
            if (poTipu)
                upitSobe += " WHERE tip_sobe = @tip";
            upitSobe += " ORDER BY broj_sobe";

            string upitRez =
                "SELECT r.rezervacija_id, r.soba_id, CONCAT(g.ime, ' ', g.prezime) AS gost, " +
                "r.datum_od, r.datum_do, r.status_rezervacije, " +
                "DATEDIFF(r.datum_do, r.datum_od) * s.cena_po_noci AS ukupno " +
                "FROM rezervacija r " +
                "JOIN gost g ON g.gost_id = r.gost_id " +
                "JOIN soba s ON s.soba_id = r.soba_id " +
                "WHERE r.datum_od < @kraj AND r.datum_do > @pocetak";
            if (poTipu)
                upitRez += " AND s.tip_sobe = @tip";
            if (!chkOtkazane.Checked)
                upitRez += " AND r.status_rezervacije <> 'Otkazana'";
            upitRez += " ORDER BY r.datum_od";

            List<StavkaSobe> sobe = new List<StavkaSobe>();
            List<StavkaRezervacije> rezervacije = new List<StavkaRezervacije>();

            try
            {
                using (MySqlConnection conn = Konekcija.GetConnection())
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(upitSobe, conn))
                    {
                        if (poTipu)
                            cmd.Parameters.AddWithValue("@tip", cmbTip.Text);

                        using (MySqlDataReader rd = cmd.ExecuteReader())
                        {
                            while (rd.Read())
                            {
                                sobe.Add(new StavkaSobe
                                {
                                    Id = Convert.ToInt32(rd["soba_id"]),
                                    Broj = rd["broj_sobe"].ToString(),
                                    Tip = rd["tip_sobe"].ToString()
                                });
                            }
                        }
                    }

                    using (MySqlCommand cmd = new MySqlCommand(upitRez, conn))
                    {
                        cmd.Parameters.AddWithValue("@pocetak", pocetak);
                        cmd.Parameters.AddWithValue("@kraj", kraj);
                        if (poTipu)
                            cmd.Parameters.AddWithValue("@tip", cmbTip.Text);

                        using (MySqlDataReader rd = cmd.ExecuteReader())
                        {
                            while (rd.Read())
                            {
                                rezervacije.Add(new StavkaRezervacije
                                {
                                    Id = Convert.ToInt32(rd["rezervacija_id"]),
                                    SobaId = Convert.ToInt32(rd["soba_id"]),
                                    Gost = rd["gost"].ToString(),
                                    Od = Convert.ToDateTime(rd["datum_od"]),
                                    Do = Convert.ToDateTime(rd["datum_do"]),
                                    Status = rd["status_rezervacije"].ToString(),
                                    Ukupno = Convert.ToDecimal(rd["ukupno"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom učitavanja kalendara: " + ex.Message, "Greška baze",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _sobe = sobe;
            kalendar.Postavi(sobe, rezervacije, _mesec);
            lblDetalji.Text = "Kliknite na rezervaciju za detalje.";
        }

        // Klik na traku prikazuje detalje rezervacije
        private void Kalendar_RezervacijaIzabrana(object sender, StavkaRezervacije r)
        {
            if (r == null)
            {
                lblDetalji.Text = "Kliknite na rezervaciju za detalje.";
                return;
            }

            StavkaSobe soba = _sobe.FirstOrDefault(s => s.Id == r.SobaId);
            string sobaTekst = soba != null ? soba.Broj + " (" + soba.Tip + ")" : "";

            lblDetalji.Text =
                "Gost: " + r.Gost + "      Soba: " + sobaTekst + "      " +
                r.Od.ToString("dd.MM.yyyy") + " - " + r.Do.ToString("dd.MM.yyyy") + "      " +
                "Status: " + r.Status + "      Ukupno: " + r.Ukupno.ToString("N2");
        }
    }
}