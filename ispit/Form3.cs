using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ispit
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string kriterij =textBox1.Text;
            List<string> rezultati Admin.SearchByNameOrSurename(kriterij);
            lstZaposlenici.Items.Clear();   
            foreach (string zaposlenik in rezultati)
            {
                lstZaposlenici.Items.Add(zaposlenik);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<string> SviZaposlenici = Admin.GetAllAsStrings();
            lstZaposlenici.Items.Clear();
            foreach (string zaposlenik in SviZaposlenici)
            {
                lstZaposlenici.Items.Add(zaposlenik);
            }
        }
    }
}
