using CATAYAS_Week_08_Work_09.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CATAYAS_Week_08_Work_09.Interfaces
{
    public interface IEmployeeManager
    {
        void Save(Employee e);
        Employee GetById(int id);
        List<Employee> GetAllEmployees();
    }
}