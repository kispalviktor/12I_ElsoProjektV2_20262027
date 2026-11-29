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

        private void btnHozzaad_Click(object sender, EventArgs e)
        {
            if (txtbxNevHozzaadas.Text == "" || txtbxTelefonHozzaadas.Text == "" || txtbxEmailHozzaadas.Text == "")
            {
                MessageBox.Show("Kérem töltse ki az összes mezőt");
            }
            else
            {
                Guests v = new Guests();
                v.id = guests.Count + 1;
                v.nev = txtbxNevHozzaadas.Text;
                v.telefon = txtbxTelefonHozzaadas.Text;
                v.email = txtbxEmailHozzaadas.Text;
                guests.Add(v);
                StreamWriter sw = new StreamWriter("vendegek.csv", true);
                sw.WriteLine(v.ToString());
                sw.Close();
            }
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
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtBxNevKereses_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnKereses_Click(object sender, EventArgs e)
        {
            BindingList<Guests> talalatok = new BindingList<Guests>();
            foreach (Guests v in guests)
            {
                if (v.nev == txtBxNevKereses.Text)
                {
                    talalatok.Add(v);
                }

                if (v.telefon == txtbxTelefonKereses.Text)
                {
                    talalatok.Add(v);
                }

                if (v.email == txtbxEmailKereses.Text)
                {
                    talalatok.Add(v);
                }
            }

            if (talalatok.Count == 0)
            {
                MessageBox.Show("Nem található ilyen vendég.");
            }

            dataGridView1.DataSource = talalatok;
        }

        private void btnVisszaAFooldalra_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Close();
        }

        private void btnVendegTorlese_Click(object sender, EventArgs e)
        {

        }

        private void btnVendegModositasa_Click(object sender, EventArgs e)
        {
            dataGridView1.ReadOnly = false;
        }
    }
}
