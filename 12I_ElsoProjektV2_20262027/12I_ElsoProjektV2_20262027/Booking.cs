using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static _12I_ElsoProjektV2_20262027.Guest;
using static _12I_ElsoProjektV2_20262027.Room;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _12I_ElsoProjektV2_20262027
{
    public partial class Booking : Form
    {
        public class Bookings
        {
            public int id { get; set; }
            public string vendeg { get; set; }
            public int szoba { get; set; }
            public DateTime erkezes { get; set; }
            public DateTime tavozas { get; set; }
            public int vendegek { get; set; }
            public string aktiv { get; set; }
            public int ejszakak { get; set; }
            public int osszeg { get; set; }

            public override string ToString()
            {
                string erkezesStr = this.erkezes.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                string tavozasStr = this.tavozas.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

                return $"{this.id};{this.vendeg};{this.szoba};{erkezesStr};{tavozasStr};{this.vendegek};{this.aktiv};{this.ejszakak};{this.osszeg}";
            }
        }

        private BindingList<Bookings> foglalasok = new BindingList<Bookings>();

        public Booking()
        {
            InitializeComponent();
        }

        private void Booking_Load(object sender, EventArgs e)
        {
            cBAllapot.SelectedItem = "Aktív";

            if (!File.Exists("Booking.csv"))
            {
                StreamWriter sw = new StreamWriter("Booking.csv", false, Encoding.UTF8);
                sw.WriteLine("id;vendeg;szoba;erkezes;tavozas;vendegek;aktiv;ejszakak;osszeg");
                sw.Close();
            }

            string[] sorok = File.ReadAllLines("Booking.csv", Encoding.UTF8);

            for (int i = 1; i < sorok.Length; i++)
            {
                string[] darabok = sorok[i].Split(';');

                if (darabok.Length == 9)
                {
                    Bookings f = new Bookings();
                    f.id = int.Parse(darabok[0]);
                    f.vendeg = darabok[1];
                    f.szoba = int.Parse(darabok[2]);
                    f.erkezes = DateTime.ParseExact(darabok[3], "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    f.tavozas = DateTime.ParseExact(darabok[4], "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    f.vendegek = int.Parse(darabok[5]);
                    f.aktiv = darabok[6];
                    f.ejszakak = int.Parse(darabok[7]);
                    f.osszeg = int.Parse(darabok[8]);

                    foglalasok.Add(f);
                }
            }

            dataGridView1.DataSource = foglalasok;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnVisszaAFooldalra_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnKereses_Click(object sender, EventArgs e)
        {
            BindingList<Bookings> talalatok = new BindingList<Bookings>();
            foreach (Bookings f in foglalasok)
            {
                if (f.vendeg.Contains(txtbxKereses.Text) || f.szoba.ToString().Contains(txtbxKereses.Text))
                {
                    talalatok.Add(f);
                }
            }

            if (talalatok.Count == 0)
            {
                MessageBox.Show("Nem található ilyen foglalás.");
                dataGridView1.DataSource = foglalasok;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.ReadOnly = true;
            }
            else
            {
                dataGridView1.DataSource = talalatok;
            }
        }

        private void Mentes()
        {
            StreamWriter sw = new StreamWriter("Booking.csv", false, Encoding.UTF8);

            sw.WriteLine("id;vendeg;szoba;erkezes;tavozas;vendegek;aktiv;ejszakak;osszeg");

            foreach (Bookings f in foglalasok)
            {
                sw.WriteLine(f.ToString());
            }

            sw.Close();
        }

        private void btnMerzokKiuritese_Click(object sender, EventArgs e)
        {
            txtbxNev.Text = "";
            txtbxSzoba.Text = "";
            dTPErkezes.Value = DateTime.Now;
            dTPTavozas.Value = DateTime.Now;
            nUPVendegek.Value = 1;
            cBAllapot.SelectedItem = "Aktív";
            lblAr.Text = "0 Ft";
        }

        private void lblAr_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Bookings kijelolt = dataGridView1.Rows[e.RowIndex].DataBoundItem as Bookings;
            if (kijelolt == null) return;

            txtbxNev.Text = kijelolt.vendeg;
            txtbxSzoba.Text = kijelolt.szoba.ToString();
            dTPErkezes.Value = kijelolt.erkezes;
            dTPTavozas.Value = kijelolt.tavozas;
            nUPVendegek.Value = kijelolt.vendegek;
            cBAllapot.Text = kijelolt.aktiv;
            lblAr.Text = kijelolt.osszeg.ToString("N0") + " Ft";
        }

        private void btnFoglalasTorlese_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                Bookings f = (Bookings)dataGridView1.CurrentRow.DataBoundItem;

                if (MessageBox.Show("Biztosan törli ezt a foglalást?",
                    "Törlés", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    foglalasok.Remove(f);
                    Mentes();

                    dataGridView1.DataSource = foglalasok;
                }
            }
            else
            {
                MessageBox.Show("Válasszon ki egy foglalást.");
            }
        }

        private Bookings Adatok()
        {
            if (txtbxNev.Text.Contains(";") || txtbxSzoba.Text.Contains(";"))
            {
                MessageBox.Show("Pontosvessző nem használható.");
                return null;
            }

            int ejszakak = (dTPTavozas.Value.Date - dTPErkezes.Value.Date).Days;
            if (ejszakak < 1)
            {
                ejszakak = 1;
            }

            Bookings f = new Bookings();
            f.vendeg = txtbxNev.Text;
            f.szoba = int.Parse(txtbxSzoba.Text);
            f.erkezes = dTPErkezes.Value;
            f.tavozas = dTPTavozas.Value;
            f.vendegek = (int)nUPVendegek.Value;
            f.aktiv = cBAllapot.Text;
            f.ejszakak = ejszakak;
            f.osszeg = ArKiszamitasa();

            return f;
        }

        private void btnFoglalasModositasa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Válasszon ki egy foglalást.");
                return;
            }

            if (dTPErkezes.Value.Date > dTPTavozas.Value.Date)
            {
                MessageBox.Show("A távozás dátuma nem lehet korábbi, mint az érkezés dátuma.");
                return;
            }

            Bookings f = (Bookings)dataGridView1.CurrentRow.DataBoundItem;
            Bookings uj = Adatok();

            if (uj == null)
            {
                return;
            }

            f.vendeg = uj.vendeg;
            f.szoba = uj.szoba;
            f.erkezes = uj.erkezes;
            f.tavozas = uj.tavozas;
            f.vendegek = uj.vendegek;
            f.aktiv = uj.aktiv;
            f.ejszakak = uj.ejszakak;
            f.osszeg = uj.osszeg;

            Mentes();

            dataGridView1.DataSource = foglalasok;
            foglalasok.ResetBindings();
            lblAr.Text = f.osszeg.ToString("N0") + " Ft";

            MessageBox.Show("Foglalás módosítva.");
        }

        private void btnFoglalasHozzaadas_Click(object sender, EventArgs e)
        {
            if (txtbxNev.Text == "" || txtbxSzoba.Text == "" || dTPErkezes.Value == DateTime.MinValue || dTPTavozas.Value == DateTime.MinValue || cBAllapot.Text == "")
            {
                MessageBox.Show("Kérem töltse ki az összes mezőt");
            }
            else if (dTPErkezes.Value.Date > dTPTavozas.Value.Date)
            {
                MessageBox.Show("A távozás dátuma nem lehet korábbi, mint az érkezés dátuma.");
            }
            else
            {
                int ejszakak = (dTPTavozas.Value.Date - dTPErkezes.Value.Date).Days;
                if (ejszakak < 1)
                {
                    ejszakak = 1;
                }

                int ar = ArKiszamitasa();

                Bookings v = new Bookings();
                v.id = foglalasok.Count + 1;
                v.vendeg = txtbxNev.Text;
                v.szoba = int.Parse(txtbxSzoba.Text);
                v.erkezes = dTPErkezes.Value;
                v.tavozas = dTPTavozas.Value;
                v.vendegek = (int)nUPVendegek.Value;
                v.aktiv = cBAllapot.Text;
                v.ejszakak = ejszakak;
                v.osszeg = ar;

                foglalasok.Add(v);
                Mentes();

                lblAr.Text = ar.ToString("N0") + " Ft";
                MessageBox.Show("Foglalás sikeresen hozzáadva!");
            }
        }

        private void txtbxKereses_TextChanged(object sender, EventArgs e)
        {

        }

        private int ArKiszamitasa()
        {
            int szoba;
            if (!int.TryParse(txtbxSzoba.Text, out szoba))
            {
                return 0;
            }

            int ejszakak = (dTPTavozas.Value.Date - dTPErkezes.Value.Date).Days;

            if (ejszakak < 1)
            {
                ejszakak = 1;
            }

            int szobaAr = 0;

            if (File.Exists("Room.csv"))
            {
                string[] sorok = File.ReadAllLines("Room.csv", Encoding.UTF8);

                for (int i = 1; i < sorok.Length; i++)
                {
                    string[] darabok = sorok[i].Split(';');

                    if (darabok.Length >= 4)
                    {
                        int aktualisSzoba;
                        if (int.TryParse(darabok[0], out aktualisSzoba) && aktualisSzoba == szoba)
                        {
                            int.TryParse(darabok[3], out szobaAr);
                            break;
                        }
                    }
                }
            }

            return ejszakak * szobaAr;
        }

        private void FrissitArKijelzest()
        {
            int szoba;
            if (int.TryParse(txtbxSzoba.Text, out szoba))
            {
                int ar = ArKiszamitasa();
                lblAr.Text = ar.ToString("N0") + " Ft";
            }
            else
            {
                lblAr.Text = "0 Ft";
            }
        }

        private void txtbxSzoba_TextChanged(object sender, EventArgs e)
        {
            FrissitArKijelzest();
        }

        private void dTPErkezes_ValueChanged(object sender, EventArgs e)
        {
            FrissitArKijelzest();
        }

        private void dTPTavozas_ValueChanged(object sender, EventArgs e)
        {
            FrissitArKijelzest();
        }
    }
}