using Pabilona_Week08_Work10.DBContext;
using Pabilona_Week08_Work10.Interfaces;
using Pabilona_Week08_Work10.Models;
using Pabilona_Week08_Work10.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pabilona_Week08_Work10
{
    public partial class FrmEmployeeForm : Form
    {

        IEmployeeManager MySQLContext = new MySQLEmployeeContext();

        public FrmEmployeeForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            EmployeeManager empMgr = new EmployeeManager(MySQLContext);

            RegularEmployee emp1 = new RegularEmployee() { 

                Lastname = txtLastname.Text,
                Firstname = txtFirstname.Text,
                Middlename = txtMiddlename.Text,
                Gender = txtGender.Text,
                Address = txtAddress.Text,
                Birthdate = dtBday.Value,
            };

            empMgr.AddEmployee(emp1);

        }
    }
}
