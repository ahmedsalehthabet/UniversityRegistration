
using System;
using UniversityRegistration.DTOs;
using UniversityRegistration.Exceptions;
using UniversityRegistration.Models.Academics;
using UniversityRegistration.Models.People;
using UniversityRegistration.Persistence;
using UniversityRegistration.Registration;
using UniversityRegistration.UI;
using UniversityRegistration.Utilities;

namespace UniversityRegistration
{
    internal class Program
    {
        static void Main(string[] args)
        {
            JsonDataStore store = new JsonDataStore();

            // ================= Load Data =================

            UndergraduateStudent[] undergraduateStudents;

            try
            {
                undergraduateStudents =
                    (UndergraduateStudent[])store.Load(
                        "UndergraduateStudents.json",
                        typeof(UndergraduateStudent[]));
            }
            catch (FileExistException)
            {
                undergraduateStudents = new UndergraduateStudent[0];
            }


            GraduateStudent[] graduateStudents;

            try
            {
                graduateStudents =
                    (GraduateStudent[])store.Load(
                        "GraduateStudents.json",
                        typeof(GraduateStudent[]));
            }
            catch (FileExistException)
            {
                graduateStudents = new GraduateStudent[0];
            }


            Instructor[] instructors;

            try
            {
                instructors =
                    (Instructor[])store.Load(
                        "Instructors.json",
                        typeof(Instructor[]));
            }
            catch (FileExistException)
            {
                instructors = new Instructor[0];
            }


            Course[] courses;

            try
            {
                courses =
                    (Course[])store.Load(
                        "Courses.json",
                        typeof(Course[]));
            }
            catch (FileExistException)
            {
                courses = new Course[0];
            }


            Term[] terms;

            try
            {
                terms =
                    (Term[])store.Load(
                        "Terms.json",
                        typeof(Term[]));
            }
            catch (FileExistException)
            {
                terms = new Term[0];
            }


            Section[] sections;

            try
            {
                sections =
                    (Section[])store.Load(
                        "Sections.json",
                        typeof(Section[]));
            }
            catch (FileExistException)
            {
                sections = new Section[0];
            }


            // ================= Initialize IDs =================

            IdGenerator.InitializeStudentIds(
                undergraduateStudents,
                graduateStudents);

            IdGenerator.InitializeInstructorIds(instructors);
            IdGenerator.InitializeCourseIds(courses);
            IdGenerator.InitializeTermIds(terms);
            IdGenerator.InitializeSectionIds(sections);


            // ================= Registration Service =================

            RegistrationService registrationService =
                new RegistrationService();


            // ================= Load Enrollments =================

            EnrollmentDto[] enrollmentDtos;

            try
            {
                enrollmentDtos =
                    (EnrollmentDto[])store.Load(
                        "Enrollments.json",
                        typeof(EnrollmentDto[]));
            }
            catch (FileExistException)
            {
                enrollmentDtos = new EnrollmentDto[0];
            }

            registrationService.RestoreEnrollments(
                enrollmentDtos,
                undergraduateStudents,
                graduateStudents,
                sections);


            // ================= Load Waitlist =================

            WaitlistDto[] waitlistDtos;

            try
            {
                waitlistDtos =
                    (WaitlistDto[])store.Load(
                        "Waitlist.json",
                        typeof(WaitlistDto[]));
            }
            catch (FileExistException)
            {
                waitlistDtos = new WaitlistDto[0];
            }

            registrationService.RestoreWaitlist(
                waitlistDtos,
                undergraduateStudents,
                graduateStudents,
                sections);


            // ================= Start Menu =================

            Menu menu = new Menu(
                undergraduateStudents,
                graduateStudents,
                instructors,
                courses,
                terms,
                sections,
                registrationService,
                store);

            menu.Run();


            // ================= Exit =================

            Console.Clear();

            Console.WriteLine("========================================");
            Console.WriteLine("       UNIVERSITY REGISTRATION SYSTEM");
            Console.WriteLine("========================================");
            Console.WriteLine("Data saved successfully!");
            Console.WriteLine("Goodbye!");
        }
    }
}
