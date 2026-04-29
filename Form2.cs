using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace EmployeeManagment
{
    public partial class Employee : Form
    {
        public Employee()
        {
            InitializeComponent();
        }

        // Connection String
        SqlConnection con = new SqlConnection(@"Data Source=localhost;Initial Catalog=employeedb;Integrated Security=True");

        // On Form Load: Bind Data to DataGridView
        private void Employee_Load(object sender, EventArgs e)
        {
            BindData();
        }

        // Method to Bind Data from the Database to DataGridView
        void BindData()
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM emptab", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable table = new DataTable();
                da.Fill(table);
                dataGridView1.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        // Add New Employee
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return; // Check for empty inputs

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO emptab(id, employeename, age, email, salary, dob, benefit) " +
                    "VALUES (@id, @employeename, @age, @email, @salary, @dob, @benefit)", con);

                cmd.Parameters.AddWithValue("@id", int.Parse(id.Text));
                cmd.Parameters.AddWithValue("@employeename", Name.Text);
                cmd.Parameters.AddWithValue("@age", int.Parse(Age.Text));
                cmd.Parameters.AddWithValue("@email", Email.Text);
                cmd.Parameters.AddWithValue("@salary", int.Parse(Salary.Text));

                // Safe DateTime parsing
                DateTime dob;
                if (DateTime.TryParseExact(birthdate.Text, "yyyy-MM-dd", null,
                    System.Globalization.DateTimeStyles.None, out dob))
                {
                    cmd.Parameters.AddWithValue("@dob", dob);
                }
                else
                {
                    MessageBox.Show("Invalid date format! Use yyyy-MM-dd.");
                    return;
                }

                cmd.Parameters.AddWithValue("@benefit", Benefit.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Employee added successfully!");

                ClearFields(); // Clear input fields
                BindData();    // Refresh DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        // Update Employee
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return; // Check for empty inputs

            try
            {
                con.Open();
                    
                SqlCommand cmd = new SqlCommand("UPDATE emptab SET employeename=@employeename," +
                    " age=@age, email=@email, salary=@salary, dob=@dob, benefit=@benefit WHERE id=@id", con);

                cmd.Parameters.AddWithValue("@id", int.Parse(id.Text));
                cmd.Parameters.AddWithValue("@employeename", Name.Text);
                cmd.Parameters.AddWithValue("@age", int.Parse(Age.Text));
                cmd.Parameters.AddWithValue("@email", Email.Text);
                cmd.Parameters.AddWithValue("@salary", int.Parse(Salary.Text));

                // Safe DateTime parsing
                DateTime dob;
                if (DateTime.TryParseExact(birthdate.Text, "yyyy-MM-dd", null,
                    System.Globalization.DateTimeStyles.None, out dob))
                {
                    cmd.Parameters.AddWithValue("@dob", dob);
                }
                else
                {
                    MessageBox.Show("Invalid date format! Use yyyy-MM-dd.");
                    return;
                }

                cmd.Parameters.AddWithValue("@benefit", Benefit.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Employee updated successfully!");

                ClearFields(); // Clear input fields
                BindData();    // Refresh DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        // Delete Employee
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(id.Text))
            {
                MessageBox.Show("Please enter an ID to delete.");
                return;
            }

            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM emptab WHERE id=@id", con);
                cmd.Parameters.AddWithValue("@id", int.Parse(id.Text));

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Employee deleted successfully!");
                }
                else
                {
                    MessageBox.Show("No employee found with the given ID.");
                }

                ClearFields(); // Clear input fields
                BindData();    // Refresh DataGridView
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        // Clear Fields Button
        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // Method to Clear Input Fields
        void ClearFields()
        {
            id.Text = "";
            Name.Text = "";
            Age.Text = "";
            Email.Text = "";
            Salary.Text = "";
            birthdate.Text = "";
            Benefit.Text = "";
        }

        // Validate Inputs for Empty Fields
        bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(id.Text) ||
                string.IsNullOrWhiteSpace(Name.Text) ||
                string.IsNullOrWhiteSpace(Age.Text) ||
                string.IsNullOrWhiteSpace(Email.Text) ||
                string.IsNullOrWhiteSpace(Salary.Text) ||
                string.IsNullOrWhiteSpace(birthdate.Text) ||
                string.IsNullOrWhiteSpace(Benefit.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return false;
            }
            return true;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
