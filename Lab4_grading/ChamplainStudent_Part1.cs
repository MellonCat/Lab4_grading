using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_grading
{
    partial class ChamplainStudent : Person, IGrading
    {

        int studentID;
        public int StudentId
        {
            get {  return studentID; }
            set {  studentID = value; }
        }

        int yearOfRegister;
        public int YearOfRegister
        {
            get { return yearOfRegister; }
            set { yearOfRegister = value; }
        }

        double zScore;
        public double ZScore
        {
            get { return zScore; }
            set { zScore = value; }
        }

        public List<(string CourseId, string CourseName, double Score, string GroupId, double IRG)> Courses { get; set; }

        public ChamplainStudent(int studentId, string name, int age, char gender, DateTime dateOfBirth,int yearOfRegister, double zScore)
        {
            StudentId = studentId;
            Name = name;
            Age = age;
            Gender = gender;
            DateOfBirth = dateOfBirth;
            YearOfRegister = yearOfRegister;
            ZScore = zScore;

            Courses = new List<(string CourseId, string CourseName, double Score, string GroupId, double IRG)>();
        }
        

        public override string DisplayInfo()
        {
            return $"StudentID: {studentID}, Name: {name}, Age: {age}, Gender: {gender}, Date of Birth: {dateOfBirth}";
        }
    }
}
