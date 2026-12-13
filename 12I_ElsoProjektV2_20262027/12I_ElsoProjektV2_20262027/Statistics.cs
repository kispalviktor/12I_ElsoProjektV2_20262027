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
using static _12I_ElsoProjektV2_20262027.Booking;

namespace _12I_ElsoProjektV2_20262027
{
    public partial class Statistics : Form
    {
        public Statistics()
        {
            InitializeComponent();
        }

        private BindingList<Rooms> rooms = new BindingList<Rooms>();
        private BindingList<Guests> guests = new BindingList<Guests>();
        private BindingList<Bookings> foglalasok = new BindingList<Bookings>();

        private void Statistics_Load(object sender, EventArgs e)
        {
            rooms.Clear();
            foglalasok.Clear();

            if (File.Exists("Booking.csv"))
            {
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
                        f.vendegek = int.Parse(darabok[5]);
                        f.aktiv = darabok[6];
                        f.ejszakak = int.Parse(darabok[7]);
                        f.osszeg = int.Parse(darabok[8]);

                        foglalasok.Add(f);
                    }
                }
            }

            if (File.Exists("Room.csv"))
            {
                string[] sorok = File.ReadAllLines("Room.csv", Encoding.UTF8);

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
            }

            FoglalasokSzama();
            LeggyakrabbanFoglaltSzoba();
            TeljesBevetel();
            LegnepszerubbSzobatipus();
            AtlagosTartozkodasiIdo();
        }

        private void FoglalasokSzama()
        {
            lblFoglalasokSzama.Text = foglalasok.Count.ToString();
        }

        private void LeggyakrabbanFoglaltSzoba()
        {
            int legtobb = 0;
            int szobaszam = 0;

            foreach (Bookings f in foglalasok)
            {
                int db = 0;

                foreach (Bookings masik in foglalasok)
                {
                    if (f.szoba == masik.szoba)
                    {
                        db++;
                    }
                }

                if (db > legtobb)
                {
                    legtobb = db;
                    szobaszam = f.szoba;
                }
            }

            if (legtobb > 0)
            {
                lblLeggyakrabbanFoglaltSzoba.Text = szobaszam.ToString();
            }
            else
            {
                lblLeggyakrabbanFoglaltSzoba.Text = "Nincs adat";
            }
        }

        private void TeljesBevetel()
        {
            long osszeg = 0;

            foreach (Bookings f in foglalasok)
            {
                osszeg += f.osszeg;
            }

            lblTeljesBevetel.Text = osszeg.ToString("N0") + " Ft";
        }

        private void LegnepszerubbSzobatipus()
        {
            int legtobb = 0;
            string tipus = "Nincs adat";

            foreach (Rooms sz in rooms)
            {
                int db = 0;

                foreach (Bookings f in foglalasok)
                {
                    foreach (Rooms masik in rooms)
                    {
                        if (f.szoba == masik.szobaszam &&
                            sz.tipus.ToLower().Trim() == masik.tipus.ToLower().Trim())
                        {
                            db++;
                            break;
                        }
                    }
                }

                if (db > legtobb)
                {
                    legtobb = db;
                    tipus = sz.tipus;
                }
            }

            lblLegnepszerubbSzobatipus.Text = tipus;
        }

        private void AtlagosTartozkodasiIdo()
        {
            int ejszakak = 0;

            foreach (Bookings f in foglalasok)
            {
                ejszakak += f.ejszakak;
            }

            if (foglalasok.Count > 0)
            {
                double atlag = (double)ejszakak / foglalasok.Count;

                lblAltalanosTartozkodasiIdo.Text =
                    atlag.ToString("F1") + " éjszaka";
            }
            else
            {
                lblAltalanosTartozkodasiIdo.Text = "0 éjszaka";
            }
        }

        private void btnVisszaAFooldalra_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblFoglalasokSzama_Click(object sender, EventArgs e)
        {
            Statistics_Load(sender, e);
        }

        private void lblLeggyakrabbanFoglaltSzoba_Click(object sender, EventArgs e)
        {
            Statistics_Load(sender, e);
        }

        private void lblTeljesBevetel_Click(object sender, EventArgs e)
        {
            Statistics_Load(sender, e);
        }

        private void lblLegnepszerubbSzobatipus_Click(object sender, EventArgs e)
        {
            Statistics_Load(sender, e);
        }

        private void lblAltalanosTartozkodasiIdo_Click(object sender, EventArgs e)
        {
            Statistics_Load(sender, e);
        }
    }
}