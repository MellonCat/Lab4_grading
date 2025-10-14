using System.Runtime.CompilerServices;

namespace Lab4_grading
{
    class Program
    {
        public static void Main(String[] args)
        {
            string studentFilePath = @"C:\Users\kyleg\\Downloads\Inheritance-Lab-4\Inheritance-Lab\students.txt";
            string courseFilePath = @"C:\Users\kyleg\\Downloads\Inheritance-Lab-4\Inheritance-Lab\courses.txt";

            List<ChamplainStudent> students = new List<ChamplainStudent>();
            

            using (StreamReader sr = new StreamReader(studentFilePath))
            {
                sr.ReadLine();
                string line;
                
                while ((line = sr.ReadLine()) != null)
                {
                    string[] seperatedLine = line.Split(",");
                    int studentId = int.Parse(seperatedLine[0]);
                    string name = seperatedLine[1];
                    int age = int.Parse(seperatedLine[2]);
                    DateTime dateOfBirth = DateTime.Parse(seperatedLine[3]);
                    char gender = char.Parse(seperatedLine[4]);
                    int yearOfRegister = int.Parse(seperatedLine[5]);
                    double zScore = double.Parse(seperatedLine[6]);

                    ChamplainStudent chStudent = new ChamplainStudent(studentId: studentId, name: name, age: age, dateOfBirth: dateOfBirth, gender: gender, yearOfRegister: yearOfRegister, zScore: zScore);
                    students.Add(chStudent);
                    
                }
            }

            using (StreamReader sr = new StreamReader(courseFilePath))
            {
                sr.ReadLine();
                string line;

                while ((line = sr.ReadLine()) != null)
                {
                    string[] parts = line.Split(',');
                    int studentId = int.Parse(parts[0]);
                    string courseId = parts[1];
                    string courseName = parts[2];
                    double score = double.Parse(parts[3]);
                    string group = parts[4];
                    double irg = double.Parse(parts[5]);
                                        
                    foreach (var student in students)
                    {
                        if (student.StudentId == studentId)
                        {
                            student.Courses.Add((courseId, courseName, score, group, irg));
                            break;
                        }
                    }
                }
            }


            foreach (var student in students)
            {
                Console.WriteLine(student.DisplayInfo());
                Console.WriteLine("Average: "+student.CalculateAverage());
                Console.WriteLine("GPA: "+student.CalculateGPA());
                Console.WriteLine("RScore: "+student.CalculateRScore());
                Console.WriteLine();

            }
        }
    }
}
