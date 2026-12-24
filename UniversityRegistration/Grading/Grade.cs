using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityRegistration.Grading
{
    public class Grade
    {
       public char GradeLetter { get; set; }
        public double GetPoints()
        {
            if (GradeLetter == 'A')
                return 4.0;
            else if (GradeLetter == 'B')
                return 3.0;
            else if (GradeLetter == 'C')
                return 2.0;
            else if (GradeLetter == 'D')
                return 1.0;
            else
                return 0.0;

        }

    }
}
