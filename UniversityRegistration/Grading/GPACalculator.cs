using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityRegistration.Grading
{
    internal class GPACalculator
    {
        private double totalPoints;
        private int totalGrades;
        public void AddGrade(Grade grade)
        {
            totalPoints = totalPoints + grade.GetPoints();
            totalPoints = totalPoints + 1;
        }

        public double CalculateGPA()
        { 
            return totalPoints / totalGrades;//مجموع النقاط على عدد المواد

        }
    }
}
