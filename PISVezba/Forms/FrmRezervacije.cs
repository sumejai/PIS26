using MySql.Data.MySqlClient;
using PISVezba.Data;
using System;
using System.Data;
using System.Windows.Forms;

namespace PISVezba.Forms
{
    // Upravljanje rezervacijama (administrator i osoblje)
    public partial class FrmRezervacije : Form
    {
        private bool _spremno = false;       // da filter ne radi dok se forma učitava
        private bool _ucitavanje = false;    // da tabela i liste ne pune polja dok se same osvežavaju
        private int _izabranId = 0;          // rezervacija izabrana u tabeli (0 = nijedna)

        public FrmRezervacije()
        {
            InitializeComponent();

            // Događaji su povezani ovde, pa ih ne povezuješ u dizajneru
            this.Load += FrmRezervacije_Load;
            btnPretrazi.Click += btnPretrazi_Click;
            btnPonisti.Click += btnPonisti_Click;
            btnDodaj.Click += btnDodaj_Click;
            btnIzmeni.Click += btnIzmeni_Click;
            btnObrisi.Click += btnObrisi_Click;
            btnOcisti.Click += btnOcisti_Click;
            txtPretraga.KeyDown += txtPretraga_KeyDown;
            cmbStatus.SelectedIndexChanged += Filter_Promenjen;
            dgvRezervacije.SelectionChanged += dgvRezervacije_SelectionChanged;
            cmbSoba.SelectedIndexChanged += Ukupno_Promenjeno;
            dtpOd.ValueChanged += Ukupno_Promenjeno;
            dtpDo.ValueChanged += Ukupno_Promenjeno;
        }

        private void FrmRezervacije_Load(object sender, EventArgs e)
        {
            cmbStatus.SelectedIndex = 0;
            cmbStatusUnos.SelectedIndex = 0;
            UcitajListe();
            UcitajRezervacije();
            _spremno = true;
        }

        private void Upozorenje(string poruka)
        {
            MessageBox.Show(poruka, "Upozorenje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Bira stavku u ComboBox-u; ako je nema u listi, dodaje je
        private void IzaberiStavku(ComboBox cmb, string vrednost)
        {
            int index = cmb.Items.IndexOf(vrednost);
            if (index < 0)
            {
                cmb.Items.Add(vrednost);
                index = cmb.Items.Count - 1;
            }
            cmb.SelectedIndex = index;
        }

        // ---------- Liste gostiju i soba ----------

        private void UcitajListe()
        {
            _ucitavanje = true;
            try
            {
                using (MySqlConnection conn = Konekcija.GetConnection())
                {
                    conn.Open();

                    DataTable gosti = new DataTable();
                    using (MySqlDataAdapter da = new MySqlDataAdapter(
                        "SELECT gost_id, CONCAT(ime, ' ', prezime) AS naziv FROM gost ORDER BY prezime, ime", conn))
                    {
                        da.Fill(gosti);
                    }
                    cmbGost.DisplayMember = "naziv";
                    cmbGost.ValueMember = "gost_id";
                    cmbGost.DataSource = gosti;

                    DataTable sobe = new DataTable();
                    using (MySqlDataAdapter da = new MySqlDataAdapter(
                        "SELECT soba_id, CONCAT(broj_sobe, ' - ', tip_sobe) AS naziv, cena_po_noci " +
                        "FROM soba ORDER BY broj_sobe", conn))
                    {
                        da.Fill(sobe);
                    }
                    cmbSoba.DisplayMember = "naziv";
                    cmbSoba.ValueMember = "soba_id";
                    cmbSoba.DataSource = sobe;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom učitavanja gostiju i soba: " + ex.Message, "Greška baze",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _ucitavanje = false;
            }
        }

        // ---------- Učitavanje, pretraga i filter ----------

        private void UcitajRezervacije()
        {
            string upit =
                "SELECT r.rezervacija_id, r.gost_id, r.soba_id, " +
                "CONCAT(g.ime, ' ', g.prezime) AS gost, s.broj_sobe, " +
                "r.datum_od, r.datum_do, " +
                "DATEDIFF(r.datum_do, r.datum_od) * s.cena_po_noci AS ukupno, " +
                "r.status_rezervacije " +
                "FROM rezervacija r " +
                "JOIN gost g ON g.gost_id = r.gost_id " +
                "JOIN soba s ON s.soba_id = r.soba_id " +
                "WHERE 1 = 1";

            string tekst = txtPretraga.Text.Trim();

            // Pretraga po imenu, prezimenu, oba zajedno ili broju sobe
            if (tekst != "")
                upit += " AND (g.ime LIKE @tekst OR g.prezime LIKE @tekst " +
                        "OR CONCAT(g.ime, ' ', g.prezime) LIKE @tekst " +
                        "OR CONCAT(g.prezime, ' ', g.ime) LIKE @tekst " +
                        "OR CAST(s.broj_sobe AS CHAR) LIKE @tekst)";
            if (cmbStatus.SelectedIndex > 0)
                upit += " AND r.status_rezervacije = @status";
            upit += " ORDER BY r.datum_od DESC, r.rezervacija_id DESC";

            _ucitavanje = true;
            try
            {
                using (MySqlConnection conn = Konekcija.GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(upit, conn))
                {
                    if (tekst != "")
                        cmd.Parameters.AddWithValue("@tekst", "%" + tekst + "%");
                    if (cmbStatus.SelectedIndex > 0)
                        cmd.Parameters.AddWithValue("@status", cmbStatus.Text);

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvRezervacije.DataSource = dt;
                    }
                }
                PodesiKolone();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom učitavanja rezervacija: " + ex.Message, "Greška baze",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _ucitavanje = false;
            }

            OcistiPolja();
        }

        private void PodesiKolone()
        {
            if (dgvRezervacije.Columns.Count == 0) return;

            dgvRezervacije.Columns["rezervacija_id"].Visible = false;
            dgvRezervacije.Columns["gost_id"].Visible = false;
            dgvRezervacije.Columns["soba_id"].Visible = false;

            dgvRezervacije.Columns["gost"].HeaderText = "Gost";
            dgvRezervacije.Columns["gost"].FillWeight = 150;
            dgvRezervacije.Columns["broj_sobe"].HeaderText = "Soba";
            dgvRezervacije.Columns["broj_sobe"].FillWeight = 55;
            dgvRezervacije.Columns["datum_od"].HeaderText = "Od";
            dgvRezervacije.Columns["datum_od"].DefaultCellStyle.Format = "dd.MM.yyyy";
            dgvRezervacije.Columns["datum_od"].FillWeight = 95;
            dgvRezervacije.Columns["datum_do"].HeaderText = "Do";
            dgvRezervacije.Columns["datum_do"].DefaultCellStyle.Format = "dd.MM.yyyy";
            dgvRezervacije.Columns["datum_do"].FillWeight = 95;
            dgvRezervacije.Columns["ukupno"].HeaderText = "Ukupno";
            dgvRezervacije.Columns["ukupno"].DefaultCellStyle.Format = "N2";
            dgvRezervacije.Columns["ukupno"].FillWeight = 85;
            dgvRezervacije.Columns["status_rezervacije"].HeaderText = "Status";
            dgvRezervacije.Columns["status_rezervacije"].FillWeight = 85;
        }

        private void btnPretrazi_Click(object sender, EventArgs e)
        {
            UcitajRezervacije();
        }

        private void txtPretraga_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                UcitajRezervacije();
            }
        }

