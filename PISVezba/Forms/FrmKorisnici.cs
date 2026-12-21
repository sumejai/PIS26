using MySql.Data.MySqlClient;
using PISVezba.Data;
using System;
using System.Data;
using System.Windows.Forms;

namespace PISVezba.Forms
{
    // Nalozi zaposlenih (samo administrator)
    public partial class FrmKorisnici : Form
    {
        private bool _spremno = false;       // da filter ne radi dok se forma učitava
        private bool _ucitavanje = false;    // da tabela ne puni polja dok se sama osvežava
        private int _izabranId = 0;          // nalog izabran u tabeli (0 = nijedan)

        public FrmKorisnici()
        {
            InitializeComponent();

            // Događaji su povezani ovde, pa ih ne povezuješ u dizajneru
            this.Load += FrmKorisnici_Load;
            btnPretrazi.Click += btnPretrazi_Click;
            btnPonisti.Click += btnPonisti_Click;
            btnDodaj.Click += btnDodaj_Click;
            btnIzmeni.Click += btnIzmeni_Click;
            btnObrisi.Click += btnObrisi_Click;
            btnOcisti.Click += btnOcisti_Click;
            txtPretraga.KeyDown += txtPretraga_KeyDown;
            cmbRolaFilter.SelectedIndexChanged += Filter_Promenjen;
            dgvKorisnici.SelectionChanged += dgvKorisnici_SelectionChanged;
        }

        private void FrmKorisnici_Load(object sender, EventArgs e)
        {
            cmbRolaFilter.SelectedIndex = 0;
            cmbRola.SelectedIndex = 0;
            UcitajKorisnike();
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

        // ---------- Učitavanje, pretraga i filter ----------

        private void UcitajKorisnike()
        {
            string upit = "SELECT korisnik_id, korisnicko_ime, rola FROM korisnik WHERE 1 = 1";
            string tekst = txtPretraga.Text.Trim();

            if (tekst != "")
                upit += " AND korisnicko_ime LIKE @tekst";
            if (cmbRolaFilter.SelectedIndex > 0)
                upit += " AND rola = @rola";
            upit += " ORDER BY korisnicko_ime";

            _ucitavanje = true;
            try
            {
                using (MySqlConnection conn = Konekcija.GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(upit, conn))
                {
                    if (tekst != "")
                        cmd.Parameters.AddWithValue("@tekst", "%" + tekst + "%");
                    if (cmbRolaFilter.SelectedIndex > 0)
                        cmd.Parameters.AddWithValue("@rola", cmbRolaFilter.Text);

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvKorisnici.DataSource = dt;
                    }
                }
                PodesiKolone();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom učitavanja naloga: " + ex.Message, "Greška baze",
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
            if (dgvKorisnici.Columns.Count == 0) return;

            dgvKorisnici.Columns["korisnik_id"].Visible = false;
            dgvKorisnici.Columns["korisnicko_ime"].HeaderText = "Korisničko ime";
            dgvKorisnici.Columns["korisnicko_ime"].FillWeight = 150;
            dgvKorisnici.Columns["rola"].HeaderText = "Uloga";
            dgvKorisnici.Columns["rola"].FillWeight = 80;
        }

        private void btnPretrazi_Click(object sender, EventArgs e)
        {
            UcitajKorisnike();
        }

        private void txtPretraga_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                UcitajKorisnike();
            }
        }

        private void Filter_Promenjen(object sender, EventArgs e)
        {
            if (_spremno)
                UcitajKorisnike();
        }

        private void btnPonisti_Click(object sender, EventArgs e)
        {
            _spremno = false;
            txtPretraga.Clear();
            cmbRolaFilter.SelectedIndex = 0;
            _spremno = true;
            UcitajKorisnike();
        }

        // ---------- Polja za unos ----------

        // Klik na red u tabeli puni polja podacima izabranog naloga (lozinka se ne prikazuje)
        private void dgvKorisnici_SelectionChanged(object sender, EventArgs e)
        {
            if (_ucitavanje) return;
            if (dgvKorisnici.CurrentRow == null || dgvKorisnici.SelectedRows.Count == 0) return;

            DataGridViewRow red = dgvKorisnici.CurrentRow;

            _izabranId = Convert.ToInt32(red.Cells["korisnik_id"].Value);
            txtKorisnik.Text = red.Cells["korisnicko_ime"].Value.ToString();
            txtLozinka.Clear();
            txtLozinka2.Clear();
            IzaberiStavku(cmbRola, red.Cells["rola"].Value.ToString());
        }

        private void OcistiPolja()
        {
            _ucitavanje = true;
            dgvKorisnici.ClearSelection();
            if (dgvKorisnici.Rows.Count > 0)
                dgvKorisnici.CurrentCell = null;
            _ucitavanje = false;

            _izabranId = 0;
            txtKorisnik.Clear();
            txtLozinka.Clear();
            txtLozinka2.Clear();
            cmbRola.SelectedIndex = 0;
        }

