using UniversityRegistration.Models.People;
using UniversityRegistration.Models.Academics;
using UniversityRegistration.Persistence;
using UniversityRegistration.Registration;
using UniversityRegistration.Utilities;
using UniversityRegistration.DTOs;
using UniversityRegistration.UI;

namespace UniversityRegistration
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                JsonDataStore dataStore = new JsonDataStore();

                // Load data
                UndergraduateStudent[] undergraduateStudents =
                    (UndergraduateStudent[])dataStore.Load(
                        "UndergraduateStudents.json",
                        typeof(UndergraduateStudent[])
                    )!;

                GraduateStudent[] graduateStudents =
                    (GraduateStudent[])dataStore.Load(
                        "GraduateStudents.json",
                        typeof(GraduateStudent[])
                    )!;

                Instructor[] instructors =
                    (Instructor[])dataStore.Load(
                        "Instructors.json",
                        typeof(Instructor[])
                    )!;

                Course[] courses =
                    (Course[])dataStore.Load(
                        "Courses.json",
                        typeof(Course[])
                    )!;

                Term[] terms =
                    (Term[])dataStore.Load(
                        "Terms.json",
                        typeof(Term[])
                    )!;

                Section[] sections =
                    (Section[])dataStore.Load(
                        "Sections.json",
                        typeof(Section[])
                    )!;

                EnrollmentDto[] enrollmentDtos =
                    (EnrollmentDto[])dataStore.Load(
                        "Enrollments.json",
                        typeof(EnrollmentDto[])
                    )!;

                WaitlistDto[] waitlistDtos =
                    (WaitlistDto[])dataStore.Load(
                        "Waitlist.json",
                        typeof(WaitlistDto[])
                    )!;

                // Initialize IDs
                IdGenerator.InitializeStudentIds(
                    undergraduateStudents,
                    graduateStudents
                );

                IdGenerator.InitializeInstructorIds(instructors);
                IdGenerator.InitializeCourseIds(courses);
                IdGenerator.InitializeTermIds(terms);
                IdGenerator.InitializeSectionIds(sections);

                // Create registration service
                RegistrationService registrationService =
                    new RegistrationService();

                // Restore saved data
                registrationService.RestoreEnrollments(
                    enrollmentDtos,
                    undergraduateStudents,
                    graduateStudents,
                    sections
                );

                registrationService.RestoreWaitlist(
                    waitlistDtos,
                    undergraduateStudents,
                    graduateStudents,
                    sections
                );

                // Run menu
                Menu menu = new Menu(
                    undergraduateStudents,
                    graduateStudents,
                    instructors,
                    courses,
                    terms,
                    sections,
                    registrationService,
                    dataStore
                );

                menu.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while starting the application:");
                Console.WriteLine(ex.Message);
                Console.WriteLine("\nPress any key to close...");
                Console.ReadKey();
            }
        }
    }
}