        // Filtriranje čim se promeni izbor statusa
        private void Filter_Promenjen(object sender, EventArgs e)
        {
            if (_spremno)
                UcitajRezervacije();
        }

        private void btnPonisti_Click(object sender, EventArgs e)
        {
            _spremno = false;
            txtPretraga.Clear();
            cmbStatus.SelectedIndex = 0;
            _spremno = true;
            UcitajRezervacije();
        }

        // ---------- Polja za unos ----------

        // Klik na red u tabeli puni polja podacima izabrane rezervacije
        private void dgvRezervacije_SelectionChanged(object sender, EventArgs e)
        {
            if (_ucitavanje) return;
            if (dgvRezervacije.CurrentRow == null || dgvRezervacije.SelectedRows.Count == 0) return;

            DataGridViewRow red = dgvRezervacije.CurrentRow;

            _izabranId = Convert.ToInt32(red.Cells["rezervacija_id"].Value);

            _ucitavanje = true;
            cmbGost.SelectedValue = red.Cells["gost_id"].Value;
            cmbSoba.SelectedValue = red.Cells["soba_id"].Value;
            dtpOd.Value = Convert.ToDateTime(red.Cells["datum_od"].Value);
            dtpDo.Value = Convert.ToDateTime(red.Cells["datum_do"].Value);
            IzaberiStavku(cmbStatusUnos, red.Cells["status_rezervacije"].Value.ToString());
            _ucitavanje = false;

            IzracunajUkupno();
        }

        private void OcistiPolja()
        {
            _ucitavanje = true;
            dgvRezervacije.ClearSelection();
            if (dgvRezervacije.Rows.Count > 0)
                dgvRezervacije.CurrentCell = null;

            _izabranId = 0;
            if (cmbGost.Items.Count > 0) cmbGost.SelectedIndex = 0;
            if (cmbSoba.Items.Count > 0) cmbSoba.SelectedIndex = 0;
            dtpOd.Value = DateTime.Today;
            dtpDo.Value = DateTime.Today.AddDays(1);
            cmbStatusUnos.SelectedIndex = 0;
            _ucitavanje = false;

            IzracunajUkupno();
        }

