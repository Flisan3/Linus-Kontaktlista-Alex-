using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace listbox_med_Linus12
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void Läggtill_Click(object sender, EventArgs e)
        {
            String Namn = NamnBox.Text.Trim();
            String Nummer = Nummerbox.Text.Trim();

            if (string.IsNullOrWhiteSpace(NamnBox.Text) || string.IsNullOrWhiteSpace(Nummerbox.Text) ||
                string.IsNullOrEmpty(Efternamnbox.Text) || string.IsNullOrEmpty(AdressBox.Text))
            {
                MessageBox.Show("Fyll i både namn och nummer.", "Fel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }
            listBox1.Items.Add($"{NamnBox.Text} {Efternamnbox.Text} - {Nummerbox.Text} - {AdressBox.Text}");
            Nummerbox.Clear();
            NamnBox.Clear();
            Efternamnbox.Clear();
            AdressBox.Clear();


        }

        private object index;

        private ListBox GetListBox1()
        {
            return listBox1;
        }

        private void Redi_Click(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;
            string namn = NamnBox.Text.Trim();
            string nummer = Nummerbox.Text.Trim();
            string efternamn = Efternamnbox.Text.Trim();
            string adress = AdressBox.Text.Trim();

            
            if (index < 0)
            {
                MessageBox.Show("Välj en kontakt att redigera.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string kontakt = listBox1.Items[index].ToString();

           
             namn = NamnBox.Text.Trim();
             efternamn = Efternamnbox.Text.Trim();
             nummer = Nummerbox.Text.Trim();
             adress = AdressBox.Text.Trim();

           
            string[] delar = kontakt.Split('-');

            // Ta gamla värden som backup (om användaren inte skriver något nytt)
            string gammaltNamn = delar.Length > 0 ? delar[0].Trim() : "";
            string gammaltefternamn = delar.Length > 1 ? delar[1].Trim() : "";
            string gammaltNummer = delar.Length > 2 ? delar[2].Trim() : "";
            string gammalAdress = delar.Length > 3 ? delar[3].Trim() : "";

            // Uppdatera bara det som användaren skrivit i
            if (string.IsNullOrWhiteSpace(namn))
                namn = gammaltNamn;
            if  (string.IsNullOrWhiteSpace(efternamn))
                efternamn = gammaltefternamn;
            if (string.IsNullOrWhiteSpace(nummer))
                nummer = gammaltNummer;
            if (string.IsNullOrWhiteSpace(adress))
                adress = gammalAdress;

            // skapar ny text för redigeringen 
            string nyKontakt = $"{namn} {efternamn} - {nummer} -  {adress} ";

            // UUppdaterar ny kontakt i listboxen
            listBox1.Items[index] = nyKontakt;

            MessageBox.Show("Kontakten har uppdaterats!", "Klar", MessageBoxButtons.OK, MessageBoxIcon.Information);


            NamnBox.Clear();
            Nummerbox.Clear();
            Efternamnbox.Clear();
            AdressBox.Clear();
            listBox1.ClearSelected();

        }

        private void Tabort_Click(object sender, EventArgs e)
        {
          
            {
                int index = listBox1.SelectedIndex;

                // kontrollerar att du har väljt något att ta bort
                if (index < 0)
                {
                    MessageBox.Show("Välj en kontakt att ta bort.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // frågar  om bekräftelse
                DialogResult result = MessageBox.Show("Är du säker på att du vill ta bort denna kontakt?",
                                                      "Bekräfta borttagning",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {  // tar bort en kontakt
                    listBox1.Items.RemoveAt(index);
                    MessageBox.Show("Kontakten har tagits bort.", "Klar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Rensa eventuella textfält
                NamnBox.Clear();
                Efternamnbox.Clear();
                Nummerbox.Clear();
                AdressBox.Clear();
                listBox1.ClearSelected();
            }
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("Listan är redan tom.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Är du säker på att du vill rensa hela listan?",
                                                  "Bekräfta rensning",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Warning);
            // tar bort hela listan
            if (result == DialogResult.Yes)
            {
                listBox1.Items.Clear();
                MessageBox.Show("Alla kontakter har tagits bort.", "Klar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            // Rensar alla textboxes
            NamnBox.Clear();
            Efternamnbox.Clear();
            Nummerbox.Clear();
            AdressBox.Clear();
            listBox1.ClearSelected();
        }
    }
    }
    

