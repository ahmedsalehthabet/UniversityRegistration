
using UniversityRegistration.Models.People;
using UniversityRegistration.Models.Academics;
using UniversityRegistration.Registration;
using UniversityRegistration.Persistence;

namespace UniversityRegistration.UI
{
    public class Menu
    {
        private readonly UndergraduateStudent[] _undergraduateStudents;
        private readonly GraduateStudent[] _graduateStudents;
        private readonly Instructor[] _instructors;
        private readonly Course[] _courses;
        private readonly Term[] _terms;
        private readonly Section[] _sections;

        private readonly RegistrationService _registrationService;
        private readonly JsonDataStore _dataStore;

        public Menu(
            UndergraduateStudent[] undergraduateStudents,
            GraduateStudent[] graduateStudents,
            Instructor[] instructors,
            Course[] courses,
            Term[] terms,
            Section[] sections,
            RegistrationService registrationService,
            JsonDataStore dataStore)
        {
            _undergraduateStudents = undergraduateStudents;
            _graduateStudents = graduateStudents;
            _instructors = instructors;
            _courses = courses;
            _terms = terms;
            _sections = sections;
            _registrationService = registrationService;
            _dataStore = dataStore;
        }

        public void Run()
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();

                Console.WriteLine("==================================");
                Console.WriteLine("     UNIVERSITY REGISTRATION");
                Console.WriteLine("==================================");
                Console.WriteLine("1. View Students");
                Console.WriteLine("2. View Courses");
                Console.WriteLine("3. View Instructors");
                Console.WriteLine("4. View Terms");
                Console.WriteLine("5. View Sections");
                Console.WriteLine("6. Register Student");
                Console.WriteLine("7. View Enrollments");
                Console.WriteLine("8. Drop Enrollment");
                Console.WriteLine("9. View Waitlist");
                Console.WriteLine("10. Add Student to Waitlist");
                Console.WriteLine("11. Remove Student from Waitlist");
                Console.WriteLine("12. Exit");
                Console.WriteLine("==================================");

                int choice = ReadInt("Choose an option: ");

                switch (choice)
                {
                    case 1: ViewStudents(); break;
                    case 2: ViewCourses(); break;
                    case 3: ViewInstructors(); break;
                    case 4: ViewTerms(); break;
                    case 5: ViewSections(); break;
                    case 6: RegisterStudent(); break;
                    case 7: ViewEnrollments(); break;
                    case 8: DropStudent(); break;
                    case 9: ViewWaitlist(); break;
                    case 10: AddStudentToWaitlist(); break;
                    case 11: RemoveStudentFromWaitlist(); break;

                    case 12:
                        isRunning = false;
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }
        }

        // ================= View Data =================

        private void ViewStudents()
        {
            Console.Clear();
            Console.WriteLine("========== STUDENTS ==========");

            bool hasStudents = false;

            Console.WriteLine("\nUndergraduate Students:");

            foreach (UndergraduateStudent student in _undergraduateStudents)
            {
                Console.WriteLine(student);
                Console.WriteLine("------------------------------");
                hasStudents = true;
            }

            Console.WriteLine("\nGraduate Students:");

            foreach (GraduateStudent student in _graduateStudents)
            {
                Console.WriteLine(student);
                Console.WriteLine("------------------------------");
                hasStudents = true;
            }

            if (!hasStudents)
                Console.WriteLine("No students found.");

            Pause();
        }

        private void ViewCourses()
        {
            Console.Clear();
            Console.WriteLine("========== COURSES ==========");

            if (_courses.Length == 0)
                Console.WriteLine("No courses found.");
            else
                foreach (Course course in _courses)
                {
                    Console.WriteLine(course);
                    Console.WriteLine("------------------------------");
                }

            Pause();
        }

        private void ViewInstructors()
        {
            Console.Clear();
            Console.WriteLine("========== INSTRUCTORS ==========");

            if (_instructors.Length == 0)
                Console.WriteLine("No instructors found.");
            else
                foreach (Instructor instructor in _instructors)
                {
                    Console.WriteLine(instructor);
                    Console.WriteLine("------------------------------");
                }

            Pause();
        }