        private void btnOcisti_Click(object sender, EventArgs e)
        {
            OcistiPolja();
            txtKorisnik.Focus();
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
                Upozorenje("Izaberite nalog iz tabele koji želite da izmenite.");
                return;
            }
            Sacuvaj(_izabranId);
        }

        // Broj administratora, ne računajući nalog sa datim id-em
        private int BrojDrugihAdmina(MySqlConnection conn, int iskljuciId)
        {
            using (MySqlCommand cmd = new MySqlCommand(
                "SELECT COUNT(1) FROM korisnik WHERE rola = 'admin' AND korisnik_id <> @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", iskljuciId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // id = 0 dodaje novi nalog, id veći od 0 menja postojeći
        private void Sacuvaj(int id)
        {
            string ime = txtKorisnik.Text.Trim();
            string lozinka = txtLozinka.Text;
            string lozinka2 = txtLozinka2.Text;
            string rola = cmbRola.Text;

            if (ime.Length < 3)
            {
                Upozorenje("Korisničko ime mora imati najmanje 3 znaka.");
                txtKorisnik.Focus();
                return;
            }

            // Lozinka je obavezna kod novog naloga; kod izmene samo ako se menja
            bool menjaLozinku = id == 0 || lozinka != "" || lozinka2 != "";
            if (menjaLozinku)
            {
                if (lozinka.Length < 6)
                {
                    Upozorenje("Lozinka mora imati najmanje 6 znakova.");
                    txtLozinka.Focus();
                    return;
                }
                if (lozinka != lozinka2)
                {
                    Upozorenje("Lozinke se ne poklapaju.");
                    txtLozinka2.Clear();
                    txtLozinka2.Focus();
                    return;
                }
            }

            if (id > 0 && id == Sesija.KorisnikId && rola != "admin")
            {
                Upozorenje("Ne možete sebi oduzeti ulogu administratora.");
                return;
            }

            try
            {
                using (MySqlConnection conn = Konekcija.GetConnection())
                {
                    conn.Open();

                    // Korisničko ime mora biti jedinstveno (kod izmene se ne računa isti nalog)
                    using (MySqlCommand provera = new MySqlCommand(
                        "SELECT COUNT(1) FROM korisnik WHERE korisnicko_ime = @ime AND korisnik_id <> @id", conn))
                    {
                        provera.Parameters.AddWithValue("@ime", ime);
                        provera.Parameters.AddWithValue("@id", id);

                        if (Convert.ToInt32(provera.ExecuteScalar()) > 0)
                        {
                            Upozorenje("Korisničko ime je zauzeto. Izaberite drugo.");
                            txtKorisnik.Focus();
                            return;
                        }
                    }

                    // Mora ostati bar jedan administrator
                    if (id > 0 && rola != "admin" && BrojDrugihAdmina(conn, id) == 0)
                    {
                        Upozorenje("U sistemu mora ostati bar jedan administrator.");
                        return;
                    }

                    string upit;
                    if (id == 0)
                    {
                        upit = "INSERT INTO korisnik (korisnicko_ime, lozinka, rola) VALUES (@ime, @lozinka, @rola)";
                    }
                    else if (menjaLozinku)
                    {
                        upit = "UPDATE korisnik SET korisnicko_ime = @ime, lozinka = @lozinka, rola = @rola " +
                               "WHERE korisnik_id = @id";
                    }
                    else
                    {
                        upit = "UPDATE korisnik SET korisnicko_ime = @ime, rola = @rola WHERE korisnik_id = @id";
                    }

                    using (MySqlCommand cmd = new MySqlCommand(upit, conn))
                    {
                        cmd.Parameters.AddWithValue("@ime", ime);
                        cmd.Parameters.AddWithValue("@rola", rola);
                        if (id == 0 || menjaLozinku)
                            cmd.Parameters.AddWithValue("@lozinka", lozinka);
                        if (id > 0)
                            cmd.Parameters.AddWithValue("@id", id);

                        cmd.ExecuteNonQuery();
                    }
                }

                // Ako admin menja svoje ime, gornja traka se osvežava pri sledećoj prijavi
                UcitajKorisnike();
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
                Upozorenje("Izaberite nalog iz tabele koji želite da obrišete.");
                return;
            }
            if (_izabranId == Sesija.KorisnikId)
            {
                Upozorenje("Ne možete obrisati nalog sa kojim ste prijavljeni.");
                return;
            }

            DialogResult odgovor = MessageBox.Show(
                "Da li sigurno želite da obrišete nalog " + txtKorisnik.Text + "?",
                "Potvrda brisanja", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (odgovor != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection conn = Konekcija.GetConnection())
                {
                    conn.Open();

                    // Ne sme da se obriše poslednji administrator
                    if (cmbRola.Text == "admin" && BrojDrugihAdmina(conn, _izabranId) == 0)
                    {
                        Upozorenje("U sistemu mora ostati bar jedan administrator.");
                        return;
                    }

                    using (MySqlCommand cmd = new MySqlCommand(
                        "DELETE FROM korisnik WHERE korisnik_id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", _izabranId);
                        cmd.ExecuteNonQuery();
                    }
                }
                UcitajKorisnike();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom brisanja: " + ex.Message, "Greška baze",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}