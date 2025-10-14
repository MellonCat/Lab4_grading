using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_grading
{
    partial class ChamplainStudent
    {
        public double CalculateAverage()
        {
            double total = 0;

            foreach (var course in Courses)
            {
                total += course.Score;
            }

            return total / Courses.Count;
        }

        public double CalculateGPA()
        {
            double totalGPA = 0;

            foreach(var course in Courses)
            {
                double score = course.Score;
                double courseGPA;
                if(score > 89)
                    courseGPA = 4.0;
                else if (score > 84)
                    courseGPA = 3.7;
                else if (score > 79)
                    courseGPA = 3.3;
                else if (score > 74)
                    courseGPA = 3.0;
                else if (score > 69)
                    courseGPA = 2.7;
                else if (score > 64)
                    courseGPA = 2.3;
                else if (score > 59)
                    courseGPA = 2.0;
                else if (score > 49)
                    courseGPA = 1.0;
                else
                    courseGPA = 0.0;

                totalGPA += courseGPA;
            }
            return totalGPA /= Courses.Count;
        }

        public double CalculateRScore()
        {
            double totalIRG = 0;
            for (int i = 0; i < Courses.Count; i++)
            {
                totalIRG += Courses[i].IRG;
            }

            double avgIRG = totalIRG / Courses.Count;

            return ((ZScore * 5) + avgIRG + 35) / 60 * 20;
        }
    }
}