        private void ViewTerms()
        {
            Console.Clear();
            Console.WriteLine("========== TERMS ==========");

            if (_terms.Length == 0)
                Console.WriteLine("No terms found.");
            else
                foreach (Term term in _terms)
                {
                    Console.WriteLine(term);
                    Console.WriteLine("------------------------------");
                }

            Pause();
        }

        private void ViewSections()
        {
            Console.Clear();
            Console.WriteLine("========== SECTIONS ==========");

            if (_sections.Length == 0)
                Console.WriteLine("No sections found.");
            else
                foreach (Section section in _sections)
                {
                    Console.WriteLine(section);
                    Console.WriteLine("------------------------------");
                }

            Pause();
        }

        // ================= Registration =================

        private void RegisterStudent()
        {
            Console.Clear();
            Console.WriteLine("========== STUDENT REGISTRATION ==========");

            if (_undergraduateStudents.Length + _graduateStudents.Length == 0)
            {
                Console.WriteLine("There are no students available.");
                Pause();
                return;
            }

            if (_sections.Length == 0)
            {
                Console.WriteLine("There are no sections available.");
                Pause();
                return;
            }

            Console.WriteLine("\nAvailable Students:");
            ViewStudentsWithoutPause();

            int studentId = ReadInt("\nEnter Student ID: ");
            Student selectedStudent = FindStudent(studentId);

            if (selectedStudent == null)
            {
                Console.WriteLine("Student not found.");
                Pause();
                return;
            }

            Console.WriteLine("\nAvailable Sections:");
            ViewSectionsWithoutPause();

            int sectionId = ReadInt("\nEnter Section ID: ");
            Section selectedSection = FindSection(sectionId);

            if (selectedSection == null)
            {
                Console.WriteLine("Section not found.");
                Pause();
                return;
            }

            try
            {
                bool registered = _registrationService.Register(
                    selectedStudent,
                    selectedSection
                );

                _registrationService.SaveEnrollments(_dataStore);
                _registrationService.SaveWaitlist(_dataStore);

                if (registered)
                    Console.WriteLine("\nRegistration completed successfully!");
                else
                    Console.WriteLine("\nSection is full. Student added to waitlist.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nRegistration failed: {ex.Message}");
            }

            Pause();
        }

        private void ViewEnrollments()
        {
            Console.Clear();
            Console.WriteLine("========== ENROLLMENTS ==========");

            if (_registrationService.EnrollmentCount == 0)
                Console.WriteLine("No enrollments found.");
            else
                ViewEnrollmentsWithoutPause();

            Pause();
        }

        private void DropStudent()
        {
            Console.Clear();
            Console.WriteLine("========== DROP ENROLLMENT ==========");

            if (_registrationService.EnrollmentCount == 0)
            {
                Console.WriteLine("There are no enrollments to drop.");
                Pause();
                return;
            }

            ViewEnrollmentsWithoutPause();

            int studentId = ReadInt("\nEnter Student ID: ");
            Student selectedStudent = FindStudent(studentId);

            if (selectedStudent == null)
            {
                Console.WriteLine("Student not found.");
                Pause();
                return;
            }

            int sectionId = ReadInt("Enter Section ID: ");
            Section selectedSection = FindSection(sectionId);

            if (selectedSection == null)
            {
                Console.WriteLine("Section not found.");
                Pause();
                return;
            }

            try
            {
                _registrationService.Drop(selectedStudent, selectedSection);

                _registrationService.SaveEnrollments(_dataStore);
                _registrationService.SaveWaitlist(_dataStore);

                Console.WriteLine("\nEnrollment dropped successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nOperation failed: {ex.Message}");
            }

            Pause();
        }

        // ================= Waitlist =================

        private void ViewWaitlist()
        {
            Console.Clear();
            Console.WriteLine("========== WAITLIST ==========");

            if (_registrationService.WaitlistCount == 0)
                Console.WriteLine("Waitlist is empty.");
            else
                ViewWaitlistWithoutPause();

            Pause();
        }

