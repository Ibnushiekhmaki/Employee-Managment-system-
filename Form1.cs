using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeManagment
{
    // Main form for the Employee Management System
    public partial class Main : Form
    {
        // Constructor to initialize the main form
        public Main()
        {
            InitializeComponent();
        }

        // Event handler for button1 click: Opens the Employee form
        private void btnEmployee_Click(object sender, EventArgs e)
        {
            // Create an instance of the Employee form
            Employee employeeForm = new Employee();
            // Display the Employee form
            employeeForm.Show();
        }

        // Event handler for button2 click: Opens the Employee Information form
        private void btnEmployeeinformation_Click(object sender, EventArgs e)
        {
            // Create an instance of the EmployeeInfo form
            EmployeeInfo employeeInfoForm = new EmployeeInfo();
            // Display the EmployeeInfo form
            employeeInfoForm.Show();
        }

        // Event handler for button3 click: Closes the Main form
        private void btnExit_Click(object sender, EventArgs e)
        {
            // Close the current Main form
            this.Close();
        }
    }
}

