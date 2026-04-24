using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fuggohidak
{
    public partial class Kereses : Form
    {
        private List<Fuggohid> hidak;
        private Form1 foForm;
        public Kereses(Form1 form1) 
        {
            InitializeComponent();
            foForm = form1;
        }
       

        private void bezar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Kereses_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string kivalasztott = comboBox1.SelectedItem.ToString();
            listBox1.Items.Clear();
            foreach (var item in hidak)
            {
                if (item.Orszag.Equals(kivalasztott))
                {
                    listBox1.Items.Add(item.Nev);
                }
            }
        }

        private void Kereses_Load(object sender, EventArgs e)
        {
            hidak = foForm.GetHidak();
            foreach (var item in hidak)
            {
                listBox1.Items.Add(item.Nev);
            }
            var orszagok = hidak.Select(h => h.Orszag).Distinct().ToList();
            foreach (var item in orszagok)
            {
                comboBox1.Items.Add(item);
            }
        }
    }
}
