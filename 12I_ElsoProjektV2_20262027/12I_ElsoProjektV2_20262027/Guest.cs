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
        }
    }
}
