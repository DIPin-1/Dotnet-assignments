using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Task3
{
    public class EnglishTeacher : Teacher
    {
        public EnglishTeacher(string name) : base(name)
        {
        }

        // No override of Teaching() - it will use the base class version
        // SalaryInfo() is inherited and cannot be overridden anyway
    }

}