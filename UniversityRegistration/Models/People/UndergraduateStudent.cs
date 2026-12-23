using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityRegistration.Models.People
{
    public class UndergraduateStudent : Student
    {
        // Constructor that calls person and student constractor
        // to initialize it's inherited properties
        public UndergraduateStudent(int id, string name, string email)
            : base(id, name, email)
        {
        }

        // Maximum allowed credit hours for undergraduate students
        public override int MaximumCreditHours => 18;

        // Returns the student role for printing
        public override string GetRole() => "Undergraduate Student";
    } 
}
