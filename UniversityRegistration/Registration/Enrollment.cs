using System;
using UniversityRegistration.Grading;
using UniversityRegistration.Interfaces;
using UniversityRegistration.Models.Academics;
using UniversityRegistration.Models.People;
using UniversityRegistration.Utilities;

namespace UniversityRegistration.Registration
{
    public class Enrollment : IIdentifiable
    {
        public int Id { get; }
        public Student Student { get; }
        public Section Section { get; }


        public DateTime EnrolledOn { get; } //وقت اللي سجل فيه 
        public Grade? Grade { get; private set; }// محدش من بره يقدر يعدل علي الدرجه
       

        // دي علشان مديول 3 يستخدمها 
        public bool HasGrade
        {
            get
            {
                return Grade != null;
            }
        } 

        // for loading data from json
        public Enrollment(Student student, Section section)
        {
            // هيرمي اكسبشن لو اتبعت لك طالب فاضي او سكشن فاضي
            InputValidator.ValidateObject(student, nameof(student));
            InputValidator.ValidateObject(section, nameof(section));

            Student = student;
            Section = section;



            Id = IdGenerator.GenerateEnrollmentId();
            EnrolledOn = DateTime.Now;
        }
        // Another Constractor for initialization
        public Enrollment(int id, Student student, Section section, DateTime enrolledOn)
        {
            InputValidator.ValidatePositiveNumber(id, nameof(id));
            InputValidator.ValidateObject(student, nameof(student));
            InputValidator.ValidateObject(section, nameof(section));

            Id = id;
            Student = student;
            Section = section;
            EnrolledOn = enrolledOn;
        }

        public void AssignGrade(Grade grade) 
        {
            InputValidator.ValidateObject(grade, nameof(grade));
            Grade = grade;
        }



        public string GetPrintableText() // جايه من الانترفيس
        {
            string gradeText = "In Progress";

            if (Grade != null)
            {
                gradeText = Grade.ToString();
            }

            return $"Enrollment #{Id} | {Student.Name} | {Section} | Grade: {gradeText}";
        }


        public override string ToString() => GetPrintableText();
    }
}