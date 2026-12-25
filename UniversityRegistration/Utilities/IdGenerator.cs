
using UniversityRegistration.Models.People;
using UniversityRegistration.Models.Academics;
using UniversityRegistration.Registration;

namespace UniversityRegistration.Utilities
{
    public static class IdGenerator
    {
        // Counters
        private static int _studentId = 1;
        private static int _instructorId = 1;
        private static int _courseId = 1;
        private static int _sectionId = 1;
        private static int _termId = 1;
        private static int _enrollmentId = 1;


        // Generate IDs
        public static int GenerateStudentId() => _studentId++;
        public static int GenerateInstructorId() => _instructorId++;
        public static int GenerateCourseId() => _courseId++;
        public static int GenerateSectionId() => _sectionId++;
        public static int GenerateTermId() => _termId++;
        public static int GenerateEnrollmentId() => _enrollmentId++;


        // Initialize Student IDs
        public static void InitializeStudentIds(
            UndergraduateStudent[] undergraduateStudents,
            GraduateStudent[] graduateStudents)
        {
            foreach (UndergraduateStudent student in undergraduateStudents)
            {
                if (student.Id >= _studentId)
                    _studentId = student.Id + 1;
            }

            foreach (GraduateStudent student in graduateStudents)
            {
                if (student.Id >= _studentId)
                    _studentId = student.Id + 1;
            }
        }


        // Initialize Instructor IDs
        public static void InitializeInstructorIds(Instructor[] instructors)
        {
            foreach (Instructor instructor in instructors)
            {
                if (instructor.Id >= _instructorId)
                    _instructorId = instructor.Id + 1;
            }
        }


        // Initialize Course IDs
        public static void InitializeCourseIds(Course[] courses)
        {
            foreach (Course course in courses)
            {
                if (course.Id >= _courseId)
                    _courseId = course.Id + 1;
            }
        }


        // Initialize Section IDs
        public static void InitializeSectionIds(Section[] sections)
        {
            foreach (Section section in sections)
            {
                if (section.Id >= _sectionId)
                    _sectionId = section.Id + 1;
            }
        }


        // Initialize Term IDs
        public static void InitializeTermIds(Term[] terms)
        {
            foreach (Term term in terms)
            {
                if (term.Id >= _termId)
                    _termId = term.Id + 1;
            }
        }


        // Initialize Enrollment IDs
        public static void InitializeEnrollmentIds(Enrollment[] enrollments)
        {
            foreach (Enrollment enrollment in enrollments)
            {
                if (enrollment.Id >= _enrollmentId)
                    _enrollmentId = enrollment.Id + 1;
            }
        }
    }
}
