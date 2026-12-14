using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static _12I_ElsoProjektV2_20262027.Guest;
using static _12I_ElsoProjektV2_20262027.Room;

namespace _12I_ElsoProjektV2_20262027
{
    public partial class Guest : Form
    {
        public class Guests
        {
            public int id { get; set; }
            public string nev { get; set; }
            public string telefon { get; set; }
            public string email { get; set; }

            public string ToString()
            {
                return this.id + ";" + this.nev + ";" + this.telefon + ";" + this.email;
            }
        }

        public Guest()
        {
            InitializeComponent();
        }

        private BindingList<Guests> guests = new BindingList<Guests>();

        private void Guest_Load(object sender, EventArgs e)
        {
            string[] sorok = File.ReadAllLines("Guest.csv");
            for (int i = 1; i < sorok.Length; i++)
            {
                string[] darabok = sorok[i].Split(';');
                Guests v = new Guests();
                v.id = int.Parse(darabok[0]);
                v.nev = darabok[1];
                v.telefon = darabok[2];
                v.email = darabok[3];
                guests.Add(v);
            }

            dataGridView1.DataSource = guests;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void Mentes()
        {
            StreamWriter sw = new StreamWriter("Guest.csv", false, Encoding.UTF8);

            sw.WriteLine("id;nev;telefonszam;email");

            foreach (Guests g in guests)
            {
                sw.WriteLine(g.ToString());
            }

            sw.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Guests kijelolt = dataGridView1.Rows[e.RowIndex].DataBoundItem as Guests;
            if (kijelolt == null) return;

            txtbxNev.Text = kijelolt.nev;
            txtbxTelefon.Text = kijelolt.telefon;
            txtbxEmail.Text = kijelolt.email;
        }

        private void btnKereses_Click(object sender, EventArgs e)
        {
            BindingList<Guests> talalatok = new BindingList<Guests>();
            foreach (Guests v in guests)
            {
                if (v.nev.Contains(txtbxKereses.Text) || v.telefon.Contains(txtbxKereses.Text) || v.email.Contains(txtbxKereses.Text))
                {
                    talalatok.Add(v);
                }
            }

            if (talalatok.Count == 0)
            {
                MessageBox.Show("Nem található ilyen vendég.");
                dataGridView1.DataSource = guests;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.ReadOnly = true;
            }
            else
            {
                dataGridView1.DataSource = talalatok;
            }
        }

        private void btnVisszaAFooldalra_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnVendegHozzaadas_Click(object sender, EventArgs e)
        {
            if (txtbxNev.Text == "" || txtbxTelefon.Text == "" || txtbxEmail.Text == "")
            {
                MessageBox.Show("Kérem töltse ki az összes mezőt");
            }
            else
            {
                Guests v = new Guests();
                v.id = guests.Count + 1;
                v.nev = txtbxNev.Text;
                v.telefon = txtbxTelefon.Text;
                v.email = txtbxEmail.Text;
                guests.Add(v);
                StreamWriter sw = new StreamWriter("vendegek.csv", false, Encoding.UTF8);
                sw.WriteLine(v.ToString());
                sw.Close();

                MessageBox.Show($"Vendég sikeresen hozzáadva!");

                Mentes();
            }
        }

        private void btnVendegTorlese_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                Guests v = (Guests)dataGridView1.CurrentRow.DataBoundItem;

                if (MessageBox.Show("Biztosan törli ezt a vendéget?",
                    "Törlés", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    guests.Remove(v);
                    Mentes();

                    dataGridView1.DataSource = guests;
                }
            }
            else
            {
                MessageBox.Show("Válasszon ki egy vendéget.");
            }
        }

        private void btnVendegModositasa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Válasszon ki egy vendéget.");
                return;
            }

            if (txtbxNev.Text == "" || txtbxTelefon.Text == "" || txtbxEmail.Text == "")
            {
                MessageBox.Show("Kérem töltse ki az összes mezőt");
                return;
            }

            Guests v = (Guests)dataGridView1.CurrentRow.DataBoundItem;
            Guests uj = Adatok();

            if (uj == null)
            {
                return;
            }

            v.nev = uj.nev;
            v.telefon = uj.telefon;
            v.email = uj.email;

            Mentes();

            dataGridView1.DataSource = guests;
            guests.ResetBindings();

            MessageBox.Show("Vendég módosítva.");
        }

        private Guests Adatok()
        {
            string nev;
            string telefon;
            string email;

            if (txtbxNev.Text.Contains(";") ||
                txtbxTelefon.Text.Contains(";") ||
                txtbxEmail.Text.Contains(";"))
            {
                MessageBox.Show("Pontosvessző nem használható.");
                return null;
            }

            Guests v = new Guests();

            v.id = guests.Count + 1;
            v.nev = txtbxNev.Text;
            v.telefon = txtbxTelefon.Text;
            v.email = txtbxEmail.Text;

            return v;
        }

        private void txtbxKereses_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnMerzokKiuritese_Click(object sender, EventArgs e)
        {
            txtbxNev.Text = "";
            txtbxTelefon.Text = "";
            txtbxEmail.Text = "";
        }
    }
}
