using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD_APP
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Get username and passsword from the textboxes, remove extra space
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            // check if username or password is empty
            if (username == "" || password == "")
            {
                MessageBox.Show("please enter username and password");
                return; // stop the login process / program
            }
            // create database connection
            DBConnect db = new DBConnect();

            try
            {
                db.Open(); // open database
                // sql query to count matching username and password
                string query = "SELECT COUNT(*) FROM users WHERE " +
                    "username=@username AND password=@password";
                //Create the sql Command and store to the variable name cmd
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("username", username);
                cmd.Parameters.AddWithValue("password", password);

                //EXcute cmd and get the result using the variable count
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Dispose(); // Release command resources
                // if  1 recourd found, sucessful login
                if (count == 1)
                {
                    // sucess login
                    MessageBox.Show("login Successful");
                    // Open dashboard
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }

            }
            catch (Exception ex)
            {
                // if error
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();
            }
        }
    }
}
