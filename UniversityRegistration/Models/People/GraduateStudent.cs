using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityRegistration.Models.People
{
    public class GraduateStudent : Student
    {
        // Constructor that calls person and student constractor
        // to initialize it's inherited properties
        public GraduateStudent(int id, string name, string email)
            : base(id, name, email)
        {
        }

        // Maximum allowed credit hours for graduate students
        public override int MaximumCreditHours => 12;

        // Returns the student role
        public override string GetRole() => "Graduate Student";
    
    }
}
