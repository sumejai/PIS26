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
            this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            //FormBorderStyle = FormBorderStyle.None;
            //Bounds = Screen.FromControl(this).Bounds;

            //Load += Form1_Load;
            //Resize += FrmLogin_Resize;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LayoutPolja();
            txtUsername.Focus();
        }

        private void FrmLogin_Resize(object sender, EventArgs e)
        {
            LayoutPolja();
        }

        private void LayoutPolja()
        {
            if (pnlLoginKartica == null) return;

            pnlLoginKartica.BorderStyle = BorderStyle.None;
            pnlLoginKartica.Dock = DockStyle.Fill;

            int sirinaPolja = Math.Min(380, Math.Max(260, pnlLoginKartica.ClientSize.Width - 80));
            int x = (pnlLoginKartica.ClientSize.Width - sirinaPolja) / 2;

            int visinaBloka = 270;
            int topZaglavlja = pnlZaglavlje != null ? pnlZaglavlje.Height : 0;
            int yStart = topZaglavlja + Math.Max(24, (pnlLoginKartica.ClientSize.Height - topZaglavlja - visinaBloka) / 2);

            lblKorisnickoIme.SetBounds(x, yStart, sirinaPolja, 24);
            txtUsername.SetBounds(x, yStart + 28, sirinaPolja, 34);

            lblLozinka.SetBounds(x, yStart + 76, sirinaPolja, 24);
            txtPassword.SetBounds(x, yStart + 104, sirinaPolja, 34);

            int razmak = 12;
            int dugmeW = (sirinaPolja - razmak) / 2;
            btnLogin.SetBounds(x, yStart + 158, dugmeW, 44);
            btnCancel.SetBounds(x + dugmeW + razmak, yStart + 158, dugmeW, 44);

            linkLabelRegister.SetBounds(x, yStart + 216, sirinaPolja, 26);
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
                                Sesija.Ocisti();
                                txtUsername.Clear();
                                this.FormBorderStyle = FormBorderStyle.None;
                                this.Bounds = Screen.FromControl(this).Bounds;
                                this.Show();
                                LayoutPolja();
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