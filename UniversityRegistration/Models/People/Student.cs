using System;
using System.Collections.Generic;
using System.Text;
using UniversityRegistration.Models.Academics;

namespace UniversityRegistration.Models.People
{
    public abstract class Student
    {
        public int UniversityId { get; private set; }
        public Course[] CompletedCorser { get; set; }
        public int CompletedCorserCount { get; }
        public Section[] CurrentSection { get; set; }
        public int CurrentSectionCount { get; }




    }
}
