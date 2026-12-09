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
                return this.id + ";" + this.vendeg + ";" +
                    this.szoba + ";" + this.erkezes + ";" +
                    this.tavozas + ";" + this.vendegek + ";" + 
                    this.aktiv + ";" + this.ejszakak + ";" + this.osszeg;
            }
        }

        private BindingList<Bookings> foglalasok = new BindingList<Bookings>();
        public Booking()
        {
            InitializeComponent();
        }

        private void Booking_Load(object sender, EventArgs e)
        {
            if (!File.Exists("Booking.csv"))
            {
                StreamWriter sw = new StreamWriter("Booking.csv");
                sw.WriteLine("id;vendeg;szoba;erkezes;tavozas;vendegek;aktiv;ejszakak;osszeg");
                sw.Close();
            }

            string[] sorok = File.ReadAllLines("Booking.csv");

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
                if (txtbxKereses.Text == f.vendeg || txtbxKereses.Text == f.szoba.ToString())
                {
                    talalatok.Add(f);
                }
            }

            if (talalatok.Count == 0)
            {
                MessageBox.Show("Nem található ilyen vendég.");
                dataGridView1.DataSource = foglalasok;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.ReadOnly = true;
            }
            else
            {
                dataGridView1.DataSource = talalatok;
            }
        }
    }
}
