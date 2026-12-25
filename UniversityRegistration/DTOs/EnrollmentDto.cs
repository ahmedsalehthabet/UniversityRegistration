using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityRegistration.DTOs
{
    public class EnrollmentDto
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public int SectionId { get; set; }
        public DateTime EnrolledOn { get; set; }
        public char? GradeLetter { get; set; }

        public override string ToString()
        {
            return $"Enrollment ID: {Id}" +
                   $"\nStudent ID: {StudentId}" +
                   $"\nSection ID: {SectionId}" +
                   $"\nEnrolledOn: {EnrolledOn.ToString()}";
        }
    }
}