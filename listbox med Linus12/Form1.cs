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
using System.Text.RegularExpressions;

namespace listbox_med_Linus12
{
    public partial class Form1 : Form
    {
        // File path for saving contacts
        string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "contacts.csv");

        // Keep a list of all contacts for searching
        private List<string> searchContacts = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadContactsFromFile(); // Load contacts on startup
            SortContacts(); // Ensure everything is sorted
        }

        // Load contacts from the file
        private void LoadContactsFromFile()
        {
            if (File.Exists(filePath))
            {
                searchContacts = File.ReadAllLines(filePath)
                    .Where(line => !string.IsNullOrWhiteSpace(line))
                    .ToList();

                listBox1.Items.Clear();
                foreach (string contact in searchContacts)
                {
                    listBox1.Items.Add(contact);
                }
            }
        }

        // Save all contacts to the file
        private void SaveContactsToFile()
        {
            File.WriteAllLines(filePath, searchContacts);
        }

        // Sort contacts by favorites first, then alphabetically
        private void SortContacts()
        {
            searchContacts = searchContacts
                .OrderByDescending(c => c.Contains("⭐"))
                .ThenBy(c =>
                {
                    string[] parts = c.Split('-');
                    string namnDel = parts.Length > 0 ? parts[0].Trim().ToLower() : "";
                    return namnDel;
                })
                .ToList();

            // Refresh the list box
            listBox1.Items.Clear();
            foreach (string contact in searchContacts)
            {
                listBox1.Items.Add(contact);
            }

            SaveContactsToFile();
        }

        private void Läggtill_Click(object sender, EventArgs e)
        {
            // User inputs info
            string namn = NamnBox.Text.Trim();
            string efternamn = Efternamnbox.Text.Trim();
            string nummer = Nummerbox.Text.Trim();
            string adress = AdressBox.Text.Trim();
            string mail = Mail.Text.Trim();

            // Check for empty fields
            if (string.IsNullOrWhiteSpace(namn) || string.IsNullOrWhiteSpace(efternamn) ||
                string.IsNullOrWhiteSpace(nummer) || string.IsNullOrWhiteSpace(adress) || string.IsNullOrWhiteSpace(mail))
            {
                MessageBox.Show("Fyll i alla fält innan du lägger till.", "Fel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Check for false characters
            else if (!ValidateInput()) return;

            bool FirstNameIsValid = Regex.IsMatch(NamnBox.Text, @"^[a-zA-Z\-]*?$");
            bool LastNameIsValid = Regex.IsMatch(Efternamnbox.Text, @"^[a-zA-Z\-]*?$");
            bool PhoneNUmberIsValid = Regex.IsMatch(Nummerbox.Text, @"^[0-9-]*?$");

            if (FirstNameIsValid && LastNameIsValid && PhoneNUmberIsValid)
            {
                // Check for duplicate phone number or email
                bool duplicateExists = searchContacts.Any(c =>
                {
                    string[] parts = c.Split('-');
                    if (parts.Length < 4) return false;

                    string existingNumber = parts[1].Trim();
                    string existingEmail = parts[3].Trim();

                    return existingNumber.Equals(nummer, StringComparison.OrdinalIgnoreCase)
                        || existingEmail.Equals(mail, StringComparison.OrdinalIgnoreCase);
                });

                //Check for email and phone duplicates
                if (duplicateExists)
                {
                    MessageBox.Show("En kontakt med samma nummer eller e-post finns redan.", "Dublett", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; 
                }

                // Save the info
                string kontakt = $"{namn} {efternamn} - {nummer} - {adress} - {mail} - ";
                searchContacts.Add(kontakt);

                //Sort and clear
                SortContacts();
                NamnBox.Clear();
                Efternamnbox.Clear();
                Nummerbox.Clear();
                AdressBox.Clear();
                Mail.Clear();
            }
            else
            {
                //Error message for invalid input
                MessageBox.Show("Ogiltigt format i ett eller flera fält. Kontrollera namn, efternamn och nummer.", "Fel", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Redi_Click(object sender, EventArgs e)
        {
            //User selects contact to edit
            int index = listBox1.SelectedIndex;

            // Check if a contact is selected
            if (index < 0)
            {
                MessageBox.Show("Välj en kontakt att redigera.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string namn = NamnBox.Text.Trim();
            string efternamn = Efternamnbox.Text.Trim();
            string nummer = Nummerbox.Text.Trim();
            string adress = AdressBox.Text.Trim();
            string mail = Mail.Text.Trim();

            // Get old contact details
            string kontakt = searchContacts[index];
            string[] delar = kontakt.Split('-');

            string gammaltNamn = delar.Length > 0 ? delar[0].Trim() : "";
            string gammaltNummer = delar.Length > 1 ? delar[1].Trim() : "";
            string gammalAdress = delar.Length > 2 ? delar[2].Trim() : "";
            string gammalMail = delar.Length > 3 ? delar[3].Trim() : "";
            string favorit = delar.Length > 4 ? delar[4].Trim() : "";

            // Use old values if fields are empty
            if (string.IsNullOrWhiteSpace(namn)) namn = gammaltNamn;
            if (string.IsNullOrWhiteSpace(efternamn)) efternamn = "";
            if (string.IsNullOrWhiteSpace(nummer)) nummer = gammaltNummer;
            if (string.IsNullOrWhiteSpace(adress)) adress = gammalAdress;
            if (string.IsNullOrWhiteSpace(mail)) mail = gammalMail;

            //Add the edited contact, sort the list, display message and clear fields
            string nyKontakt = $"{namn} {efternamn} - {nummer} - {adress} - {mail} - {favorit}";
            searchContacts[index] = nyKontakt;

            SortContacts();

            MessageBox.Show("Kontakten har uppdaterats!", "Klar", MessageBoxButtons.OK, MessageBoxIcon.Information);

            NamnBox.Clear();
            Efternamnbox.Clear();
            Nummerbox.Clear();
            AdressBox.Clear();
            Mail.Clear();
            listBox1.ClearSelected();
        }

        private void Tabort_Click(object sender, EventArgs e)
        {
            //User selects contact to delete
            int index = listBox1.SelectedIndex;

            // Check if a contact is selected
            if (index < 0)
            {
                MessageBox.Show("Välj en kontakt att ta bort.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Confirm deletion
            DialogResult result = MessageBox.Show("Är du säker på att du vill ta bort denna kontakt?",
                                                  "Bekräfta borttagning",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            //Delete contact if confirmed
            if (result == DialogResult.Yes)
            {
                searchContacts.RemoveAt(index);
                listBox1.Items.RemoveAt(index);
                SaveContactsToFile();

                MessageBox.Show("Kontakten har tagits bort.", "Klar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            NamnBox.Clear();
            Efternamnbox.Clear();
            Nummerbox.Clear();
            AdressBox.Clear();
            Mail.Clear();
            listBox1.ClearSelected();
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            // User can decide to clear the entire list
            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("Listan är redan tom.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Är du säker på att du vill rensa hela listan?",
                                                  "Bekräfta rensning",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                searchContacts.Clear();
                listBox1.Items.Clear();
                SaveContactsToFile();

                MessageBox.Show("Alla kontakter har tagits bort.", "Klar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            NamnBox.Clear();
            Efternamnbox.Clear();
            Nummerbox.Clear();
            AdressBox.Clear();
            Mail.Clear();
            listBox1.ClearSelected();
        }

        // Search function
        private void SearchBar_TextChanged(object sender, EventArgs e)
        {
            string search = SearchBar.Text.Trim().ToLower();

            listBox1.Items.Clear();

            var filtered = searchContacts
                .Where(c => c.ToLower().Contains(search))
                .ToList();

            foreach (string contact in filtered)
            {
                listBox1.Items.Add(contact);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Fill boxes when a contact is selected to be edited or deleted
            if (listBox1.SelectedIndex >= 0)
            {
                string kontakt = listBox1.SelectedItem.ToString();
                string[] delar = kontakt.Split('-');

                if (delar.Length >= 4)
                {
                    string namnEfternamn = delar[0].Trim();
                    string[] namnDelar = namnEfternamn.Split(' ');

                    NamnBox.Text = namnDelar.Length > 0 ? namnDelar[0] : "";
                    Efternamnbox.Text = namnDelar.Length > 1 ? namnDelar[1] : "";
                    Nummerbox.Text = delar[1].Trim();
                    AdressBox.Text = delar[2].Trim();
                    Mail.Text = delar[3].Trim();
                }
            }
        }

        //Validate input fields function
        private bool ValidateInput()
        {
            if (
                string.IsNullOrWhiteSpace(NamnBox.Text) ||
                string.IsNullOrWhiteSpace(Efternamnbox.Text) ||
                string.IsNullOrWhiteSpace(Nummerbox.Text))
            {
                MessageBox.Show("Please fill in all fields before continuing.");
                return false;
            }
            return true;
        }

        // Toggle favorite status
        private void MarkFav_Click(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;

            if (index < 0)
            {
                MessageBox.Show("Välj en kontakt att markera som favorit.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string kontakt = searchContacts[index];
            string[] delar = kontakt.Split('-');

            // Make sure we have a fifth part to save our data
            if (delar.Length < 5)
            {
                Array.Resize(ref delar, 5);
                delar[4] = "";
            }

            string isFav = delar[4].Trim();

            // Toggle favorite
            if (isFav == "⭐")
            {
                delar[4] = ""; 
            }
            else
            {
                delar[4] = "⭐"; 
            }

            // Rebuild the contact string
            string nyKontakt = $"{delar[0].Trim()} - {delar[1].Trim()} - {delar[2].Trim()} - {delar[3].Trim()} - {delar[4].Trim()}";
            searchContacts[index] = nyKontakt;

            SortContacts(); 
        }
    }
}
