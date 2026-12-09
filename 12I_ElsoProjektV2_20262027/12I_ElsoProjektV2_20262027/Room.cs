using System;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace _12I_ElsoProjektV2_20262027
{
    public partial class Room : Form
    {
        public class Rooms
        {
            public int szobaszam { get; set; }
            public string tipus { get; set; }
            public int ferohely { get; set; }
            public decimal ar { get; set; }
            public string felszereltseg { get; set; }
            public bool aktiv { get; set; }

            public override string ToString()
            {
                return this.szobaszam + ";" + this.tipus + ";" +
                    this.ferohely + ";" + this.ar + ";" +
                    this.felszereltseg + ";" + this.aktiv;
            }
        }

        private BindingList<Rooms> rooms = new BindingList<Rooms>();

        public Room()
        {
            InitializeComponent();
        }

        private void Room_Load(object sender, EventArgs e)
        {
            if (!File.Exists("Room.csv"))
            {
                StreamWriter sw = new StreamWriter("Room.csv", false, Encoding.UTF8);
                sw.WriteLine("szobaszam;tipus;ferohely;ar;felszereltseg;aktiv");
                sw.Close();
            }

            string[] sorok = File.ReadAllLines("Room.csv");

            for (int i = 1; i < sorok.Length; i++)
            {
                string[] darabok = sorok[i].Split(';');

                if (darabok.Length == 6)
                {
                    Rooms sz = new Rooms();
                    sz.szobaszam = int.Parse(darabok[0]);
                    sz.tipus = darabok[1];
                    sz.ferohely = int.Parse(darabok[2]);
                    sz.ar = decimal.Parse(darabok[3]);
                    sz.felszereltseg = darabok[4];
                    sz.aktiv = bool.Parse(darabok[5]);

                    rooms.Add(sz);
                }
            }

            dataGridView1.DataSource = rooms;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnHozzaad_Click(object sender, EventArgs e)
        {
            Rooms sz = Adatok();

            if (sz == null)
            {
                return;
            }

            foreach (Rooms s in rooms)
            {
                if (s.szobaszam == sz.szobaszam)
                {
                    MessageBox.Show("Ez a szoba már létezik.");
                    return;
                }
            }

            rooms.Add(sz);
            Mentes();

            dataGridView1.DataSource = rooms;
            MessageBox.Show("Szoba hozzáadva.");
        }

        private void btnKereses_Click(object sender, EventArgs e)
        {
            BindingList<Rooms> talalatok = new BindingList<Rooms>();

            foreach (Rooms sz in rooms)
            {
                if ((txtbxSzobaszamKereses.Text == "" ||
                    sz.szobaszam.ToString() == txtbxSzobaszamKereses.Text) &&
                    (txtbxTipusKereses.Text == "" ||
                    sz.tipus.ToLower() == txtbxTipusKereses.Text.ToLower()) &&
                    (txtbxFerohelyKereses.Text == "" ||
                    sz.ferohely.ToString() == txtbxFerohelyKereses.Text))
                {
                    talalatok.Add(sz);
                }
            }

            if (talalatok.Count == 0)
            {
                MessageBox.Show("Nem található ilyen szoba.");
            }

            dataGridView1.DataSource = talalatok;
        }

        private void btnListazas_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = rooms;
        }

        private void btnSzobaTorlese_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                Rooms sz = (Rooms)dataGridView1.CurrentRow.DataBoundItem;

                if (MessageBox.Show("Biztosan törli a szobát?",
                    "Törlés", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    rooms.Remove(sz);
                    Mentes();

                    dataGridView1.DataSource = rooms;
                }
            }
            else
            {
                MessageBox.Show("Válasszon ki egy szobát.");
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Rooms sz = (Rooms)dataGridView1.Rows[e.RowIndex].DataBoundItem;

                txtbxSzobaszam.Text = sz.szobaszam.ToString();
                txtbxTipus.Text = sz.tipus;
                txtbxFerohely.Text = sz.ferohely.ToString();
                txtbxAr.Text = sz.ar.ToString();
                txtbxFelszereltseg.Text = sz.felszereltseg;
                chkAktiv.Checked = sz.aktiv;
            }
        }

        private void btnSzobaModositasa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Válasszon ki egy szobát.");
                return;
            }

            Rooms sz = (Rooms)dataGridView1.CurrentRow.DataBoundItem;
            Rooms uj = Adatok();

            if (uj == null)
            {
                return;
            }

            if (sz.szobaszam != uj.szobaszam)
            {
                MessageBox.Show("A szobaszám nem módosítható.");
                return;
            }

            sz.tipus = uj.tipus;
            sz.ferohely = uj.ferohely;
            sz.ar = uj.ar;
            sz.felszereltseg = uj.felszereltseg;
            sz.aktiv = uj.aktiv;

            Mentes();

            dataGridView1.DataSource = rooms;
            rooms.ResetBindings();

            MessageBox.Show("Szoba módosítva.");
        }

        private Rooms Adatok()
        {
            int szobaszam;
            int ferohely;
            decimal ar;

            if (!int.TryParse(txtbxSzobaszam.Text, out szobaszam) ||
                !int.TryParse(txtbxFerohely.Text, out ferohely) ||
                !decimal.TryParse(txtbxAr.Text, out ar))
            {
                MessageBox.Show("Hibás adatok.");
                return null;
            }

            if (szobaszam <= 0 || ferohely <= 0 || ar <= 0 ||
                txtbxTipus.Text.Trim() == "" ||
                txtbxFelszereltseg.Text.Trim() == "")
            {
                MessageBox.Show("Kérem helyesen töltse ki a mezőket.");
                return null;
            }

            if (txtbxTipus.Text.Contains(";") ||
                txtbxFelszereltseg.Text.Contains(";"))
            {
                MessageBox.Show("Pontosvessző nem használható.");
                return null;
            }

            Rooms sz = new Rooms();

            sz.szobaszam = szobaszam;
            sz.tipus = txtbxTipus.Text;
            sz.ferohely = ferohely;
            sz.ar = ar;
            sz.felszereltseg = txtbxFelszereltseg.Text;
            sz.aktiv = chkAktiv.Checked;

            return sz;
        }

        private void Mentes()
        {
            StreamWriter sw = new StreamWriter("Room.csv", false, Encoding.UTF8);

            sw.WriteLine("szobaszam;tipus;ferohely;ar;felszereltseg;aktiv");

            foreach (Rooms sz in rooms)
            {
                sw.WriteLine(sz.ToString());
            }

            sw.Close();
        }

        private void btnVisszaAFooldalra_Click(object sender, EventArgs e)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is Form1)
                {
                    f.Show();
                    this.Close();
                    return;
                }
            }
        }
    }
}