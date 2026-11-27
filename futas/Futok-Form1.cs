namespace Futok
{
    public partial class Form1 : Form
    {
        List<Futo> futok = new List<Futo>();

        public Form1()
        {
            InitializeComponent();
        }

        public class Futo
        {
            public int Rajtszam;
            public string Nev;
            public DateTime SzuletesiDatum;
            public string Orszag;
            public TimeSpan Idoeredmeny;
        }

        private void megnyitásToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string file = ofd.FileName;

                futok.Clear();
                resztvevok.Items.Clear();

                foreach (string sor in File.ReadLines(file))
                {
                    string[] sorok = sor.Split(';');
                    Futo futo = new Futo();

                    futo.Rajtszam = int.Parse(sorok[0]);
                    futo.Nev = sorok[1];
                    futo.SzuletesiDatum = DateTime.Parse(sorok[2]);
                    futo.Orszag = sorok[3];
                    futo.Idoeredmeny = TimeSpan.ParseExact(sorok[4], @"mm\:ss\.ff", null);

                    futok.Add(futo);
                    resztvevok.Items.Add(futo.Nev);
                }
                eredményToolStripMenuItem.Enabled = true;
            }
        }

        private void eredményToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 eredmeny = new Form2(futok);
            eredmeny.ShowDialog();

        }
        private void resztvevok_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = resztvevok.SelectedIndex;

            if (index != -1)
            {
                Futo select = futok[index];

                rajtszam.Text = select.Rajtszam.ToString();
                kor.Text = select.SzuletesiDatum.ToString("yyyy-MM-dd");
                orszag.Text = select.Orszag;
                ido.Text = select.Idoeredmeny.ToString(@"mm\:ss\.ff");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
