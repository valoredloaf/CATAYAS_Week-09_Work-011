using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CATAYAS_Week_08_Work_09.Models
{
    public abstract class Person
    {
        protected int id;
        public string Lastname;
        public string Firstname;
        public string Middlename;
        public string Address;
        public DateTime Birthdate;
        public string Gender;

        public void setID(int id)
        { 
            this.id = id; 
        }

        public string GetFullName()
        {
            return $"{this.Lastname}, {this.Firstname}";
        }
    }
}
