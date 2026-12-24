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
        public TimeSpan StartHour { get; }
        public TimeSpan EndHour { get; }



        public Section(int id, Course course, int capacity, 
            DayOfWeek day, TimeSpan startHour, TimeSpan endHour)
        {
            InputValidator.ValidatePositiveNumber(id, nameof(Id));
            InputValidator.ValidatePositiveNumber(capacity, nameof(Capacity));
            InputValidator.ValidateObject(course, nameof(course));
            InputValidator.ValidateTime(startHour,endHour);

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
            return $"Section ID: {Id}\nCourse Name: {Course.Name}, Code {Course.Code}\n" +
                $"Time: On {Day} From {ConvertTo12(StartHour)} To {ConvertTo12(EndHour)}" +
                $"\nCapacity: {Capacity}";
        }

        private static string ConvertTo12(TimeSpan time)
        {
            if(time.Hours <= 12)
                return $"{time.Hours}:{time.Minutes} AM" ;
            else
                return $"{time.Hours-12}:{time.Minutes} PM";
        }

    }
}