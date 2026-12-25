using System;
using System.Collections.Generic;
using System.Text;
using UniversityRegistration.Interfaces;
using UniversityRegistration.Utilities;

namespace UniversityRegistration.Models.Academics
{
    public class Course : IIdentifiable
    {
        // Private Fields
        private int _id;
        private string _code;
        private string _name;
        private int _creditHours;

        // Properties
        public int Id
        {
            get { return _id; }
            private set
            {
                InputValidator.ValidatePositiveNumber(value, nameof(Id));
                _id = value;
            }
        }
        public string Code
        {
            get { return _code; }
            private set
            {
                InputValidator.ValidateRequiredString(value, nameof(Code));
                _code = value;
            }
        }
        public string Name
        {
            get { return _name; }
            private set
            {
                InputValidator.ValidateRequiredString(value, nameof(Name));
                _name = value;
            }
        }
        public int CreditHours
        {
            get { return _creditHours; }
            private set
            {
                InputValidator.ValidatePositiveNumber(value, nameof(CreditHours));
                _creditHours = value;
            }
        }

        //Array Of Prerequisites Courses (from the same class)
        public Course[] Prerequisites { get; private set; }

        // Constructor
        public Course(int id, string code, string name,
                int creditHours, Course[]? prerequisites = null)
        {
            Id = id;
            Code = code;
            Name = name;
            CreditHours = creditHours;


            // Sometimes Their are courses that has no Prerequisite Courses so the array could be null
            if (prerequisites == null)
                Prerequisites = Array.Empty<Course>();
            // Take a Clone (Copy) From the Forwarded array to The Property Array
            // This is a shallow copy if we did not do this 
            // Any change in prequests will change in Prerequisites so we need to use clone()
            else
                Prerequisites = (Course[])prerequisites.Clone();
        }

        // Overrides ToString
        public override string ToString()
        {
            // To Print The Prerequisite Array
            StringBuilder prequests = new StringBuilder();
            if (Prerequisites.Length == 0)
                prequests.Append("None");
            else
            {
                foreach (Course c in Prerequisites)
                    prequests.Append(c.Code + ", ");
                // After The End Of The Loop
                prequests.Length -= 2;
            }

            return $"Course ID: {Id}\n" +
                   $"Code: {Code}\n" +
                   $"Name: {Name}\n" +
                   $"Credit Hours: {CreditHours}\n" +
                   $"Prerequisites: {prequests}";
        }
    }
}
