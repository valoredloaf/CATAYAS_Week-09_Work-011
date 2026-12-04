using CATAYAS_Week_08_Work_09.Models;
using CATAYAS_Week_08_Work_09.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CATAYAS_Week_08_Work_09.Interfaces;
using CATAYAS_Week_08_Work_09.DBContext;

namespace CATAYAS_Week_08_Work_09
{
    public partial class EmployeeForm : Form
    {
        IEmployeeManager MySQLContext = new MySQLEmployeeContext();
        public EmployeeForm()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void EmployeeForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            EmployeeManager empMgr = new EmployeeManager(MySQLContext);

            RegularEmployee emp1 = new RegularEmployee()
            {
                Lastname = txtboxlname.Text,
                Firstname = txtboxfname.Text,
                Middlename = txtboxmname.Text,
                Gender = cmboxgender.Text,
                Address = txtboxaddress.Text,
                Birthdate = dtpickerBirthday.Value,
            };

            empMgr.AddEmployee(emp1);
        }
    }
}
