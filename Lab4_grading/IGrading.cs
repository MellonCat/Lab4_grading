using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_grading
{
    public interface IGrading
    {
        public double CalculateAverage();
        public double CalculateGPA();
        public double CalculateRScore();
    }
}
