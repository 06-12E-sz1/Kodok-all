using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Futok.Form1;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Futok
{
    public partial class Form2 : Form
    {
        List<Form1.Futo> futok;
        public Form2(List<Form1.Futo> futok)
        {
            InitializeComponent();

            this.futok = futok;
            this.futok = futok.OrderByDescending(x => x.Idoeredmeny).ToList();

            eredmeny.SelectionTabs = new int[] { 230 };
            foreach (Form1.Futo futo in this.futok)
            {
                eredmeny.AppendText(futo.Nev + "\t" + futo.Idoeredmeny.ToString(@"mm\:ss\.ff") + "\n");
            }
        }

        private void eredmeny_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                try
                {
                    File.WriteAllText("EREDMENYEK.txt", eredmeny.Text);
                    MessageBox.Show("Sikeres mentés!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hiba történt a mentés során: " + ex.Message);
                }

            }
        }
    }
}