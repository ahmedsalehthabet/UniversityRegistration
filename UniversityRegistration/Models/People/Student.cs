using System;
using System.Collections.Generic;
using System.Text;
using UniversityRegistration.Models.Academics;

namespace UniversityRegistration.Models.People
{
    public abstract class Student : Person
    {
        //public int UniversityId { get; private set; }
        // Properties
        public Course[] CompletedCourses { get; private set; }
        public Section[] CurrentSections { get; private set; }

        //Computed Properties
        //As the array is not fixed size
        public int CompletedCoursesCount => CompletedCourses.Length;
        public int CurrentSectionsCount => CurrentSections.Length;


        // Parameterized Constructor with Default Values
        // Protected so we don't want to make an onject
        // It can be called but not for initializing an object
        protected Student(int id, string name, string email)
            : base(id, name, email)
        {
            // Instead of Making it Null Referenced
            CompletedCourses = Array.Empty<Course>();
            CurrentSections = Array.Empty<Section>();
        }

        //Credit limits for different student types
        public abstract int MaximumCreditHours { get; }

    }
}
