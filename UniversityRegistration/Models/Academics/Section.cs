using System;
using UniversityRegistration.Interfaces;
using UniversityRegistration.Utilities;

namespace UniversityRegistration.Models.Academics
{
    public class Section : IIdentifiable
    {



        public int Id { get; }
        public Course Course { get; }
        public int Capacity { get; }
        public DayOfWeek Day { get; }
        public int StartHour { get; }
        public int EndHour { get; }





        public Section(int id, Course course, int capacity, DayOfWeek day, int startHour, int endHour)
        {
            InputValidator.ValidatePositiveNumber(id, nameof(Id));
            InputValidator.ValidatePositiveNumber(capacity, nameof(Capacity));

            if (course == null)
                throw new ArgumentNullException(nameof(course));
            if (endHour <= startHour)
                throw new ArgumentException("End hour must be after start hour.");



            Id = id;
            Course = course;
            Capacity = capacity;
            Day = day;
            StartHour = startHour;
            EndHour = endHour;
        }





        public bool ConflictsWith(Section other)
        {
            return Day == other.Day &&
                   StartHour < other.EndHour &&
                   other.StartHour < EndHour;
        }




        public override string ToString()
        {
            return $"Section {Id}: {Course.Code} | {Day} {StartHour}:00-{EndHour}:00 | Capacity {Capacity}";
        }
    }
}