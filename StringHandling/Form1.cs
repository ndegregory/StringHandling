using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StringHandling
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Handles the click event of the Parse button
        // It extracts the user name and domain name an email address
        private void btnParse_Click(object sender, EventArgs e)
        {
            // Get the email text from the input box and remove any leading/trailings spaces
            string email = txtEmail.Text.Trim();

            // Check if the email contains an '@' symbol
            if (email.Contains("@"))
            {
                // Find the index of the '@' symbol
                int atIndex = email.IndexOf("@");
                // Extract the user name (everything before the '@' sybmol)
                string userName = email.Substring(0, atIndex);
                // Extract the domain (everything after the '@' symbol)
                string domainName = email.Substring(atIndex + 1);

                // Display the parsed user name and domain name in a message box
                MessageBox.Show($"User Name: {userName}\nDomain Name: {domainName}", "Email Parsed");
            }
            else 
            {
                // If no '@' symbol is found, display an error message
                MessageBox.Show("Invalid email address. Please ensure it contains an '@' symbol.", "Entry Error");
            }
        }

        // Handles the Click event of the Format button
        // It formats the city, state, and zip code into a single address string
        private void btnFormat_Click(object sender, EventArgs e)
        {
            // Get the city, state, and zip code from their respective input boxes and remove spaces
            string city = txtCity.Text.Trim();
            string state = txtState.Text.Trim().ToUpper(); // Ensures the state is in uppercase
            string zipCode = txtZipCode.Text.Trim();

            // Combine the city, state, and zip code into a formatted address string
            string addressPart = $"{city}, {state} {zipCode}";

            // Display the formatted address in a message box
            MessageBox.Show($"Formatted Address: {addressPart}", "Address Formatted");
        }
        
        // Handles the Click event of the exit button, closing the application
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
