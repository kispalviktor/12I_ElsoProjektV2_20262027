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
    public partial class Statistics : Form
    {
        public Statistics()
        {
            InitializeComponent();
        }

        private BindingList<Rooms> rooms = new BindingList<Rooms>();
        private BindingList<Guests> guests = new BindingList<Guests>();

        private void Statistics_Load(object sender, EventArgs e)
        {
            
        }

        private void btnVisszaAFooldalra_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
