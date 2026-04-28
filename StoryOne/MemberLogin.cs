/*
 * Programmers: Perrin Jones
 * Date: 4/27/2026
 * Team Name: Voyager
 * File: StoryOne/MemberLogin.cs
 * Description: This is the login form 
 * for the StoryOne project. It allows users to log in to their account by entering their username and password.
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

namespace StoryOne
{
    public partial class MemberLogin : Form
    {
        public MemberLogin()
        {
            InitializeComponent();
        }

        private bool loginChecker(string login, string password)
        {
            string sql = "SELECT COUNT(*) FROM Users " +
                         "WHERE (Username = @Login Or UserEmail = @Login" + 
                         "AND UserPasswordHash = @Password";
            using SqlConnection conn = new SqlConnection("connection string placeholder");
            using SqlCommand cmd = new SqlCommand(sql, conn);
            {
                cmd.Parameters.AddWithValue("@Login", login);
                cmd.Parameters.AddWithValue("@Password", password);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count == 1;
            }
        }

        // clears the entries on the login form when the clear button is clicked
        private void clearButton_Click(object sender, EventArgs e)
        {
            usernameTextBox.Text = "";
            passwordTextBox.Text = "";
        }

        // exits the application when the exit button is clicked
        private void exitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // opens the account creation form when the new member button is clicked
        private void newMemberButton_Click(object sender, EventArgs e)
        {
            Form newForm = new Form1();
            newForm.Show();
            this.Hide();
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            loginChecker(usernameTextBox.Text, passwordTextBox.Text);            
        }
    }
}