        private void btnOcisti_Click(object sender, EventArgs e)
        {
            OcistiPolja();
        }

        // Ukupna cena = broj noći x cena sobe po noći
        private void Ukupno_Promenjeno(object sender, EventArgs e)
        {
            if (!_ucitavanje)
                IzracunajUkupno();
        }

        private void IzracunajUkupno()
        {
            DataRowView soba = cmbSoba.SelectedItem as DataRowView;
            if (soba == null)
            {
                lblUkupno.Text = "Ukupno: 0,00";
                return;
            }

            int noci = (dtpDo.Value.Date - dtpOd.Value.Date).Days;
            if (noci < 0) noci = 0;

            decimal cena = Convert.ToDecimal(soba["cena_po_noci"]);
            lblUkupno.Text = "Ukupno: " + (noci * cena).ToString("N2") + " (" + noci + " noći)";
        }

        // ---------- Dodavanje, izmena, brisanje ----------

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            Sacuvaj(0);
        }

        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (_izabranId == 0)
            {
                Upozorenje("Izaberite rezervaciju iz tabele koju želite da izmenite.");
                return;
            }
            Sacuvaj(_izabranId);
        }

        // id = 0 dodaje novu rezervaciju, id veći od 0 menja postojeću
        private void Sacuvaj(int id)
        {
            if (cmbGost.SelectedValue == null)
            {
                Upozorenje("Izaberite gosta.");
                return;
            }
            if (cmbSoba.SelectedValue == null)
            {
                Upozorenje("Izaberite sobu.");
                return;
            }

            DateTime od = dtpOd.Value.Date;
            DateTime doDatuma = dtpDo.Value.Date;

            if (doDatuma <= od)
            {
                Upozorenje("Datum odlaska mora biti posle datuma dolaska.");
                dtpDo.Focus();
                return;
            }

            int gostId = Convert.ToInt32(cmbGost.SelectedValue);
            int sobaId = Convert.ToInt32(cmbSoba.SelectedValue);
            string status = cmbStatusUnos.Text;

            try
            {
                using (MySqlConnection conn = Konekcija.GetConnection())
                {
                    conn.Open();

                    // Otkazana rezervacija ne zauzima sobu, pa se za nju ne proverava zauzetost
                    if (!string.Equals(status, "Otkazana", StringComparison.OrdinalIgnoreCase))
                    {
                        const string proveraUpit =
                            "SELECT COUNT(1) FROM rezervacija " +
                            "WHERE soba_id = @soba AND rezervacija_id <> @id " +
                            "AND status_rezervacije <> 'Otkazana' " +
                            "AND @od < datum_do AND @do > datum_od";

                        using (MySqlCommand provera = new MySqlCommand(proveraUpit, conn))
                        {
                            provera.Parameters.AddWithValue("@soba", sobaId);
                            provera.Parameters.AddWithValue("@id", id);
                            provera.Parameters.AddWithValue("@od", od);
                            provera.Parameters.AddWithValue("@do", doDatuma);

                            if (Convert.ToInt32(provera.ExecuteScalar()) > 0)
                            {
                                Upozorenje("Soba je već zauzeta u izabranom periodu.");
                                return;
                            }
                        }
                    }

                    string upit = id == 0
                        ? "INSERT INTO rezervacija (gost_id, soba_id, datum_od, datum_do, status_rezervacije) " +
                          "VALUES (@gost, @soba, @od, @do, @status)"
                        : "UPDATE rezervacija SET gost_id = @gost, soba_id = @soba, datum_od = @od, " +
                          "datum_do = @do, status_rezervacije = @status WHERE rezervacija_id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(upit, conn))
                    {
                        cmd.Parameters.AddWithValue("@gost", gostId);
                        cmd.Parameters.AddWithValue("@soba", sobaId);
                        cmd.Parameters.AddWithValue("@od", od);
                        cmd.Parameters.AddWithValue("@do", doDatuma);
                        cmd.Parameters.AddWithValue("@status", status);
                        if (id > 0)
                            cmd.Parameters.AddWithValue("@id", id);

                        cmd.ExecuteNonQuery();
                    }
                }

                UcitajRezervacije();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom čuvanja: " + ex.Message, "Greška baze",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (_izabranId == 0)
            {
                Upozorenje("Izaberite rezervaciju iz tabele koju želite da obrišete.");
                return;
            }

            DialogResult odgovor = MessageBox.Show(
                "Da li sigurno želite da obrišete izabranu rezervaciju?\n\n" +
                "Brisanjem rezervacije brišu se i njena plaćanja i recenzije.",
                "Potvrda brisanja", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (odgovor != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection conn = Konekcija.GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(
                    "DELETE FROM rezervacija WHERE rezervacija_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", _izabranId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                UcitajRezervacije();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom brisanja: " + ex.Message, "Greška baze",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}