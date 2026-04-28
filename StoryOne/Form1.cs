/*
 * Programmers: Perrin Jones
 * Date: 4/27/2026
 * Team Name: Voyager
 * File: StoryOne/Form1.cs
 * Description: This is the account creation Winform for the StoryOne project. 
 * It allows users to create an account by entering their first name, last name, email, password, and username. 
 * The form includes validation to ensure that all fields are filled in and that the email is in a valid format. 
 * The account information is then stored in a SQL database. 
*/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Mail;

namespace StoryOne
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //checks if the password and confirm password fields match
        private bool passwordChecker(string password, string confirmPassword)
        {
            return password == confirmPassword;
        }

        // Method to check if the email is in a valid format
        private bool emailChecker(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        // Method to check if all the form fields are filled in
        private bool fillAllForms()
        {
            if (string.IsNullOrWhiteSpace(firstNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(lastNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(emailTextBox.Text) ||
                string.IsNullOrWhiteSpace(passwordTextBox.Text) ||
                string.IsNullOrWhiteSpace(confirmPasswordTextBox.Text) ||
                string.IsNullOrWhiteSpace(usernameTextBox.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return false;
            }
            return true;
        }

        /* 
         * Method to create an account and store the information in the SQL database
         * Currently does not include password hashing or error handling for duplicate usernames or emails.
        */
        private void createAccount()
        {
            string sql = @"INSERT INTO Users  (UserFirstName, UserLastName, UserEmail, UserPasswordHash, Username) " +
                         "VALUES (@FirstName, @LastName, @Email, @Password, @Username)";

            using (SqlConnection conn = new SqlConnection(sql))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@FirstName", firstNameTextBox.Text);
                    cmd.Parameters.AddWithValue("@LastName", lastNameTextBox.Text);
                    cmd.Parameters.AddWithValue("@Email", emailTextBox.Text);
                    cmd.Parameters.AddWithValue("@Password", passwordTextBox.Text);
                    cmd.Parameters.AddWithValue("@Username", usernameTextBox.Text);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                

            }
        }


        private void clearEntries()
        {
            firstNameTextBox.Text = "";
            lastNameTextBox.Text = "";
            emailTextBox.Text = "";
            passwordTextBox.Text = "";
            confirmPasswordTextBox.Text = "";
            usernameTextBox.Text = "";
        }       

        private void createAccountButton_Click(object sender, EventArgs e)
        {   
            if (!fillAllForms())
            {
                return;
            }
            string email = emailTextBox.Text;
            if (!emailChecker(email))
            {
                MessageBox.Show("Please enter a valid email address.");
                emailTextBox.Focus();
                return;
            }
            if (!passwordChecker(passwordTextBox.Text, confirmPasswordTextBox.Text))
            {
                MessageBox.Show("Passwords do not match. Please try again.");
                return;
            }

            createAccount();

        }

        private void memberButton_Click(object sender, EventArgs e)
        {
            Form newForm = new MemberLogin();
            newForm.Show();
            this.Hide();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            clearEntries();
        }
    }
}
