using Pabilona_Week08_Work10.Interfaces;
using Pabilona_Week08_Work10.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pabilona_Week08_Work10.DBContext
{
    public class MySQLEmployeeContext : IEmployeeManager
    {
        public Employee GetById(int id)
        {
            throw new NotImplementedException();
        }

        public List<Employee> GetEmployeeList()
        {
            throw new NotImplementedException();
        }

        public void Save(Employee e)
        {
            MessageBox.Show($"Employee {e.Firstname} {e.Lastname} saved (demo only).", 
                $"New Employee", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
