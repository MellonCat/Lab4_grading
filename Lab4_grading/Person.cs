using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_grading
{
    abstract class Person
    {
        protected string name;
        protected int age;
        protected char gender;
        protected DateTime dateOfBirth;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Age
        {
            get { return age; }
            set { age = value; }
        }
        public char Gender
        {
            get { return gender; }
            set { gender = value; }
        }
        public DateTime DateOfBirth
        {
            get { return dateOfBirth; }
            set { dateOfBirth = value; }
        }
        public abstract string DisplayInfo();

    }
}
