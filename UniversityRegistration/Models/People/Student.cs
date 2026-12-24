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
        //public Section[] CurrentSections { get; private set; }

        //Computed Properties
        //As the array is not fixed size
        public int CompletedCoursesCount => CompletedCourses.Length;
       // public int CurrentSectionsCount => CurrentSections.Length;


        // Parameterized Constructor with Default Values
        // Protected so we don't want to make an onject
        // It can be called but not for initializing an object
        protected Student(int id, string name, string email)
            : base(id, name, email)
        {
            // Instead of Making it Null Referenced
            CompletedCourses = Array.Empty<Course>();
           // CurrentSections = Array.Empty<Section>();
        }

        //Credit limits for different student types
        public abstract int MaximumCreditHours { get; }






        //بشوف الكورسات اللي هو مخلصها
        public void AddCompletedCourse(Course course)
        {
            if (course is null) throw new ArgumentNullException(nameof(course));

            foreach (Course c in CompletedCourses)
            {
                if (c.Id == course.Id) return; // الماده دي موجوده مش هضيفها تاني 

            }

            Course[] bigger = new Course[CompletedCourses.Length + 1];

            Array.Copy(CompletedCourses, bigger, CompletedCourses.Length);
            bigger[bigger.Length - 1] = course;
            CompletedCourses = bigger;

            //هعمل اراي تاني اكبر ب 1 علشان اضيف الماده اللي هو خلصها دي 
            //Course[] bigger = new Course[CompletedCourses.Length + 1];
            //for (int i = 0; i < CompletedCourses.Length; i++)
            //    bigger[i] = CompletedCourses[i];
            //bigger[bigger.Length - 1] = course;// هخلي البروبرتي تشاور ع الاري الجديده
            //CompletedCourses = bigger;
        }

    }
}
