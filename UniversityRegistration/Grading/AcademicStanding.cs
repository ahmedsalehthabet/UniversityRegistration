using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace UniversityRegistration.Grading
{
    internal class AcademicStanding
    {
        public string CheckStanding(double gpa)
        {
            if (gpa >= 3.5)
                return "Dean's List";
            else if (gpa >= 2.0)
                return "Goog Standing";
            else
                return "Probation";







        }


    }
}
    

