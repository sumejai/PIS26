using MySql.Data.MySqlClient;
using PISVezba.Data;
using PISVezba.Forms;
using System;
using System.Windows.Forms;

namespace PISVezba
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            linkLabelRegister.Visible = false;
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string korisnickoIme = txtUsername.Text.Trim();
            string lozinka = txtPassword.Text;

            if (string.IsNullOrEmpty(korisnickoIme) || string.IsNullOrEmpty(lozinka))
            {
                MessageBox.Show("Unesite korisničko ime i lozinku.", "Upozorenje",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            const string upit =
                "SELECT korisnik_id, korisnicko_ime, rola " +
                "FROM korisnik " +
                "WHERE korisnicko_ime = @ime AND lozinka = @lozinka " +
                "LIMIT 1";

            try
            {
                using (MySqlConnection conn = Konekcija.GetConnection())
                using (MySqlCommand cmd = new MySqlCommand(upit, conn))
                {
                    cmd.Parameters.Add("@ime", MySqlDbType.VarChar, 50).Value = korisnickoIme;
                    cmd.Parameters.Add("@lozinka", MySqlDbType.VarChar, 255).Value = lozinka;

                    conn.Open();
                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            string rola = r["rola"]?.ToString().Trim().ToLowerInvariant() ?? "";

                            if (rola != "admin" && rola != "osoblje")
                            {
                                MessageBox.Show("Korisnički nalog nema dodeljenu važeću rolu.", "Greška",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            Sesija.KorisnikId = Convert.ToInt32(r["korisnik_id"]);
                            Sesija.KorisnickoIme = r["korisnicko_ime"].ToString();
                            Sesija.Rola = rola;

                            txtPassword.Clear();

                            FrmMain frmMain = new FrmMain();
                            frmMain.FormClosed += (s, args) =>
                            {
                                Sesija.Ocisti(); // ako imaš metodu za reset sesije
                                txtUsername.Clear();
                                this.Show();
                                txtUsername.Focus();
                            };

                            frmMain.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Pogrešno korisničko ime ili lozinka.", "Greška",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            txtPassword.Clear();
                            txtPassword.Focus();
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Greška MySQL baze: " + ex.Message,
                    "Greška baze", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Neočekivana greška prilikom prijave: " + ex.Message,
                    "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void linkLabelRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmRegister frmRegister = new FrmRegister();
            frmRegister.Show();
            this.Hide();
        }
    }
}