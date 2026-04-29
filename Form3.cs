using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EmployeeManagment
{
    // Login form for the Employee Management System
    public partial class Login : Form
    {
        // SQL Connection object to connect to the database
        private SqlConnection con = new SqlConnection(@"Data Source=localhost;Initial Catalog=employeedb;Integrated Security=True");

        // Constructor to initialize the login form
        public Login()
        {
            InitializeComponent();
        }

        // Event handler for the Login button click
        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                // Retrieve username and password input from text fields
                string username = txtUsername.Text;
                string password = txtPassword.Text;

                // SQL command to validate user credentials and fetch user role
                string query = "SELECT role FROM usertab WHERE username=@Username AND password=@Password";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                // SQL Data Adapter to fill the results into a DataTable
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();

                // Open connection, execute query, and close connection
                con.Open();
                da.Fill(table);
                con.Close();

                // Check if a user with the given credentials exists
                if (table.Rows.Count > 0)
                {
                    // Fetch user role
                    string role = table.Rows[0]["role"].ToString();

                    // Check role and open the corresponding form
                    if (role == "admin")
                    {
                        // Open the Admin Dashboard
                        Main mainForm = new Main();
                        mainForm.Show();
                    }
                    else
                    {
                        // Open the Employee Information form for non-admin users
                        EmployeeInfo employeeInfoForm = new EmployeeInfo();
                        employeeInfoForm.Show();
                    }

                    // Hide the login form after successful login
                    this.Hide();
                }
                else
                {
                    // Show an error message for invalid credentials
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Display error message in case of exception
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}

