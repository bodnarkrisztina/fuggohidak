using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace fuggohidak
{
    public partial class Form1 : Form
    {

        List<Fuggohid> hidak = new List<Fuggohid>();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void kilépésToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StreamReader sr = new StreamReader("fuggohidak.csv");
            string fejlec = sr.ReadLine();

            int index = 0;
            while (!sr.EndOfStream)
            {
                hidak.Add(new Fuggohid(sr.ReadLine()));
                lista.Items.Add(hidak[index].Nev);
                index++;
            }

        }

        private void keresésToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form kereses = new Kereses(this);
            kereses.FormClosed += Kereses_FormClosed;
            kereses.ShowDialog();

        }

        private void Kereses_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }

        private void lista_SelectedIndexChanged(object sender, EventArgs e)
        {
            string kivalasztott = lista.SelectedItem.ToString();
            foreach (var item in hidak)
            {
                if (item.Nev.Contains(kivalasztott))
                {
                    hely.Text = item.Hely;
                    orszag.Text = item.Orszag;
                    hossz.Text = item.Hossz.ToString();
                    ev.Text = item.AtadasEv.ToString();

                }
            }

        }

        private void elott_2000_CheckedChanged(object sender, EventArgs e)
        {
            lista.Items.Clear();
            hidak.Where(hid => hid.AtadasEv < 2000).ToList()
           .ForEach(hidak =>
           {
               lista.Items.Add(hidak.Nev);
           });
            var elott_2000 = hidak.Count(hid => hid.AtadasEv < 2000);
            darab_szoveg.Text = elott_2000.ToString();
            //int osszeg = 0;
            //foreach (var item in hidak)
            //{
            //    if (item.AtadasEv < 2000)
            //    {
            //        lista.Items.Add(item.Nev);
            //        osszeg++;
            //    }
            //}
            //darab_szoveg.Text = osszeg.ToString();
        }

        private void utan_2000_CheckedChanged(object sender, EventArgs e)
        {
            lista.Items.Clear();
            hidak.Where(hid => hid.AtadasEv >= 2000).ToList()
            .ForEach(hidak =>
            {
                lista.Items.Add(hidak.Nev);
            });
            var utan_2000 = hidak.Count(hid => hid.AtadasEv >= 2000);
            darab_szoveg.Text = utan_2000.ToString();
            //int osszeg = 0;
            //foreach (var item in hidak)
            //{
            //    if (item.AtadasEv >= 2000)
            //    {
            //        lista.Items.Add(item.Nev);
            //        osszeg++;
            //    }
            //}
            //darab_szoveg.Text = osszeg.ToString();

        }
        public List<Fuggohid> GetHidak() 
        {
            return hidak;
        }

    }
        
   
}