        private void AddStudentToWaitlist()
        {
            Console.Clear();
            Console.WriteLine("========== ADD TO WAITLIST ==========");

            if (_undergraduateStudents.Length + _graduateStudents.Length == 0)
            {
                Console.WriteLine("There are no students available.");
                Pause();
                return;
            }

            if (_sections.Length == 0)
            {
                Console.WriteLine("There are no sections available.");
                Pause();
                return;
            }

            Console.WriteLine("\nAvailable Students:");
            ViewStudentsWithoutPause();

            int studentId = ReadInt("\nEnter Student ID: ");
            Student selectedStudent = FindStudent(studentId);

            if (selectedStudent == null)
            {
                Console.WriteLine("Student not found.");
                Pause();
                return;
            }

            Console.WriteLine("\nAvailable Sections:");
            ViewSectionsWithoutPause();

            int sectionId = ReadInt("\nEnter Section ID: ");
            Section selectedSection = FindSection(sectionId);

            if (selectedSection == null)
            {
                Console.WriteLine("Section not found.");
                Pause();
                return;
            }

            try
            {
                _registrationService.AddToWaitlist(
                    selectedStudent,
                    selectedSection
                );

                _registrationService.SaveWaitlist(_dataStore);

                Console.WriteLine("\nStudent added to waitlist successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nOperation failed: {ex.Message}");
            }

            Pause();
        }

        private void RemoveStudentFromWaitlist()
        {
            Console.Clear();
            Console.WriteLine("========== REMOVE FROM WAITLIST ==========");

            if (_registrationService.WaitlistCount == 0)
            {
                Console.WriteLine("Waitlist is empty.");
                Pause();
                return;
            }

            ViewWaitlistWithoutPause();

            int studentId = ReadInt("\nEnter Student ID: ");
            Student selectedStudent = FindStudent(studentId);

            if (selectedStudent == null)
            {
                Console.WriteLine("Student not found.");
                Pause();
                return;
            }

            int sectionId = ReadInt("Enter Section ID: ");
            Section selectedSection = FindSection(sectionId);

            if (selectedSection == null)
            {
                Console.WriteLine("Section not found.");
                Pause();
                return;
            }

            try
            {
                _registrationService.RemoveFromWaitlist(
                    selectedStudent,
                    selectedSection
                );

                _registrationService.SaveWaitlist(_dataStore);

                Console.WriteLine("\nStudent removed from waitlist successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nOperation failed: {ex.Message}");
            }

            Pause();
        }

        // ================= Display Helpers =================

        private void ViewStudentsWithoutPause()
        {
            foreach (UndergraduateStudent student in _undergraduateStudents)
            {
                Console.WriteLine(student);
                Console.WriteLine("------------------------------");
            }

            foreach (GraduateStudent student in _graduateStudents)
            {
                Console.WriteLine(student);
                Console.WriteLine("------------------------------");
            }
        }

        private void ViewSectionsWithoutPause()
        {
            foreach (Section section in _sections)
            {
                Console.WriteLine(section);
                Console.WriteLine("------------------------------");
            }
        }

        private void ViewEnrollmentsWithoutPause()
        {
            for (int i = 0; i < _registrationService.EnrollmentCount; i++)
            {
                Console.WriteLine(_registrationService.GetEnrollment(i));
                Console.WriteLine("------------------------------");
            }
        }

        private void ViewWaitlistWithoutPause()
        {
            for (int i = 0; i < _registrationService.WaitlistCount; i++)
            {
                WaitlistEntry entry = _registrationService.GetWaitlistEntry(i);

                Console.WriteLine($"Student: {entry.Student}");
                Console.WriteLine($"Section: {entry.Section}");
                Console.WriteLine("------------------------------");
            }
        }

        // ================= Search Helpers =================

        private Student FindStudent(int id)
        {
            foreach (UndergraduateStudent student in _undergraduateStudents)
                if (student.Id == id)
                    return student;

            foreach (GraduateStudent student in _graduateStudents)
                if (student.Id == id)
                    return student;

            return null;
        }

        private Section FindSection(int id)
        {
            foreach (Section section in _sections)
                if (section.Id == id)
                    return section;

            return null;
        }

        private int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine();

                if (int.TryParse(input, out int value))
                    return value;

                Console.WriteLine("Please enter a valid number.");
            }
        }

        private void Pause()
        {
            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey();
        }
    }
}
