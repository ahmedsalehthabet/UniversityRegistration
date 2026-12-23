using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityRegistration.Models.People
{
    public class Instructor : Person
    {
        // Constructor that calls person constractor
        // to initialize it's inherited properties
        public Instructor(int id, string name, string email)
            : base(id, name, email)
        {
        }

        // Returns the instructor role
        public override string GetRole() => "Instructor";
    }
}
