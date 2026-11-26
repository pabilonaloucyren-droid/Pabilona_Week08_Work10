using Pabilona_Week08_Work10.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pabilona_Week08_Work10.Interfaces
{
    public interface IEmployeeManager
    {
        void Save(Employee e);
        Employee GetById(int id);

        List<Employee> GetEmployeeList();
    }
}
