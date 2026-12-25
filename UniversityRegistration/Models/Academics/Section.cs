using System;
using UniversityRegistration.Interfaces;
using UniversityRegistration.Models.People;
using UniversityRegistration.Utilities;

namespace UniversityRegistration.Models.Academics
{
    public class Section : IIdentifiable
    {
        public int Id { get; }
        public Course Course { get; }
        public Instructor Instructor { get; }
        public Term Term { get; }
        public int Capacity { get; }
        public DayOfWeek Day { get; }
        public TimeSpan StartHour { get; }
        public TimeSpan EndHour { get; }
        public double Percentage { get; set; }


        public Section(int id, Course course, Instructor instructor, Term term, 
            int capacity, DayOfWeek day, TimeSpan startHour, TimeSpan endHour)
        {
            InputValidator.ValidatePositiveNumber(id, nameof(id));
            InputValidator.ValidatePositiveNumber(capacity, nameof(capacity));
            InputValidator.ValidateObject(course, nameof(course));
            InputValidator.ValidateObject(instructor, nameof(instructor));
            InputValidator.ValidateObject(term, nameof(term));
            InputValidator.ValidateTime(startHour,endHour);

            Id = id;
            Course = course;
            Instructor = instructor;
            Term = term;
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
            return $"Section ID: {Id}\n" +
                   $"Course: {Course.Code} - {Course.Name}\n" +
                   $"Instructor: {Instructor.Name}\n" +
                   $"Term: {Term.Name}\n" +
                   $"Schedule: {Day} {ConvertTo12(StartHour)} - {ConvertTo12(EndHour)}\n" +
                   $"Capacity: {Capacity}";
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